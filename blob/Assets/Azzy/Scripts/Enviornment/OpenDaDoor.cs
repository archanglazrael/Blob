using UnityEngine;

public class OpenDaDoor : MonoBehaviour
{
    public Collider2D door;
    public GameObject daDoor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            DESTORYALLHUMANS();
        }
    }
    private void DESTORYALLHUMANS()
    {   
        Destroy(daDoor);
        Destroy(this.gameObject);
        
    }
}
