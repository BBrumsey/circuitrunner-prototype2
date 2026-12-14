
using UnityEngine;

public class ObstaclePatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 3f;
    public float waitTime = 0.5f;
    public bool startAtPointA = true;

    private Transform target;
    private float waitTimer;

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogWarning("Patrol points are missing!", this);
            enabled = false;
            return;
        }

        if (startAtPointA)
        {
            transform.position = new Vector3(
                pointA.position.x,
                pointA.position.y,
                transform.position.z
            );
        }

        target = pointB;
    }

    void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            target = target == pointA ? pointB : pointA;
            waitTimer = waitTime;
        }
    }
}
