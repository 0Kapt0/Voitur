using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-200)]
public class StationControls : MonoBehaviour
{
    public InputActionMap Game { get; private set; }
    public InputAction Move, MouseLook, StickLook, Fire, Reload, Use, Scan;
    public bool Capturing { get; private set; }
    public bool Paused { get; private set; }
    public bool CanPlay => !Paused && !Capturing && Time.frameCount > resumeFrame;
    int resumeFrame = -1;
    private Controls controls;
    InputActionRebindingExtensions.RebindingOperation capture;
    const string Key = "station.use.binding";

    void Awake()
    {
        controls = new Controls();

        Game = new InputActionMap("Gameplay");
        Move = Game.AddAction("Move", InputActionType.Value);
        Move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/W").With("Down", "<Keyboard>/S")
            .With("Left", "<Keyboard>/A").With("Right", "<Keyboard>/D");
        Move.AddBinding("<Gamepad>/leftStick");
        MouseLook = Game.AddAction("MouseLook", InputActionType.Value, "<Mouse>/delta");
        StickLook = Game.AddAction("StickLook", InputActionType.Value, "<Gamepad>/rightStick");
        Fire = Button("Fire", "<Mouse>/leftButton", "<Gamepad>/rightTrigger");
        Reload = Button("Reload", "<Keyboard>/r", "<Gamepad>/buttonWest");
        Use = Button("Use", "<Keyboard>/e", "<Gamepad>/buttonSouth");
        Scan = Game.AddAction("Scan", InputActionType.Button,
                              "<Keyboard>/space", interactions: "hold(duration=0.5)");

        if (PlayerPrefs.HasKey(Key))
            Game.LoadBindingOverridesFromJson(PlayerPrefs.GetString(Key));
    }

    InputAction Button(string name, string keyboardOrMouse, string pad)
    {
        var action = Game.AddAction(name, InputActionType.Button, keyboardOrMouse);
        action.AddBinding(pad);
        return action;
    }

    void OnEnable() { if (!Paused) Game.Enable(); }
    void OnDisable() { capture?.Cancel(); Game.Disable(); }

    void Update()
    {
        if (CanPlay && Keyboard.current != null && Keyboard.current.f2Key.wasPressedThisFrame)
        {
            Capturing = true;
            Game.Disable();
            capture = Use.PerformInteractiveRebinding(0)
                .WithControlsHavingToMatchPath("<Keyboard>")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnCancel(_ => FinishCapture(false))
                .OnComplete(_ => FinishCapture(true));
            capture.Start();
            Debug.Log("Appuie sur une touche pour Interagir. Échap annule.");
        }
    }

    void FinishCapture(bool save)
    {
        if (save)
        {
            PlayerPrefs.SetString(Key, Game.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        }
        capture.Dispose();
        capture = null;
        Capturing = false;
        resumeFrame = Time.frameCount;
        if (isActiveAndEnabled && !Paused) Game.Enable();
        Debug.Log("Interagir : " + Use.GetBindingDisplayString(0));
    }

    public void SetPaused(bool value)
    {
        Paused = value;
        if (value) Game.Disable();
        else { Game.Enable(); resumeFrame = Time.frameCount; }
    }
}