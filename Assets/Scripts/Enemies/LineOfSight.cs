using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineOfSight : MonoBehaviour
{
    public float fovCone;
    public float sightRange;

    public LayerMask layerMask;
    public bool enableLaser = true;

    private LineRenderer lineRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        layerMask = LayerMask.GetMask(new string[] { "Ground", "Default" });
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;

        Physics2D.queriesStartInColliders = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (enableLaser)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, sightRange, layerMask);
            Vector3 sightPoint;
            if (hit.collider != null)
            {
                sightPoint = hit.point;
            }
            else
            {
                sightPoint = transform.position + transform.right * sightRange;
            }

            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, sightPoint);
        }

    }

    public bool CanSeeGO(GameObject go, float range)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, go.transform.position - transform.position, range, layerMask);
        // Debug.DrawLine(transform.position, hit.point, Color.blue, 5f);
        // Debug.Log($"[LineOfSight.CanSeeGO] trying to look at {go} at range {range}; hit.position is {hit.point}");
        if (hit.collider != null && hit.collider.gameObject.Equals(go))
        {
            return true;
        }
        return false;
    }

    public bool CanSeeGO(GameObject go, float range, LayerMask lm)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + 1.1f * transform.localScale.x * (go.transform.position - transform.position).normalized, (go.transform.position - transform.position) + (go.transform.position - transform.position) * transform.localScale.x, range, lm);
        if (hit.collider != null && hit.collider.gameObject.Equals(go))
        {
            return true;
        }
        return false;
    }

    public float DistanceUntilObject(Vector2 start, Vector2 dir, float range = Mathf.Infinity)
    {
        RaycastHit2D hit = Physics2D.Raycast(start, dir, range);
        if (hit.collider != null)
        {
            return Vector2.Distance(start, hit.point);
        }
        return Mathf.Infinity;
    }



}
