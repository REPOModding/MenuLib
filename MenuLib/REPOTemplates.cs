using System;
using UnityEngine;

namespace MenuLib;

internal static class REPOTemplates
{
    internal static readonly RectTransform pageDimmerTemplate,
        simplePageTemplate,
        buttonTemplate,
        keybindTemplate,
        popupPageTemplate,
        toggleTemplate,
        sliderTemplate,
        bigSliderTemplate,
        labelTemplate;

    internal static readonly Transform avatarPreviewTemplate;

    static REPOTemplates()
    {
        var menuManager = MenuManager.instance;

        if (!menuManager)
            throw new NullReferenceException("Error fetching templates... Ensure you're not creating UI elements too early, use \"MenuAPI.AddElementTo...\"");
        
        var menuPages = menuManager.menuPages;

        foreach (var menuPageData in menuPages)
        {
            var menuPageTransform = menuPageData.menuPage.transform;
            
            switch (menuPageData.menuPageIndex)
            {
                case MenuPageIndex.Main:
                {
                    simplePageTemplate = (RectTransform) menuPageTransform;
                    buttonTemplate = (RectTransform) simplePageTemplate.Find("LeftTransform/Buttons/Menu Button - Quit game");
                    break;
                }
                case MenuPageIndex.Settings:
                {
                    pageDimmerTemplate = (RectTransform) menuPageTransform.GetChild(0);
                    break;
                }
                case MenuPageIndex.SettingsGraphics:
                {
                    popupPageTemplate = (RectTransform) menuPageTransform;
                    break;
                }
                case MenuPageIndex.SettingsAudio:
                {
                    var scroller = menuPageTransform.Find("Menu Scroll Box/Mask/Scroller");
                    toggleTemplate = (RectTransform) scroller.Find("Bool Setting - Push to Talk");
                    sliderTemplate = (RectTransform) scroller.Find("Slider - Text To speech");
                    break;
                }
                case MenuPageIndex.SettingsControls:
                {
                    var scroller = menuPageTransform.Find("Scroll Box/Mask/Scroller");
                    labelTemplate = (RectTransform) scroller.Find("Header Movement");
                    keybindTemplate = (RectTransform) scroller.Find("Big Button move forward");
                    break;
                }
                case MenuPageIndex.SettingsLanguage:
                {
                    bigSliderTemplate = (RectTransform) menuPageTransform.Find("Scroll Box/Mask/Scroller").Find("Slider - Text to Speech Language");
                    break;
                }
                case MenuPageIndex.Escape:
                {
                    avatarPreviewTemplate = menuPageTransform.Find("Menu Element Player Avatar");
                    break;
                }
            }
        }
    }
}