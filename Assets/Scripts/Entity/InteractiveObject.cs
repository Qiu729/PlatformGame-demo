using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveObject : MonoBehaviour {
    // 这个脚本绑定在可交互物体上，用来处理精灵贴图的切换，必须有collider2D组件
    public Sprite normalSprite;
    public Sprite activeSprite;
    private SpriteRenderer spriteRenderer;
    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            spriteRenderer.sprite = activeSprite;
        }
    }
    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            spriteRenderer.sprite = normalSprite;
        }
    }
}
