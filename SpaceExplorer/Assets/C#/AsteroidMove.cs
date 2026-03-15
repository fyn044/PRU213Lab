using UnityEngine;

public class AsteroidMove : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotateSpeed = 100f;

    void Update()
    {
        // bay từ phải sang trái
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

       

        // nếu ra khỏi màn hình thì xóa
        if (transform.position.x < -10)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // nếu thiên thạch đụng tàu
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("GAME OVER");

            // dừng game
            Time.timeScale = 0f;
        }
    }
}