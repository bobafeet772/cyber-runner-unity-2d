using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 3f;
    public Transform leftLimit;
    public Transform rightLimit;
    private int direction = 1;

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        if (transform.position.x >= rightLimit.position.x)
        {
            direction = -1;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (transform.position.x <= leftLimit.position.x)
        {
            direction = 1;
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.TakeDamage(1);
        }
    }
}
