using UnityEngine;

// Цей скрипт тільки повертає башту в той бік, куди дивиться камера.
public class TurretRotation : MonoBehaviour
{
    public Transform turretPivot;       // об'єкт башти
    public CameraFollow cameraFollow;   // якщо порожньо, знайдеться сама
    public float turnSpeed = 200f;      // макс. швидкість повороту (градусів за секунду)

    // Якщо ствол дивиться не туди, куди приціл, спробуй 90, -90 або 180
    public float modelYawOffset = 0f;

    // Щоб інші скрипти (стрільба тощо) могли взяти башту
    public Transform TurretPivot
    {
        get { return turretPivot; }
    }

    void Start()
    {
        if (cameraFollow == null)
        {
            cameraFollow = FindObjectOfType<CameraFollow>();
        }
    }

    void Update()
    {
        if (turretPivot == null || cameraFollow == null)
        {
            return;
        }

        float currentYaw = turretPivot.eulerAngles.y;
        // Дивимось від башти на точку прицілу (камера стоїть позаду, тому
        // просто повторити кут камери недостатньо)
        Vector3 toAim = cameraFollow.AimPoint - turretPivot.position;
        toAim.y = 0f;

        float wantedYaw = cameraFollow.AimYaw;
        if (toAim.sqrMagnitude > 4f) // якщо ціль далі ніж 2 метри
        {
            wantedYaw = Mathf.Atan2(toAim.x, toAim.z) * Mathf.Rad2Deg;
        }
        wantedYaw = wantedYaw + modelYawOffset;

        float newYaw = Mathf.MoveTowardsAngle(currentYaw, wantedYaw, turnSpeed * Time.deltaTime);

        // Крутимо тільки навколо вертикальної осі
        turretPivot.rotation = Quaternion.AngleAxis(newYaw - currentYaw, Vector3.up) * turretPivot.rotation;
    }
}