using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Rocketship rocketRM = other.GetComponent<Rocketship>();
        if (rocketRM != null)
        {
            rocketRM.coins++;
            Debug.Log("Coins collected: " + rocketRM.coins);
            Destroy(gameObject);
        }
    }
}
