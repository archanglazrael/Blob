using UnityEngine;
using UnityEngine.SceneManagement;

public class NextArea : MonoBehaviour
{
    public Collider2D nextArea;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene("Level 2");
    }
}
