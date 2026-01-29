using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PyramidFixedDrive : MonoBehaviour
{
    public float speedX = 3f; // скорость вдоль X
    public float speedY = 0f; // скорость вдоль Y 
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Ограничиваем вращение по Z/X
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ |
                         RigidbodyConstraints.FreezePositionZ;

    }

    void FixedUpdate()
    {
        // Сохраняем вертикальное падение (гравитацию)
        float verticalVelocity = rb.linearVelocity.y;

        // Скорость по X и Y фиксируем
        rb.linearVelocity = new Vector3(speedX, verticalVelocity, 0f);
    }
}
