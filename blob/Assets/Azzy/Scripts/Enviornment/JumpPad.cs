using UnityEngine;

[RequireComponent(typeof (BoxCollider2D))]
public class JumpPad : MonoBehaviour
{
    private BoxCollider2D Col;
    public float fORCE = 20000000000f;
    private void Start()
    {
        Col = GetComponent<BoxCollider2D>();
    }
    void DIE()
    {
        Application.Quit();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            rb.AddForceY(fORCE, ForceMode2D.Impulse);
        }
        else
        //this will never run, but if it did, itd be funny
        {
            DIE();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#endif
        }
    }
}
