using UnityEngine;

[CreateAssetMenu(menuName = "Station/Emitter Config")]
public class EmitterConfig : ScriptableObject
{
    [Min(1)] public int capacity = 2;
    [Min(0)] public int startingReserve = 3;
    [Min(0.01f)] public float shotDelay = 0.25f, reloadTime = 1f;
}