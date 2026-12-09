using UnityEngine;

public class Hover : MonoBehaviour
{
    [SerializeField] private float hoverHeight = 1f;
    [SerializeField] private float hoverPeriod = 1f;
    private float originalY;

    void Start()
    {
        originalY = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        float newY = originalY + Mathf.Cos(Time.time * (2f * Mathf.PI / hoverPeriod)) * -hoverHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
