using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControler : MonoBehaviour {
    //PlayerControler基类，这里写提供外部访问的函数和虚函数
    public static bool isFirstLoad = true;  // 添加静态标志

    public GameObject healthBar;
    public virtual void Hurt(float amount) {
        Debug.Log($"{name}在更新中");
    }
    //public virtual Transform GetPlayerTransform() {
    //    return transform;
    //}

    public virtual float GetCurrHp() {
        return healthBar.GetComponent<HelthBarControler>().currHP;
    }
    public void SetCurrHp(float amount) {
        healthBar.GetComponent<HelthBarControler>().InitialHealthBar(amount);
    }
    public float GetMaxHP() {
        return healthBar.GetComponent<HelthBarControler>().GetMaxHp();
    }
    public void SetMaxHP(float amount) {
        healthBar.GetComponent<HelthBarControler>().SetMaxHp(amount);
    }
    public virtual float GetBaseAttack() {
        return 0f;
    }
    public virtual void SetBaseAttack(float amount) {
        //留空
    }
}
