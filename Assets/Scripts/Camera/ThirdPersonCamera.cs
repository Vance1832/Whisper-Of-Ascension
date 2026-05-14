using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2.2f, -4.5f);
    public float followSpeed = 10f;
    public float lookSensitivity = 2.0f;
    public float pitchMin = -25f;
    public float pitchMax = 60f;

    private float yaw;
    private float pitch;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector2 look = ReadLookInput();
        yaw += look.x * lookSensitivity;
        pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, pitchMin, pitchMax);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position, Vector3.up);
    }

    private Vector2 ReadLookInput()
    {
        Vector2 look = Vector2.zero;
        var mouse = Mouse.current;
        if (mouse != null)
        {
            look = mouse.delta.ReadValue();
            look *= 0.06f;
        }

        var gp = Gamepad.current;
        if (gp != null)
        {
            Vector2 stick = gp.rightStick.ReadValue();
            if (stick.sqrMagnitude > 0.001f)
            {
                look = stick * 3f;
            }
        }

        return look;
    }
}
