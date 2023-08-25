using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HamletMenus : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinsCounterText;

    private SceneController sc = null;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        sc ??= PlayerDataManager.Instance.GetComponent<SceneController>();
        if(sc.GetCurrentSceneIndex == sc.GetGameRunsSceneIndex) coinsCounterText.transform.parent.gameObject.SetActive(false);
    }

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
