using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] Transform parent;

    private Vector2 mousePoint;

    [Header("Debug")]
    [SerializeField] Vector2 curLeft;
    [SerializeField] Vector2 curRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        LookAtMouse();
    }

    void LookAtMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 dir = mousePos - transform.position;

        // float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // float curAngle = transform.rotation.eulerAngles.z;

        // float clampedAngle = Mathf.Clamp(Mathf.DeltaAngle(0, targetAngle), minRotation, maxRotation);

        // transform.rotation = Quaternion.Euler(0, 0, clampedAngle);
        curLeft = -parent.transform.right;
        curRight = parent.transform.right;


    }




}
