using UnityEngine;

public class SimpleScore : MonoBehaviour
{
    public static int score = 0;

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 30), "Score: " + score);
    }
}