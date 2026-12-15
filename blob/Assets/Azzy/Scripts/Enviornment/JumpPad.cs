using UnityEngine;

[RequireComponent(typeof (BoxCollider2D))]
public class JumpPad : MonoBehaviour
{
    private BoxCollider2D Col;
    private void Start()
    {
        Col = GetComponent<BoxCollider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        
    }
}
