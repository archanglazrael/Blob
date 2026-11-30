using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class KillPlayer : MonoBehaviour
{
    public GameObject player;
    public Transform respawnPoint;
    public float afterDeathCooldown = 1f;
    

    public ParticleSystem DIE;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Dies(other.gameObject.GetComponent<SpriteRenderer>(), other.gameObject.GetComponent<PlayerMovement>()));
        }
    }

    IEnumerator Dies(SpriteRenderer dietSprite, PlayerMovement moveent)
    {
        Vector2 DeathPos = player.transform.position;

        DIE.gameObject.transform.position = DeathPos;
        dietSprite.enabled = false;
        moveent.enabled = false;
        moveent.gameObject.GetComponent<Rigidbody2D>().linearVelocityX = 0;
        DIE.Play();
        yield return new WaitForSeconds(afterDeathCooldown);
        player.transform.position = respawnPoint.position;
        dietSprite.enabled = true;
        moveent.enabled = true;
    }
}
