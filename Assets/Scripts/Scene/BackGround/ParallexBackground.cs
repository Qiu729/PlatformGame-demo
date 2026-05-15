using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour {

    [SerializeField] private Vector2 parallaxEffectMultiplier; //设置不同图层的跟随移动倍率

    private Transform cameraPosition;
    private Vector3 lastcameraPosition;
    private float textureUnitSizeX; //纹理单元尺寸
    private float textureUnitSizeY;


    // Start is called before the first frame update
    void Start() {
        //获取相机位置
        cameraPosition = Camera.main.transform;
        lastcameraPosition = cameraPosition.position;
        //获取背景信息
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D texture = sprite.texture;
        textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
        textureUnitSizeY = texture.height / sprite.pixelsPerUnit;
    }

    // Update is called once per frame
    void LateUpdate() { //LateUpdate相比于Update常用于相机更新

        // 背景跟随相机
        Vector3 deltaMovement = cameraPosition.position - lastcameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxEffectMultiplier.x, deltaMovement.y * parallaxEffectMultiplier.y);
        lastcameraPosition = cameraPosition.position;

        // 相差距离达到一定值时，通过移动背景实现背景无限滚动的效果
        if (Mathf.Abs(cameraPosition.position.x - transform.position.x) >= textureUnitSizeX) {
            float offsetPositionX = (cameraPosition.position.x - transform.position.x) % textureUnitSizeX;
            transform.position = new Vector3(cameraPosition.position.x + offsetPositionX, transform.position.y);
        }
        if (Mathf.Abs(cameraPosition.position.y - transform.position.y) >= textureUnitSizeY) {
            float offsetPositionY = (cameraPosition.position.y - transform.position.y) % textureUnitSizeY;
            transform.position = new Vector3(transform.position.x, cameraPosition.position.y + offsetPositionY);
        }
    }
}
