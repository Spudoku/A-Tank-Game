using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] Transform parent;

    private Vector2 mousePoint;

    [Header("Debug")]
    [SerializeField] Vector2 curLeft;
    [SerializeField] Vector2 curRight;

    [SerializeField] float minRotation = -90f;
    [SerializeField] float maxRotation = 90f;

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


        Vector3 localMousePos = transform.parent.InverseTransformPoint(mousePos);
        Vector3 dir = localMousePos - transform.localPosition;

        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Clamp the angle within the defined limits
        float currentLocalAngle = transform.localEulerAngles.z;

        float deltaAngle = Mathf.DeltaAngle(currentLocalAngle, targetAngle);

        float clampedAngle = Mathf.Clamp(currentLocalAngle + deltaAngle, minRotation, maxRotation);

        // Apply the clamped angle to the object's local rotation
        transform.localRotation = Quaternion.Euler(0, 0, clampedAngle);


    }




}
