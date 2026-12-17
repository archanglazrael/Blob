using System.Collections;
using Unity.VisualScripting;
using UnityEditor.SettingsManagement;
using UnityEngine;

public class KillPlayer : MonoBehaviour
{
    public GameObject player;
    public Transform respawnPoint;
    public float afterDeathCooldown = 1f;
    public ParticleSystem DIE;
    public float originalGravity;

    private void Awake()
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Dies(other.gameObject.GetComponent<SpriteRenderer>(), other.gameObject.GetComponent<Rigidbody2D>(), other.gameObject.GetComponent<BoxCollider2D>(), other.gameObject.GetComponent<PlayerMovement>()));
        }
        else
        {
            // dont mess with my stuff or this runs
            while (true)
            {

            }
        }
    }

    

    IEnumerator Dies(SpriteRenderer dietSprite, Rigidbody2D rb, BoxCollider2D playerCol, PlayerMovement moveent)
    {
        Vector2 DeathPos = player.transform.position;
        DIE.gameObject.transform.position = DeathPos;
        
        dietSprite.enabled = false;
        moveent.enabled = false;
        rb.gravityScale = 0;
        moveent.gameObject.GetComponent<Rigidbody2D>().linearVelocityX = 0;
        moveent.gameObject.GetComponent<Rigidbody2D>().linearVelocityY = 0;
        playerCol.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        
        
        DIE.Play(); 
        
       
        yield return new WaitForSeconds(afterDeathCooldown);
        player.transform.position = respawnPoint.position;
        playerCol.enabled = true;
        rb.gravityScale = originalGravity;
        Debug.Log("Reset");
        dietSprite.enabled = true;
        moveent.enabled = true;
    }
}
