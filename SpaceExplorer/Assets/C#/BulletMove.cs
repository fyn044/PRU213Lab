using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public float speed = 10f;

    public GameObject explosionPrefab;   // thêm dòng này

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        if (transform.position.x > 10)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid"))
        {
            // tạo hiệu ứng nổ
            Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);

            GameManager.instance.AddScore();

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}