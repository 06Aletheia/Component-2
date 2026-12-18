using UnityEngine;
using Unity.VisualScripting;

public class DummyScript : MonoBehaviour
{
    private ScoreManager scoremanager;
    private int score = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoremanager = Object.FindFirstObjectByType<ScoreManager>();
    }

    // Update is called once per frame
    void Update()
    {
         if(Input.GetButtonDown("Jump"))
        {
            scoremanager.AddScore(score);
        }
        // Adds a point to the score whenever the Jump key is pressed down. (Calls the AddScore function in the manager)
        // The function can be given a value to assign the score of the action / event.
    }
}
// Basic Script used for testing Score Functionality. It can be replaced.