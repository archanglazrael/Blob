using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerCollisionBox : MonoBehaviour
{
    public PlayerMovement pm;
    private BoxCollider2D collider;
    private Vector2 defaultCollisionBox;
    public Vector2 wallCollisionBox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        pm = GetComponent<PlayerMovement>();
        collider = GetComponent<BoxCollider2D>();
        defaultCollisionBox = collider.size;
    }

    // Update is called once per frame
    void Update()
    {
        if (pm.IsOnWall())
        {
            collider.size = defaultCollisionBox;

        }
        else
        {
            collider.size = wallCollisionBox;
        }

    }
}
