using UnityEngine;

public class AutoSpawner : MonoBehaviour
{
    // Tạo một danh sách (mảng) để chứa nhiều loại quái vật khác nhau
    public GameObject[] enemyPrefabs;

    // Thời gian đẻ quái (ví dụ: cứ 2 giây đẻ 1 con)
    public float spawnInterval = 2f;

    void Start()
    {
        // Câu lệnh này gọi hàm đẻ quái lặp đi lặp lại.
        // Bắt đầu đẻ sau 1 giây, và cứ mỗi 'spawnInterval' giây đẻ 1 lần.
        InvokeRepeating("SpawnRandomEnemy", 1f, spawnInterval);
    }

    void SpawnRandomEnemy()
    {
        // 1. Máy tính tự động chọn bốc thăm ngẫu nhiên 1 con trong danh sách
        int randomIndex = Random.Range(0, enemyPrefabs.Length);

        // 2. Lấy con trúng thưởng đẻ ra tại đúng vị trí của cái máy đẻ
        Instantiate(enemyPrefabs[randomIndex], transform.position, Quaternion.identity);
    }
}