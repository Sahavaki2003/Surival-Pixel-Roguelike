
using UnityEngine;

public class RotationGun : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 360f;

    private const float MinLimit = 240f;
    private const float MaxLimit = 300f;

    private float currentAngle;
    private float previousTargetAngle;

    private void Start()
    {
        currentAngle = transform.eulerAngles.z;
        previousTargetAngle = currentAngle;
    }

    private void Update()
    {
        if (target == null)
            return;

        RotateToTarget();
    }

    private void RotateToTarget()
    {
        Vector2 direction = target.position - transform.position;

        float targetAngle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        if (targetAngle < 0)
            targetAngle += 360f;

        // Kiểm tra hướng di chuyển của góc mục tiêu
        float delta = Mathf.DeltaAngle(
            previousTargetAngle,
            targetAngle
        );

        // Nếu mục tiêu đi vào vùng cấm từ phía 240 độ
        if (previousTargetAngle <= MinLimit &&
            targetAngle > MinLimit &&
            targetAngle < MaxLimit &&
            delta > 0)
        {
            currentAngle = MaxLimit;
        }
        // Nếu mục tiêu đi vào vùng cấm từ phía 300 độ
        else if (previousTargetAngle >= MaxLimit &&
                 targetAngle > MinLimit &&
                 targetAngle < MaxLimit &&
                 delta < 0)
        {
            currentAngle = MinLimit;
        }
        else
        {
            currentAngle = Mathf.MoveTowardsAngle(
                currentAngle,
                targetAngle,
                rotationSpeed * Time.deltaTime
            );
        }

        // Không cho phép góc xoay nằm trong vùng cấm
        if (currentAngle > MinLimit && currentAngle < MaxLimit)
        {
            currentAngle = targetAngle < 270f
                ? MinLimit
                : MaxLimit;
        }

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            currentAngle
        );

        previousTargetAngle = targetAngle;
    }
}
