using UnityEngine;

// Камера від третьої особи: стоїть за танком, мишею крутимо приціл.
// Башта сама повертається туди, куди дивиться камера (див. TurretRotation).
[DefaultExecutionOrder(100)]
public class CameraFollow : MonoBehaviour
{
    public Transform target;            // танк (PlayerTank)

    [Header("Позиція")]
    public float distance = 8f;         // відстань за танком
    public float pivotHeight = 2f;      // висота точки, на яку дивимось
    public float shoulderOffset = 0f;   // зсув вбік (наприклад 1 = через плече)

    [Header("Зум")]
    public float minDistance = 4f;      // найближче колесом миші
    public float maxDistance = 14f;     // найдалі колесом миші
    public float scrollSpeed = 20f;     // скільки метрів за один клік колеса = 2
    public float zoomFov = 35f;         // кут огляду при затиснутій правій кнопці миші
    public float zoomSpeed = 8f;        // плавність зуму

    [Header("Керування")]
    public float mouseSensitivity = 3f;
    public float keySpeed = 90f;        // швидкість повороту на Z/X (градусів за секунду)
    public float startPitch = 20f;
    public float minPitch = -5f;
    public float maxPitch = 60f;

    [Header("Перешкоди")]
    public LayerMask obstacleMask = ~0; // що камера не має проходити крізь
    public float cameraRadius = 0.3f;
    public float zoomOutSpeed = 5f;     // як швидко камера відʼїжджає назад після перешкоди

    // Куди дивиться приціл (кут по Y). Башта читає це значення.
    public float AimYaw
    {
        get { return yaw; }
    }

    // Точка, на яку вказує приціл (центр екрана). Башта цілиться в неї.
    public Vector3 AimPoint
    {
        get { return aimPoint; }
    }

    public float maxAimDistance = 200f;

    Vector3 aimPoint;
    Camera cam;
    float normalFov;
    float yaw;
    float pitch;
    float currentDistance;
    TankInput input;
    RaycastHit[] hits = new RaycastHit[8];

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("CameraFollow: не вказано Target");
            return;
        }

        input = target.GetComponent<TankInput>();

        cam = GetComponent<Camera>();
        if (cam != null)
        {
            normalFov = cam.fieldOfView;
        }

        // Починаємо з погляду вздовж корпусу танка
        yaw = target.eulerAngles.y;
        pitch = startPitch;
        currentDistance = distance;

        LockCursor(true);
    }

    void Update()
    {
        // Esc відпускає мишу, клік знову захоплює
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            LockCursor(false);
        }
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor(true);
        }

        HandleZoom();
    }

    void HandleZoom()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        // Колесо миші: ближче / далі
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * scrollSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        // Права кнопка миші: приближення (зменшуємо кут огляду)
        if (cam != null)
        {
            float wantedFov = normalFov;
            if (Input.GetMouseButton(1))
            {
                wantedFov = zoomFov;
            }
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, wantedFov, zoomSpeed * Time.deltaTime);
        }
    }

    void LateUpdate()
    {
        if (target == null || input == null)
        {
            return;
        }

        ReadLookInput();
        UpdateCameraTransform();
    }

    void ReadLookInput()
    {
        // Якщо миша не захоплена, камера не крутиться
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        yaw += input.TurretMouseInput * mouseSensitivity;
        yaw += input.TurretKeyInput * keySpeed * Time.deltaTime;

        pitch -= input.MouseYInput * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    void UpdateCameraTransform()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Точка, навколо якої літає камера
        Vector3 pivot = target.position
                      + Vector3.up * pivotHeight
                      + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * shoulderOffset;

        // Напрямок від точки до камери (назад від погляду)
        Vector3 backDirection = rotation * Vector3.back;

        // Не даємо камері заїхати в стіну чи землю
        float freeDistance = GetFreeDistance(pivot, backDirection);
        if (freeDistance < currentDistance)
        {
            currentDistance = freeDistance;   // наближаємось миттєво
        }
        else
        {
            currentDistance = Mathf.Lerp(currentDistance, freeDistance, zoomOutSpeed * Time.deltaTime);
        }

        transform.position = pivot + backDirection * currentDistance;
        transform.rotation = rotation;

        aimPoint = FindAimPoint();
    }

    // Промінь із центру камери: куди влучимо, туди і цілимось
    Vector3 FindAimPoint()
    {
        int count = Physics.RaycastNonAlloc(
            transform.position, transform.forward, hits, maxAimDistance,
            obstacleMask, QueryTriggerInteraction.Ignore);

        float nearest = maxAimDistance;

        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.transform.IsChildOf(target))
            {
                continue;
            }
            if (hits[i].distance < nearest)
            {
                nearest = hits[i].distance;
            }
        }

        return transform.position + transform.forward * nearest;
    }

    float GetFreeDistance(Vector3 pivot, Vector3 direction)
    {
        int count = Physics.SphereCastNonAlloc(
            pivot, cameraRadius, direction, hits, distance,
            obstacleMask, QueryTriggerInteraction.Ignore);

        float freeDistance = distance;

        for (int i = 0; i < count; i++)
        {
            // Сам танк не вважаємо перешкодою
            if (hits[i].collider.transform.IsChildOf(target))
            {
                continue;
            }
            if (hits[i].distance < freeDistance)
            {
                freeDistance = hits[i].distance;
            }
        }

        return Mathf.Max(freeDistance, 1f);
    }

    void LockCursor(bool locked)
    {
        if (locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}