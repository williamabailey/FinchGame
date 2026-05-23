using UnityEngine;

public class VictoryTrigger : MonoBehaviour
{
    //When player is on the trigger, the Victory(); function would be launched, which would open the victory screen.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
        GameManager.Instance.Victory();
        }
    }
}
