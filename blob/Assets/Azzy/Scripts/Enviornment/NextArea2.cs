using UnityEngine;
using UnityEngine.SceneManagement;

public class NextArea2 : MonoBehaviour
{
    public Collider2D nextArea;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene("Level 3");
    }
}
