using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(StationControls))]
public class StationMotor : MonoBehaviour
{
    [SerializeField] Transform pivot;
    [SerializeField] float speed = 4f, mouseSensitivity = 0.12f, stickSpeed = 90f;

    [Header("Headbob parameters")]
    [SerializeField] private AnimationCurve headbobCurve;
    [SerializeField] private float headbobAmp = 0.05f;
    [SerializeField] private float headbobTime = 0.5f;
    CharacterController body;
    StationControls controls;
    private Camera mainCam;
    private float headbobTimer;
    private float headHeight;
    float pitch, vertical;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        controls = GetComponent<StationControls>();
        mainCam = GetComponentInChildren<Camera>();

        headbobTimer = 0;
        headHeight = mainCam.transform.localPosition.y;
    }

    void Start() { Cursor.lockState = CursorLockMode.Locked; }
    void Update()
    {
        if (!controls.CanPlay) return;
        Vector2 look = controls.MouseLook.ReadValue<Vector2>() * mouseSensitivity
                     + controls.StickLook.ReadValue<Vector2>() * stickSpeed * Time.deltaTime;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        pivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        Vector2 move = Vector2.ClampMagnitude(controls.Move.ReadValue<Vector2>(), 1f);
        Vector3 flat = transform.right * move.x + transform.forward * move.y;
        if (body.isGrounded && vertical < 0f) vertical = -2f;
        vertical -= 18f * Time.deltaTime;
        body.Move((flat * speed + Vector3.up * vertical) * Time.deltaTime);

        headbob();
    }

    void headbob()
    {
        if (body.velocity.magnitude > 0.01f)
        {
            mainCam.transform.localPosition = new Vector3(0, headHeight + headbobCurve.Evaluate(headbobTimer / headbobTime) * headbobAmp, 0);
            headbobTimer += Time.deltaTime;
            if (headbobTimer > headbobTime)
            {
                headbobTimer = 0;
            }
        }
    }
}