using UnityEngine;
using UnityEngine.InputSystem;

public class StationTrace : MonoBehaviour
{
    StationControls controls;
    void OnEnable()
    {
        controls = GetComponent<StationControls>();
        controls.Scan.started += Trace;
        controls.Scan.performed += Trace;
        controls.Scan.canceled += Trace;
        controls.Use.performed += Trace;
    }
    void OnDisable()
    {
        controls.Scan.started -= Trace;
        controls.Scan.performed -= Trace;
        controls.Scan.canceled -= Trace;
        controls.Use.performed -= Trace;
    }
    void Trace(InputAction.CallbackContext ctx)
    {
        Debug.Log(ctx.action.name + " : " + ctx.phase + " via " + ctx.control.displayName);
    }
}