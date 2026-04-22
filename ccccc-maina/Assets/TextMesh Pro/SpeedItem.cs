using UnityEngine;
using System.Collections;

public class SpeedItem : MonoBehaviour
{
    public float boostAmount = 5f; 
    public float duration = 3f;    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            
            playercontroler player = collision.GetComponent<playercontroler>();

            if (player != null)
            {
                player.ApplySpeedBoost(boostAmount, duration);

               
                Destroy(gameObject);
            }
        }
    }
}