using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;

public class DialogChoise : MonoBehaviour
{
    public static event Action<Choice> OnPlayerChooseAnswer;
    public Choice Choice {get; private set;} = null;

    [SerializeField] private TextMeshProUGUI buttonText;

    public void SetChoice(Choice c)
    {
        Choice = c;
        buttonText.text = c.text;
    }

    public void PlayerChoose()
    {
        OnPlayerChooseAnswer?.Invoke(Choice);
    }

    public void MarkOutChoice()
    {
        buttonText.fontStyle = FontStyles.Strikethrough;
        GetComponent<Button>().enabled = false;
    }
}
