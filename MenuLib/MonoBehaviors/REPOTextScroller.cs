using System.Collections;
using TMPro;
using UnityEngine;

namespace MenuLib.MonoBehaviors;

public sealed class REPOTextScroller : MonoBehaviour
{
    public TMP_Text textMeshPro;
    public int maxCharacters;
    public float maxWidth;
        
    public float initialWaitTime = 5, startWaitTime = 3, endWaitTime = 3, scrollingSpeedInSecondsPerCharacter = .5f;

    private bool isInitial = true;
        
    public IEnumerator Animate()
    {
        while (textMeshPro)
        {
            if (!textMeshPro.isActiveAndEnabled)
            {
                yield return null;
                continue;
            }

            textMeshPro.firstVisibleCharacter = 0;
            textMeshPro.maxVisibleCharacters = CalculateMaxVisibleCharacters(0);

            if (isInitial)
            {
                yield return new WaitForSeconds(initialWaitTime);
                isInitial = false;
            }
            else
                yield return new WaitForSeconds(startWaitTime);
                
            while (textMeshPro && textMeshPro.maxVisibleCharacters < textMeshPro.text.Length)
            {
                if (!textMeshPro.isActiveAndEnabled)
                {
                    yield return null;
                    continue;
                }

                textMeshPro.firstVisibleCharacter++;
                textMeshPro.maxVisibleCharacters = CalculateMaxVisibleCharacters(textMeshPro.firstVisibleCharacter);
                yield return new WaitForSeconds(scrollingSpeedInSecondsPerCharacter);
            }
                
            yield return new WaitForSeconds(endWaitTime);
        }
    }

    private int CalculateMaxVisibleCharacters(int firstCharacter)
    {
        if (maxWidth <= 0)
            return firstCharacter + maxCharacters;

        if (firstCharacter == 0)
            textMeshPro.ForceMeshUpdate();

        var characters = textMeshPro.textInfo.characterInfo;
        var left = characters[firstCharacter].bottomLeft.x;
        var end = firstCharacter + 1;

        while (end < textMeshPro.textInfo.characterCount && characters[end].topRight.x - left <= maxWidth)
            end++;

        return end;
    }

    private void Awake()
    {
        if (!textMeshPro)
            textMeshPro = GetComponent<TextMeshProUGUI>();

    }
}