using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HamletMenus : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsCounterText;

    // Start is called before the first frame update
    private void OnEnable()
    {
        PlayerCoinsPocket.OnPlayerCoinsChange += CoinsChange;
    }

    private void OnDisable()
    {
        PlayerCoinsPocket.OnPlayerCoinsChange -= CoinsChange;
    }

    private void CoinsChange(int value)
    {
        coinsCounterText.text = value.ToString();
    }
}
