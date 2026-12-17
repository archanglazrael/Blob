using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class OpenDaDoor : MonoBehaviour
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

        else
        {
            while (true)
            {

            }
        }
    }
    private void DESTORYALLHUMANS()
    {   
        BoxCollider2D doorCol = daDoor.GetComponent<BoxCollider2D>();
        SpriteRenderer doorSprite = daDoor.GetComponent<SpriteRenderer>();
        doorCol.enabled = false;
        doorSprite.enabled = false;
    }
    private void GotTheSpinnyThang()
    {
        SR.enabled = false;
        Col.enabled = false;
        crystal.enabled = true;
    }

}
