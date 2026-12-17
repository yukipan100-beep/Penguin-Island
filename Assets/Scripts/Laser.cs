using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.Events;

public class Laser : MonoBehaviour
{
    [SerializeField] Transform firstMirrorPosition;
    [SerializeField] float maxDistance = 50f;
    [SerializeField] int maxReflectCount = 3; //îΩéÀâÒêî
    [SerializeField] UnityEvent lightEvent;

    LineRenderer lineRenderer;
    bool isClear = false;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return))
        {
            lightEvent?.Invoke();
        }

        float distance = Vector3.Distance(transform.position, firstMirrorPosition.position);

        if (distance < maxDistance)
        {
            Reflect();

            lineRenderer.enabled = true;
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }


    void Reflect()
    {
        List<Vector3> points = new List<Vector3>();
        Vector3 currentOrigin = transform.position;
        points.Add(currentOrigin);

        Vector3 targetPosition = firstMirrorPosition.position;
        Vector3 currentDirection = (targetPosition - transform.position).normalized;

        bool hitLightThisFrame = false;

        for (int i = 0; i <= maxReflectCount; i++)
        {
            RaycastHit hit;

            if (Physics.Raycast(currentOrigin, currentDirection, out hit, maxDistance))
            {
                points.Add(hit.point);

                if (hit.collider.CompareTag("Mirror"))
                {
                    currentOrigin = hit.point + hit.normal;

                    currentDirection = Vector3.Reflect(currentDirection, hit.normal);
                }
                else if (hit.collider.CompareTag("Light"))
                {
                    hitLightThisFrame = true;
                    break;
                }
                else
                {
                    break;
                }
            }
            else
            {
                points.Add(currentOrigin + currentDirection * maxDistance);
                break;
            }
        }

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());

        //ìîë‰Ç…åıÇ™ìñÇΩÇ¡ÇΩÇ∆Ç´
        if(hitLightThisFrame && !isClear)
        {
            isClear = true;

            lightEvent?.Invoke();
            Debug.Log("LightÇ…ìñÇΩÇËÇ‹ÇµÇΩ");
        }

        Debug.DrawRay(transform.position, currentDirection * maxDistance, Color.red);
    }
}
