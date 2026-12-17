using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Button = UnityEngine.UI.Button;

namespace MenuLib.MonoBehaviors;

public sealed class REPOKeybind : REPOElement
{
    public TextMeshProUGUI labelTMP;
    public TextMeshProUGUI keyTMP;

    public Action<KeyCode> onKeyChanged;

    public KeyCode currentKey { get; private set; }

    private MenuBigButton menuBigButton;
    private InputAction action;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
    private InputAction[] uiActions;
    private InputControl heldControl;

    private static readonly string[] mouseButtonNames = ["leftButton", "rightButton", "middleButton", "backButton", "forwardButton"];

    private bool isKeyHeld => heldControl != null && heldControl.device.added && heldControl.IsActuated(.2f);

    public void SetKey(KeyCode keyCode, bool notify)
    {
        currentKey = keyCode;

        action.ApplyBindingOverride(0, GetControlPath(keyCode));
        keyTMP.text = InputManager.instance.InputDisplayGetString(action, 0);

        if (notify)
            onKeyChanged?.Invoke(keyCode);
    }

    private void Awake()
    {
        LocalizationChangedEvent[] localizationChangedEvents = GetComponentsInChildren<LocalizationChangedEvent>(true);
        foreach (var localizationChangedEvent in localizationChangedEvents)
        {
            localizationChangedEvent.localizedAsset = null;
        }

        rectTransform = transform as RectTransform;
        menuBigButton = GetComponent<MenuBigButton>();
        labelTMP = menuBigButton.buttonTitleTextMesh;
        keyTMP = menuBigButton.menuButton.GetComponentInChildren<TextMeshProUGUI>();

        action = new InputAction(type: InputActionType.Button);
        action.AddBinding();

        rectTransform.sizeDelta += new Vector2(0, 1);

        var background = menuBigButton.mainButtonBG.rectTransform;
        background.sizeDelta += new Vector2(2, 2);
        background.anchoredPosition -= Vector2.one;

        var shift = Vector3.left * 5.3f + Vector3.up;

        foreach (Transform child in transform)
            child.localPosition += shift;

        Destroy(GetComponent<MenuKeybind>());
        Destroy(GetComponent<MenuSettingElement>());
        GetComponent<MenuSelectableElement>().interactable = false;

        var button = menuBigButton.menuButton.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(StartRebinding);
    }

    private void LateUpdate()
    {
        if (rebindingOperation == null)
        {
            if (uiActions != null && !isKeyHeld)
                UnmaskUI();

            return;
        }

        var currentMenuID = (string) REPOReflection.menuManager_CurrentMenuID.GetValue(MenuManager.instance);

        if (Keyboard.current.deleteKey.wasPressedThisFrame)
        {
            StopRebinding(Keyboard.current.deleteKey, true);
            SetKey(KeyCode.None, true);
        }
        else if (SemiFunc.InputMode() == InputModes.Gamepad && !string.IsNullOrEmpty(currentMenuID) && currentMenuID != menuBigButton.menuButton.MenuID)
            StopRebinding(null, false);
    }

    private void StartRebinding()
    {
        if (rebindingOperation != null)
            return;

        menuBigButton.state = MenuBigButton.State.Edit;

        uiActions =
        [
            InputManager.instance.GetAction(InputKey.UIClick),
            InputManager.instance.GetAction(InputKey.UINavigate),
            InputManager.instance.GetAction(InputKey.Back),
            InputManager.instance.GetAction(InputKey.Menu)
        ];

        foreach (var uiAction in uiActions)
            uiAction.bindingMask = InputBinding.MaskByGroup("Gamepad");

        rebindingOperation = action.PerformInteractiveRebinding(0)
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithControlsHavingToMatchPath("<Mouse>")
            .WithControlsExcluding("<Keyboard>/delete")
            .WithControlsExcluding("<Mouse>/scroll")
            .OnComplete(operation => OnRebindingComplete(operation.selectedControl))
            .Start();
    }

    private void OnRebindingComplete(InputControl control)
    {
        StopRebinding(control, true);

        foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
        {
            if (keyCode == KeyCode.None || !InputControlPath.Matches(GetControlPath(keyCode), control))
                continue;

            SetKey(keyCode, true);
            return;
        }
    }

    private void StopRebinding(InputControl control, bool playConfirm)
    {
        rebindingOperation.Dispose();
        rebindingOperation = null;
        heldControl = control;

        menuBigButton.state = MenuBigButton.State.Main;
        SetKey(currentKey, false);

        if (playConfirm)
            MenuManager.instance.MenuEffectClick(MenuManager.MenuClickEffectType.Confirm, GetComponentInParent<MenuPage>(), .2f);
    }

    private void UnmaskUI()
    {
        foreach (var uiAction in uiActions)
            uiAction.bindingMask = null;

        uiActions = null;
    }

    private void OnDisable()
    {
        if (rebindingOperation != null)
            StopRebinding(null, false);

        if (uiActions != null)
            UnmaskUI();
    }

    private void OnDestroy() => action.Dispose();

    private void OnTransformParentChanged()
    {
        REPOReflection.menuButton_ParentPage.SetValue(menuBigButton.menuButton, GetComponentInParent<MenuPage>());
        REPOReflection.menuButton_MenuScrollBox.SetValue(menuBigButton.menuButton, GetComponentInParent<MenuScrollBox>());
    }

    private static string GetControlPath(KeyCode keyCode) => keyCode switch
    {
        KeyCode.None => "",
        KeyCode.Return => "<Keyboard>/enter",
        KeyCode.Print => "<Keyboard>/printScreen",
        KeyCode.Menu => "<Keyboard>/contextMenu",
        >= KeyCode.Alpha0 and <= KeyCode.Alpha9 => $"<Keyboard>/{keyCode - KeyCode.Alpha0}",
        >= KeyCode.Mouse0 and <= KeyCode.Mouse4 => $"<Mouse>/{mouseButtonNames[keyCode - KeyCode.Mouse0]}",
        _ => $"<Keyboard>/{keyCode.ToString().Replace("Keypad", "Numpad").Replace("Control", "Ctrl")}"
    };
}