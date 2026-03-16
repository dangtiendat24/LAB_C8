using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Biến này tạo ra một cái ô trống trong Inspector để bạn nhét Prefab quái vật vào
    public GameObject enemyPrefab;

    void Update()
    {
        // Kiểm tra xem người chơi có bấm phím Space không
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Nếu có, copy con quái vật ra tại đúng vị trí của cái máy đẻ (transform.position)
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        }
    }
}