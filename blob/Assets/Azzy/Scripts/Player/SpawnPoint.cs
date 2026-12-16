using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    private GameObject player;
    public Transform spawn;
    
    void Awake()
    {
        player = GetComponent<GameObject>();
    }
    void Start()
    {
        transform.position = spawn.position;
    }
}
