using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FontsManager : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset allTextFont;

    // Start is called before the first frame update
    void Start()
    {
        TMP_Text[] textsArray = FindObjectsOfType<TMP_Text>(true);
        foreach(TMP_Text text in textsArray)
        {
            text.font = allTextFont;
        }
    }
}
