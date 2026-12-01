using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class StationMission : MonoBehaviour
{
    [SerializeField] EmitterConfig config;
    [SerializeField] Transform aim;
    [SerializeField] GameObject door;
    [SerializeField] StationTarget[] targets;
    public enum WeaponState { Ready, Delay, Reloading }
    public WeaponState State { get; private set; }
    public int Ammo { get; private set; }
    public int Reserve { get; private set; }
    public int Lit { get; private set; }
    public int Capacity => config.capacity;
    public bool Open => !door.activeSelf;
    public event Action<string> Changed;
    public event Action<StationTarget> BeaconLit;
    public StationTarget Focus { get; private set; }
    StationControls controls;
    float remaining;

    void Awake() { controls = GetComponent<StationControls>(); }
    void Start() { ResetMission(); }

    void Update()
    {
        if (!controls.CanPlay) return;
        if (Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame)
        {
            ResetMission();
            return;
        }
        TickWeapon();
        Focus = FindTarget(2.5f);
        if (controls.Reload.WasPressedThisFrame()) TryReload();
        if (controls.Fire.WasPressedThisFrame()) TryFire();
        if (controls.Use.WasPressedThisFrame()) Interact(FindTarget(2.5f));
    }

    StationTarget FindTarget(float range)
    {
        if (Physics.Raycast(aim.position, aim.forward, out RaycastHit hit, range,
                            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return hit.collider.GetComponentInParent<StationTarget>();
        return null;
    }

    void TickWeapon()
    {
        if (State == WeaponState.Ready) return;
        remaining -= Time.deltaTime;
        if (remaining > 0f) return;
        bool reloaded = State == WeaponState.Reloading;
        State = WeaponState.Ready;
        if (!reloaded) return;
        int transfer = Mathf.Min(Capacity - Ammo, Reserve);
        Ammo += transfer;
        Reserve -= transfer;
        Signal("Recharge terminée");
    }

    void TryReload()
    {
        if (State != WeaponState.Ready || Ammo == Capacity || Reserve == 0) return;
        State = WeaponState.Reloading;
        remaining = config.reloadTime;
        Signal("Recharge en cours");
    }

    void TryFire()
    {
        if (State != WeaponState.Ready) return;
        if (Ammo == 0) { Signal("Vide"); return; }
        Ammo--;
        State = WeaponState.Delay;
        remaining = config.shotDelay;
        Signal("Impulsion");
        var target = FindTarget(30f);
        if (target == null || target.kind != StationTarget.TargetKind.Beacon || target.Used)
            return;
        target.Mark(true);
        Lit++;
        Signal("Balise alimentée");
        BeaconLit?.Invoke(target);
    }

    void Interact(StationTarget target)
    {
        if (target == null || target.Used) return;
        if (target.kind == StationTarget.TargetKind.Supply)
        {
            target.Mark(true);
            Reserve++;
            Signal("Charge récupérée");
        }
        if (target.kind != StationTarget.TargetKind.Console) return;
        if (Lit < 3) { Signal("Alimenter les trois balises"); return; }
        target.Mark(true);
        door.SetActive(false);
        Signal("Sortie ouverte");
    }

    void ResetMission()
    {
        foreach (var target in targets) target.Mark(false);
        door.SetActive(true);
        State = WeaponState.Ready;
        Ammo = Capacity;
        Reserve = config.startingReserve;
        Lit = 0;
        Focus = null;
        Signal("Station réinitialisée");
    }

    void Signal(string message)
    {
        Debug.Log($"{message} | charges {Ammo}/{Capacity}, réserve {Reserve}, balises {Lit}/3");
        Changed?.Invoke(message);
    }
}