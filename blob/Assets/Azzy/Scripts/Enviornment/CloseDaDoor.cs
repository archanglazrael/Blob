using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class CloseDaDoor : MonoBehaviour
{
    public Collider2D door;
    public GameObject daDoor;

    private SpriteRenderer SR;
    private BoxCollider2D Col;
    public Image crystal;

    private void Awake()
    {
        SR = GetComponent<SpriteRenderer>();
        Col = GetComponent<BoxCollider2D>();
        crystal.enabled = false;
        Col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DESTORYALLHUMANS();
            GotTheSpinnyThang();
        }
    }
    private void DESTORYALLHUMANS()
    {
        BoxCollider2D doorCol = daDoor.GetComponent<BoxCollider2D>();
        SpriteRenderer doorRen = daDoor.GetComponent<SpriteRenderer>();
        doorCol.enabled = true;
        doorRen.enabled = true;
        
    }
    private void GotTheSpinnyThang()
    {
        SR.enabled = false;
        Col.enabled = false;
        crystal.enabled = true;
    }

}
