using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class NextArea2 : MonoBehaviour
{
    private void Start()
    {
        nextArea = GetComponent<BoxCollider2D>();
        
        
        nextArea.isTrigger = true;
        

    }
    public Collider2D nextArea;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene("Level 3");
    }
}
