using UnityEngine;
using UnityEngine.SceneManagement;

public class item : MonoBehaviour
{

    public float moveSpeed = 2f;            

 
    public float invincibilityDuration = 3f; // 무적 시간
    public float restartDelay = 0.1f;        // 죽은 후 재시작 대기 시간
   
    private bool isInvincible = false;
    private bool isDead = false;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isDead) return;

        // 이동 처리
        float move = Input.GetAxisRaw("Horizontal"); 
        transform.Translate(Vector2.right * move * moveSpeed * Time.deltaTime);

        // 방향 전환
        if (move > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (move < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        // 1. 무적 아이템 먹기
        if (collision.CompareTag("Item"))
        {
            EatItem();
            Destroy(collision.gameObject);
            return; 
        }

        // 2. 함정 충돌 )
        if (collision.CompareTag("Respawn"))
        {
            
            if (isInvincible == false)
            {
                PlayerDie();
            }
            else
            {
                Debug.Log("현재 무적이라 죽지 않음!");
            }
        }
    }

    void EatItem()
    {
        isInvincible = true;
        
        spriteRenderer.color = new Color(1, 1, 1, 0.5f);

        CancelInvoke(nameof(DeactivateInvincibility));
        Invoke(nameof(DeactivateInvincibility), invincibilityDuration);
    }

    void DeactivateInvincibility()
    {
        isInvincible = false;
        
        spriteRenderer.color = new Color(1, 1, 1, 1f);
    }

    void PlayerDie()
    {
       
        isDead = true;
        Invoke(nameof(RestartScene), restartDelay);
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}