using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 60f;

    [Header("Tryb swobodny")]
    [SerializeField] private float freeDistance = 5f;
    [SerializeField] private float freeHeight   = 2f;

    [Header("Tryb celowania (PPM)")]
    [SerializeField] private float aimRightOffset = 0.7f;   // przesuniecie na prawo (ramie)
    [SerializeField] private float aimHeight      = 1.6f;   // wysokosc kamery
    [SerializeField] private float aimBackOffset  = 2.2f;   // odleglosc za plecami
    [SerializeField] private float aimTransition  = 12f;    // szybkosc przejscia

    private float _yaw;
    private float _pitch = 15f;
    private bool  _isAiming;

    public bool  IsAiming => _isAiming;
    public float Yaw      => _yaw;

    public void SetTarget(Transform t)
    {
        target = t;
        if (t != null) _yaw = t.eulerAngles.y;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    void FixedUpdate()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible   = true;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            _yaw   += delta.x * mouseSensitivity;
            _pitch -= delta.y * mouseSensitivity;
            _pitch  = Mathf.Clamp(_pitch, minPitch, maxPitch);
            _isAiming = Mouse.current.rightButton.isPressed;
        }

        Vector3    desiredPos;
        Quaternion desiredRot;

        if (_isAiming)
        {
            // Kamera nad prawym ramieniem, patrzy w kierunku celowania
            Quaternion yawRot = Quaternion.Euler(0f, _yaw, 0f);
            desiredPos = target.position
                       + Vector3.up * aimHeight
                       + yawRot * Vector3.right   * aimRightOffset
                       + yawRot * Vector3.back    * aimBackOffset;
            desiredRot = Quaternion.Euler(_pitch, _yaw, 0f);
        }
        else
        {
            // Kamera krazaca wokol gracza
            Quaternion orbitRot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3    pivot    = target.position + Vector3.up * freeHeight;
            desiredPos = pivot + orbitRot * new Vector3(0f, 0f, -freeDistance);
            desiredRot = Quaternion.LookRotation(pivot - desiredPos);
        }

        // Plynne przejscie miedzy trybami
        transform.position = Vector3.Lerp(transform.position, desiredPos, aimTransition * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, aimTransition * Time.deltaTime);
    }
}
