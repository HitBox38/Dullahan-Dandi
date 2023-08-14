using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NpcDialogDataHolder", menuName = "ScriptableObjects/DialogDataHolder")]
public class DialogHolderDataSO : ScriptableObject
{
    public TextAsset[] dialogsJsons;
}
