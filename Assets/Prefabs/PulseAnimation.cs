using UnityEngine;

public class PulseAnimation : MonoBehaviour
{
    // How big and small the pulse will be
    public float minScale = 0.9f;
    public float maxScale = 1.1f;
    // How fast the pulse is
    public float speed = 2.0f;

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        // Calculate a new scale using a sine wave to create a smooth pulse
        float scale = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(Time.time * speed) + 1.0f) / 2.0f);
        transform.localScale = initialScale * scale;
    }
}