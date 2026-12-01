using UnityEngine;

public class StationTarget : MonoBehaviour
{
    public enum TargetKind { Beacon, Console, Supply }
    public TargetKind kind;
    public bool Used { get; private set; }
    Vector3 originalScale;
    void Awake() { originalScale = transform.localScale; }
    public void Mark(bool used)
    {
        Used = used;
        transform.localScale = originalScale * (used ? 0.7f : 1f);
    }
}