using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private Image reloadActiveImage;
    [SerializeField] private Image healthBarFill;

    private Head _currentHead = null;
    private HeadAbilityBase _currentHeadAbilities = null;
    private PlayerHealthManager _currentPlayerHealth;
    private Coroutine loadUICoroutine;
    private SceneController sc = null;

    private void Awake()
    {
        _currentPlayerHealth = FindObjectOfType<PlayerHealthManager>();
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);
        sc ??= PlayerDataManager.Instance.GetComponent<SceneController>();
        if(sc.GetCurrentSceneIndex == sc.GetHamletSceneIndex)
        {
            healthBarFill.transform.parent.gameObject.SetActive(false);
        }
    }

    // Start is called before the first frame update
    private void OnEnable()
    {
        PlayerHeadHolder.OnActivateHeadObject += UpdateHolderUI;
        PlayerHealthManager.OnPlayerDied += DisableHealthBar;
    }

    private void OnDisable()
    {
        PlayerHeadHolder.OnActivateHeadObject -= UpdateHolderUI;
        PlayerHealthManager.OnPlayerDied -= DisableHealthBar;
    }

    private void Update()
    {
        if(_currentPlayerHealth) 
        {
            healthBarFill.fillAmount = _currentPlayerHealth.PlayerHealth / _currentPlayerHealth.PlayerMaxHealth;
        }
    }

    // Update is called once per frame
    private void UpdateHolderUI(Head head)
    {
        if(_currentHead != head)
        {
            _currentHead = head;
            _currentHeadAbilities = head.GetComponent<HeadAbilityBase>();
            if(head != null)
                head.OnHeadUseActive += OnHeadUsedActive;
            else
                head.OnHeadUseActive -= OnHeadUsedActive;
        }
    }

    private void DisableHealthBar()
    {
        healthBarFill.enabled = false;
    }

    private void OnHeadUsedActive(bool releasedButton)
    {
        if(releasedButton)
        {
            loadUICoroutine ??= StartCoroutine(HeadReloaderDelayed());
        }
    }

    private IEnumerator HeadReloaderDelayed()
    {
        yield return new WaitForSeconds(_currentHeadAbilities.GetActiveTime);
        StartCoroutine(FillImageOverTime(_currentHeadAbilities.GetActiveReloaderTime, _currentHeadAbilities.AbilityLevel));
    }

    IEnumerator FillImageOverTime(float activeAbilityReloadTime, int abilityLevel)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();

        float totalWaitTime = activeAbilityReloadTime / abilityLevel;
        while (stopwatch.Elapsed.TotalSeconds < totalWaitTime)
        {
            float fillAmount = (float)stopwatch.Elapsed.TotalSeconds / totalWaitTime;
            reloadActiveImage.fillAmount = fillAmount;
            yield return null;
        }

        stopwatch.Stop();
        reloadActiveImage.fillAmount = 0f;
        loadUICoroutine = null;
    }
}
