using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private Image reloadActiveImage;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TextMeshProUGUI healthHUD;
    [SerializeField] private GameObject statsHUD;

    [Header("Arrow Indicator of Objectives")]
    [SerializeField] private LayerMask indicatorObjectiveLayers;
    [SerializeField] private float objectiveScannerSize = 25;
    [SerializeField] private int maxNumberOfIndicators = 4;
    [SerializeField] private GameObject inidcatorPrefab;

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
        if (sc.GetCurrentSceneIndex == sc.GetHamletSceneIndex)
        {
            UnityEngine.Debug.Log("disable in if");
            healthBarFill.transform.parent.gameObject.SetActive(false);
            statsHUD.SetActive(false);
        }
        UnityEngine.Debug.Log($"{sc.GetCurrentSceneIndex} || {sc.GetHamletSceneIndex} disabled");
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
        if (_currentPlayerHealth)
        {
            // health UI
            healthBarFill.fillAmount = _currentPlayerHealth.PlayerHealth / _currentPlayerHealth.PlayerMaxHealth;
            healthHUD.text = (int)_currentPlayerHealth.PlayerHealth + "/" + (int)_currentPlayerHealth.PlayerMaxHealth;
            /*
            // arrow indicator for objective
            Collider[] objectives = Physics.OverlapSphere(_currentPlayerHealth.transform.position, objectiveScannerSize, indicatorObjectiveLayers);
            if(objectives.Length > 0)
            {
                for(int i = 0; i < objectives.Length; i++)
                {
                    if(i > maxNumberOfIndicators) break;
                    Collider objective = objectives[i];
                    Vector3 dirToObjectiveFromPlayer = objective.transform.position - _currentPlayerHealth.transform.position;

                }
            }
            if(objectives.Length < maxNumberOfIndicators)
            {

            }
            */
        }
    }

    // Update is called once per frame
    private void UpdateHolderUI(Head head)
    {
        if (_currentHead != head)
        {
            _currentHead = head;
            _currentHeadAbilities = head.GetComponent<HeadAbilityBase>();
            if (head != null)
                head.OnHeadUseActive += OnHeadUsedActive;
            else
                head.OnHeadUseActive -= OnHeadUsedActive;
        }
    }

    private void DisableHealthBar()
    {
        healthBarFill.enabled = false;
        healthHUD.enabled = false;
    }

    private void OnHeadUsedActive(bool releasedButton)
    {
        if (releasedButton)
        {
            loadUICoroutine ??= StartCoroutine(HeadReloaderDelayed());
        }
    }

    private IEnumerator HeadReloaderDelayed()
    {
        yield return new WaitForSeconds(_currentHeadAbilities.GetActiveTime);
        StartCoroutine(FillImageOverTime(_currentHeadAbilities.GetActiveReloaderTime, _currentHeadAbilities.AbilityLevel));
    }

    private IEnumerator FillImageOverTime(float activeAbilityReloadTime, int abilityLevel)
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
