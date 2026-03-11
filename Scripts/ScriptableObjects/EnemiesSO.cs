using UnityEngine;

[System.Serializable]

public class EnemyTypes
{
    public GameObject prefab;
    public string name;
    public float spawnWeight = 1f;
}

[CreateAssetMenu()]

public class EnemiesSO : ScriptableObject
{
    public EnemyTypes[] enemies;
}
