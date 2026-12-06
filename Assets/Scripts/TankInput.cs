using UnityEngine;

// Цей скрипт тільки читає кнопки і миша. Більше нічого не робить.
public class TankInput : MonoBehaviour
{
    public float MoveInput;    // -1 назад, 0 стоїмо, 1 вперед
    public float TurnInput;    // -1 вліво, 0 прямо, 1 вправо
    public float TurretKeyInput;   // -1 (Z), 0, 1 (X)
    public float TurretMouseInput; // рух миші по X
    public float MouseYInput;      // рух миші по Y (нахил камери)

    void Update()
    {
        // Рух: W/S або стрілки
        MoveInput = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            MoveInput = 1f;
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            MoveInput = -1f;
        }

        // Поворот: A/D або стрілки
        TurnInput = 0f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            TurnInput = 1f;
        }
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            TurnInput = -1f;
        }

        // Башта: Z і X
        TurretKeyInput = 0f;
        if (Input.GetKey(KeyCode.Z))
        {
            TurretKeyInput = -1f;
        }
        if (Input.GetKey(KeyCode.X))
        {
            TurretKeyInput = 1f;
        }

        // Башта: миша
        TurretMouseInput = Input.GetAxis("Mouse X");
        MouseYInput = Input.GetAxis("Mouse Y");
    }
}