using UnityEngine;

public class PlayTracker : MonoBehaviour
{
    public float lastPlayedTime = -Mathf.Infinity;
    
    public bool playedWithin(float seconds)
    {
        return (Time.time - lastPlayedTime) < -seconds;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
