using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    public GameObject treePrefab;
    public int treeCount = 200; // 树木数量
    public float mapWidth = 1000f; // 地图宽度 (10km)
    public float mapHeight = 500f; // 地图高度 (5km)
    public float padding = 50f; // 边界内边距，树木不生成在边缘

    void Start()
    {
        SpawnTrees();
    }

    void SpawnTrees()
    {
        for (int i = 0; i < treeCount; i++)
        {
            // 在地面范围内生成，留出边界
            float x = Random.Range(-mapWidth / 2 + padding, mapWidth / 2 - padding);
            float z = Random.Range(-mapHeight / 2 + padding, mapHeight / 2 - padding);

            Vector3 position = new Vector3(x, 0, z);

            GameObject tree = Instantiate(treePrefab, position, Quaternion.identity);

            // 随机缩放树木大小
            float scale = Random.Range(0.8f, 1.2f);
            tree.transform.localScale = new Vector3(scale, scale, scale);

            // 随机旋转
            tree.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        }
    }
}