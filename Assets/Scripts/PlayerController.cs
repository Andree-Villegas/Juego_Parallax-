using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float jumpHeight = 3f;
    [SerializeField] private float jumpSpeed = 5f;

    private bool isJumping = false;
    private bool isFalling = false;
    private float jumpStartY;

    private void Update()
    {
        var axisValue = Input.GetAxisRaw("Horizontal");
        animator.SetBool("IsRunning", axisValue != 0);

        // Cambiar dirección del personaje según movimiento horizontal
        if (axisValue < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (axisValue > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        // Iniciar salto
        if (Input.GetKeyDown(KeyCode.Space) && !isJumping && !isFalling)
        {
            isJumping = true;
            jumpStartY = transform.position.y;
        }

        // Ejecutar salto
        if (isJumping)
        {
            transform.position += Vector3.up * jumpSpeed * Time.deltaTime;
            if (transform.position.y >= jumpStartY + jumpHeight)
            {
                isJumping = false;
                isFalling = true;
            }
        }

        // Ejecutar caída
        if (isFalling)
        {
            transform.position -= Vector3.up * jumpSpeed * Time.deltaTime;
            if (transform.position.y <= jumpStartY)
            {
                transform.position = new Vector3(transform.position.x, jumpStartY, transform.position.z);
                isFalling = false;
            }
        }
    }
}
