using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] Transform playerPosition;

    [SerializeField] float maxDistance = 50f;

    [SerializeField] Vector3 offset;

    LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, playerPosition.position);

        if(distance < maxDistance)
        {
            lineRenderer.enabled = true;

            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, playerPosition.position + offset);
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }
}
