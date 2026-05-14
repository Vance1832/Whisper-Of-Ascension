using UnityEngine;

public class FloatBob : MonoBehaviour
{
    public float amplitude = 0.08f;
    public float frequency = 1.0f;

    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.localPosition = startPos + new Vector3(0f, offset, 0f);
    }
}
