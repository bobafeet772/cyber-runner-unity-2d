using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int scoreValue = 100;
    public AudioClip collectSFX;
    public GameObject collectEffectPrefab;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddEnergyCell(scoreValue);
            if (collectSFX) AudioSource.PlayClipAtPoint(collectSFX, transform.position);
            if (collectEffectPrefab) Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
