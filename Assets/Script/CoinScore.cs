using UnityEngine;

public class CoinScore : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            SimpleScore.score += 1;
        }
    }
}