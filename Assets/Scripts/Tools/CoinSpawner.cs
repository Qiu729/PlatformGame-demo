using System.Collections;
using UnityEngine;

public class CoinSpawner : MonoBehaviour {
    public GameObject coinPrefab;
    public int maxCoins = 10;
    public float spawnInterval = 0.5f;

    private ObjectPool<Transform> coinPool;
    private int currCoinAmount = 0;

    private void Start() {
        // 初始化对象池
        coinPool = new ObjectPool<Transform>(coinPrefab.transform, maxCoins, transform);
        // 启动生成金币的协程
        StartCoroutine(coinSpawner());
    }

    // 协程负责生成金币
    IEnumerator coinSpawner() {
        while (true) {
            if (currCoinAmount >= maxCoins) {
                yield return new WaitForSeconds(1f);
                continue;
            }
            Transform coin = coinPool.Get();
            currCoinAmount++;
            coin.GetComponent<PlayerPick>().onItemPicked += OnCoinPicked;
            coin.position = transform.position + new Vector3(Random.Range(-5f, 5f), 0, 0);
            coin.gameObject.SetActive(true);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // 订阅金币拾取事件
    void OnCoinPicked(Transform i) {
        coinPool.Return(i);
        currCoinAmount--;
    }
}
