using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayableDirector))]
public class EndCutscene : MonoBehaviour
{
    private Animator anim;
    private PlayableDirector dir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(End());
    }

    void Update()
    {
        if (dir.state == PlayState.Playing)
        {
            // Timeline is currently playing
        }
        else if (dir.state == PlayState.Paused)
        {
            // Timeline is paused
        } 
    }


    //public IEnumerator End()
    //{
    //    //yield return new WaitForSeconds();
    //    SceneManager.LoadScene("Level 1");
    //    Debug.Log("Loaded scene");
    //}
}
