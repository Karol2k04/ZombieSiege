using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed     = 6f;
    [SerializeField] private float rotationSpeed = 10f;

    private Animator            _animator;
    private ThirdPersonCamera   _cam;

    void Start()
    {
        _animator = GetComponentInChildren<Animator>();
        _cam      = FindObjectOfType<ThirdPersonCamera>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        Vector3 input = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) input += Vector3.forward;
        if (Keyboard.current.sKey.isPressed) input += Vector3.back;
        if (Keyboard.current.aKey.isPressed) input += Vector3.left;
        if (Keyboard.current.dKey.isPressed) input += Vector3.right;

        bool isAiming  = _cam != null && _cam.IsAiming;
        bool isMoving  = input.magnitude > 0.01f;

        _animator?.SetBool("IsRunning", isMoving);

        if (isAiming)
        {
            // Gracz natychmiast obraca sie twarzą w strone celowania
            Quaternion aimRot = Quaternion.Euler(0f, _cam.Yaw, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, aimRot, rotationSpeed * 2f * Time.deltaTime);

            // Ruch wzgledem kierunku w ktory patrzy gracz (strafe)
            if (isMoving)
            {
                Vector3 moveDir = transform.forward * input.z + transform.right * input.x;
                transform.position += moveDir.normalized * moveSpeed * Time.deltaTime;
            }
        }
        else
        {
            if (!isMoving) return;

            // Ruch wzgledem kamery, gracz obraca sie w kierunku ruchu
            Vector3 camForward = _cam != null
                ? Vector3.ProjectOnPlane(_cam.transform.forward, Vector3.up).normalized
                : Vector3.forward;
            Vector3 camRight = _cam != null
                ? Vector3.ProjectOnPlane(_cam.transform.right, Vector3.up).normalized
                : Vector3.right;

            Vector3 moveDir = (camForward * input.z + camRight * input.x).normalized;
            transform.position += moveDir * moveSpeed * Time.deltaTime;

            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }
}
