using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Bounty", menuName = "ScriptableObjects/Bounty")]
public class BountySO : ScriptableObject
{
    public string bountyName;
    public string target { get; set; } = "";
    public string bountyDescription;
    public Sprite locationIcon;
    [Range(0f, 100f)] public float bountyChancesToAppear;
    public int minModifierAmount;
    public int maxModifierAmount;
    public int coinsReward;
    public List<BountyModifierSO> allBountyModifiers = new();
    public List<BountyModifierSO> bountyPredefinedModifiers = new();
    public List<BountyModifierSO> bountyModifiers = new();
    public int huntDifficulty;
    public int huntLength;

    public List<EnemyWaveLevel> levels = new();

    public void SetModifiers(List<BountyModifierSO> modifiers)
    {
        allBountyModifiers = new();
        bountyModifiers = modifiers;
        if (bountyModifiers.Count > 0) allBountyModifiers.AddRange(bountyModifiers);
        if (bountyPredefinedModifiers.Count > 0) allBountyModifiers.AddRange(bountyPredefinedModifiers);
    }
}

[System.Serializable]
public class EnemyWaveLevel
{
    public int minAcceptableRoomLevel, maxAcceptableRoomLevel;
    public float timeBetweenWaves;
    public List<EnemyWave> waves = new();
}

[System.Serializable]
public class EnemyWave
{
    public int amountOfEnemiesMin, amountOfEnemiesMax;
    public float timeBetweenSpawns;
    public List<GameObject> enemiesToSpawnInWave = new();

    public List<GameObject> EnemiesListToReturn(int roomIndex, float amountMultiplier)
    {
        List<GameObject> waveEnemies = new();
        int amount = Mathf.RoundToInt(UnityEngine.Random.Range(amountOfEnemiesMin, amountOfEnemiesMax) * amountMultiplier * roomIndex / (roomIndex / 2));
        for (int i = 0; i < amount; i++)
        {
            int enemyIndex = UnityEngine.Random.Range(0, enemiesToSpawnInWave.Count);
            waveEnemies.Add(enemiesToSpawnInWave[enemyIndex]);
        }
        return waveEnemies;
    }
}
