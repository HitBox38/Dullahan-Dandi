using UnityEngine;

[CreateAssetMenu(fileName = "NpcDialogDataHolder", menuName = "ScriptableObjects/DialogDataHolder")]
public class DialogHolderDataSO : ScriptableObject
{
    public TextAsset[] dialogsJsons;
}
