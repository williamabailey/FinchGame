using UnityEngine;

public class Feather : MonoBehaviour
{
    [SerializeField]
    [Tooltip("How many flightpoints is the feather worth?")]
    private int FPAmount = 1;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("got point!");
            // add to score
            GameManager.Instance.AddFP(FPAmount);
            Destroy(gameObject);    // this destroys the game object the PICKUP script is on.
            Destroy(this);  //this destroys the current COMPONENT NOT GAMEOBJECT.
        }
    }
}
