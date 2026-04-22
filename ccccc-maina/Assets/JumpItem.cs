using UnityEngine;

public class JumpItem : MonoBehaviour
{
    public float jumpBoostAmount = 5f; 
    public float duration = 5f;       

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playercontroler player = collision.GetComponent<playercontroler>();
            if (player != null)
            {
                player.ApplyJumpBoost(jumpBoostAmount, duration);
                Destroy(gameObject); 
            }
        }
    }
}