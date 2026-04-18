using UnityEngine;
using UnityEngine.SceneManagement;

public class item : MonoBehaviour
{
    private bool isInvincible = false;
    public float invincibilityDuration = 3f;
    private Animator pAni; // 애니메이터 변수 추가

    private void Awake()
    {
        // 시작할 때 애니메이터 컴포넌트를 가져옵니다.
        pAni = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. 무적 아이템 충돌
        if (collision.CompareTag("Item"))
        {
            isInvincible = true;

            // ★ 애니메이터에 'ItemEat'이라는 트리거를 작동시킵니다.
            if (pAni != null)
            {
                pAni.SetTrigger("ItemEat");
            }

            Invoke(nameof(DeactivateInvincibility), invincibilityDuration);
            Destroy(collision.gameObject);
        }

        // 2. 함정(Resspawn)  충돌
        if (collision.CompareTag("Resspawn"))
        {
            if (!isInvincible)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void DeactivateInvincibility()
    {
        isInvincible = false;
        
    }
}