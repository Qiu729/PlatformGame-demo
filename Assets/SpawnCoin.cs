using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SpawnCoin : MonoBehaviour {
    public GameObject coinPrefab;

    // Start is called before the first frame update
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        // 每隔1秒生成一个金币
        if (Time.frameCount % 2 == 0) {
            GameObject coin = Instantiate(coinPrefab, transform);
            coin.transform.position = transform.position;
            coin.SetActive(true);
        }
    }
}
