using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerPick : MonoBehaviour {
    public Item item;
    public int amount = 1;
    public Transform playerTransform;
    public float pickDistance = 2.0f;
    public float initialSpeed = 2.0f; // 初始速度
    public float acceleration = 10.0f; // 加速度
    public float maxSpeed = 15.0f; // 最大速度
    public float trackingSharpness = 5.0f; // 追踪锐度，值越大越能紧跟玩家
    [Header("弹出文本")]
    public GameObject popTextPrefab;

    private bool isMoving = false; // 避免重复启动协程
    private Vector3 currentVelocity;

    // 事件
    public delegate void OnItemPicked(Transform instance);
    public event OnItemPicked onItemPicked;

    public void Init(Item item, int amount) {
        this.item = item;
        this.amount = amount;
    }

    private void Update() {
        if (isMoving) return;

        if (playerTransform == null) {
            // 获取玩家Transform
            playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
            if (playerTransform == null) return;
        }

        // 计算物体与玩家的距离
        float distance = Vector3.Distance(playerTransform.position, transform.position);

        if (distance < pickDistance) {
            // 如果在拾取范围内，开始移动
            isMoving = true;
            // 初始化速度
            Vector3 direction = (playerTransform.position - transform.position).normalized;
            currentVelocity = direction * initialSpeed;

            // 启动协程进行加速移动向玩家
            StartCoroutine(AccelerateToPlayer());
            // 将物品添加到背包
            KnapSack.instance.AddItem(item, amount);
        }
    }

    private IEnumerator AccelerateToPlayer() {
        Vector3 startPosition = transform.position;
        float startTime = Time.time;
        float maxDuration = 3.0f; // 最长持续时间，防止无限循环

        while (Time.time - startTime < maxDuration) {
            // 获取玩家当前位置
            if (playerTransform == null) {
                // 获取玩家Transform
                playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
            }
            Vector3 playerPos = playerTransform.position;
            float distanceToPlayer = Vector3.Distance(transform.position, playerPos);

            // 如果非常接近玩家，结束移动
            if (distanceToPlayer < 0.2f) {
                break;
            }

            // 计算朝向玩家的方向
            Vector3 direction = (playerPos - transform.position).normalized;

            // 应用加速度
            currentVelocity += direction * acceleration * Time.deltaTime;

            // 限制最大速度
            if (currentVelocity.magnitude > maxSpeed) {
                currentVelocity = currentVelocity.normalized * maxSpeed;
            }

            // 结合当前速度和目标方向修正移动方向
            Vector3 desiredDirection = (playerPos - transform.position).normalized;
            Vector3 desiredVelocity = desiredDirection * currentVelocity.magnitude;

            // 平滑地转向目标方向
            currentVelocity = Vector3.Lerp(currentVelocity, desiredVelocity, trackingSharpness * Time.deltaTime);

            // 移动物体
            transform.position += currentVelocity * Time.deltaTime;

            yield return null;
        }

        // 显示弹出文本
        if (popTextPrefab != null) {
            var playerPosition = playerTransform.position;
            playerPosition.x += Random.Range(-0.5f, 0.5f); // 避免重叠
            playerPosition.y += Random.Range(-1f, 2.5f); // 避免重叠
            GameObject popText = Instantiate(popTextPrefab, playerPosition, Quaternion.identity);
            var textMesh = popText.GetComponent<TextMeshPro>();
            if (textMesh != null) {
                // 调整格式，区别伤害显示
                textMesh.color = new Color(0.2f, 1f, 0.2f); // 绿色表示拾取
                textMesh.text = "+" + amount.ToString() + " " + item.itemName.ToString();
            }
        }

        isMoving = false;
        onItemPicked?.Invoke(transform);

        //// 销毁物体
        //Destroy(gameObject);
    }
}
