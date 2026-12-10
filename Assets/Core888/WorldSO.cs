using UnityEngine;

[CreateAssetMenu(fileName = "WorldSO", menuName = "Scriptable Objects/WorldSO")]
public class WorldSO : ScriptableObject
{
    public LevelSO[] levels;
}