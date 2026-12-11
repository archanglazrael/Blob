using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof (BoxCollider2D))]
public class NextArea : MonoBehaviour
{
    private void Start()
    {
        nextArea = GetComponent<BoxCollider2D>();
        
        
        nextArea.isTrigger = true;
        
        
    }
    public Collider2D nextArea;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene("Level 2");
    }
}
