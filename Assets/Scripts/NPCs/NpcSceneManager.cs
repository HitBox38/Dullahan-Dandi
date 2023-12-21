using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class NpcSceneManager : MonoBehaviour
{
    [SerializeField] private List<NpcPossiblePositions> npcList;

    private SceneController sceneController;

    private IEnumerator Start()
    {
        sceneController = PlayerDataManager.Instance.GetComponent<SceneController>();
        yield return new WaitForSeconds(PlayerDataManager.Instance.GetRecieverLoadDelay);

        //List<NpcPossiblePositions> possiblePositions = npcList.Where(poss => poss..requiredSceneCount <= sceneController.GetCurrentSceneCounter).ToList();

        foreach(NpcPossiblePositions npcPossible in npcList)
        {
            List<NpcTransform> npcTransformList = npcPossible.possiblePositions.Where(poss => (poss.requiredSceneCount <= sceneController.GetCurrentSceneCounter) && (poss.maxSceneCount >= sceneController.GetCurrentSceneCounter)).ToList();
            if(npcTransformList.Count <= 0) continue;
            NpcTransform npcTransform = npcTransformList[UnityEngine.Random.Range(0, npcTransformList.Count)];
            Instantiate(npcPossible.npc, npcTransform.position, npcTransform.rotation);
        }

    }
}

[System.Serializable]
public class NpcPossiblePositions
{
    public List<NpcTransform> possiblePositions;
    public GameObject npc;
}

[System.Serializable]
public class NpcTransform
{
    public int requiredSceneCount, maxSceneCount;
    public Vector3 position;
    public Quaternion rotation;
}