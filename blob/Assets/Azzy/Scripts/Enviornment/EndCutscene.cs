using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayableDirector))]
public class EndCutscene : MonoBehaviour
{
    
    private PlayableDirector dir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dir = GetComponent<PlayableDirector>();
       
    }

    void Update()
    {
        if (dir.state == PlayState.Playing)
        {
            return;
        }
        else if (dir.state == PlayState.Paused)
        {
            SceneManager.LoadScene("Level 1");
            Debug.Log("Loaded scene");
        } 
    }


    //public IEnumerator End()
    //{
    //    yield return new WaitForSeconds();
    //    SceneManager.LoadScene("Level 1");
    //    Debug.Log("Loaded scene");
    //}
}
