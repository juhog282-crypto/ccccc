using Cinemachine;
using System.Runtime.CompilerServices;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.Collections;

public class playercontroler : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    private bool isInvincible = false;
    private Rigidbody2D rb;
    private Animator pAni;
    private bool isGrounded;
    private float moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pAni = GetComponent<Animator>();
    }

    private void Update()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        moveInput = input.x;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            pAni.SetTrigger("Jump");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Item"))
        {
            isInvincible = true;
            GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.5f); 
            Invoke("DeactivateInvincibility", 3f); 
            Destroy(collision.gameObject);
        }

        
        if (collision.CompareTag("Respawn") || collision.CompareTag("Enemy"))
        {
            if (!isInvincible) 
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        if (collision.CompareTag("Finish"))
        {
            collision.GetComponent<Level_Object>().MoveToNextLevel();
        }
    }
    public void ApplySpeedBoost(float amount, float time)
    {
        StartCoroutine(SpeedBoostRoutine(amount, time));
    }

    private IEnumerator SpeedBoostRoutine(float amount, float time)
    {
        moveSpeed += amount; 
        GetComponent<SpriteRenderer>().color = Color.cyan; 

        yield return new WaitForSeconds(time); 

        moveSpeed -= amount;
        GetComponent<SpriteRenderer>().color = Color.white; 
    }
    public void ApplyJumpBoost(float amount, float time)
    {
        StartCoroutine(JumpBoostRoutine(amount, time));
    }

    private IEnumerator JumpBoostRoutine(float amount, float time)
    {
       
        jumpForce += amount;
        GetComponent<SpriteRenderer>().color = Color.yellow; 

        yield return new WaitForSeconds(time);

        jumpForce -= amount;
        GetComponent<SpriteRenderer>().color = Color.white;
    }
    void DeactivateInvincibility()
    {
        isInvincible = false;
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1f); 
    }
}
