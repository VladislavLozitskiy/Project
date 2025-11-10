using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public Vector3 startPosition = new Vector3(0, 1, 0);

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameHUD hud = FindObjectOfType<GameHUD>();
            if (hud != null)
            {
                hud.LoseHealth();
            }

            other.transform.position = startPosition;
        }
    }
}