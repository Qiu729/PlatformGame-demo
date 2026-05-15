using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HelthBarControler : MonoBehaviour {

    public float maxHp;
    public float currHP;
    public float buffTime; //缓降效果持续时间
    public Image hpImg;
    public Image effectImg;
    private Coroutine updateCoroutine; //扣血缓降效果协程

    private bool isInitalByFunction = false;

    // Start is called before the first frame update
    void Start() {
        if (!isInitalByFunction) {
            currHP = maxHp;
        }

        StartCoroutine(Update_HpEffect());
        Update_HealthBar();
    }

    // Update is called once per frame
    void Update() {

    }

    public float GetMaxHp() {
        return maxHp;
    }

    public void SetMaxHp(float maxHp) {
        // 增加多少血量，当前血量也增加多少
        Increase_Hp(maxHp - this.maxHp);
        // 设置新的最大血量
        this.maxHp = maxHp;
    }

    public void InitialHealthBar(float currHp) {
        isInitalByFunction = true;
        this.currHP = currHp;
        hpImg.fillAmount = currHp / maxHp;
        effectImg.fillAmount = hpImg.fillAmount;
    }

    public void Set_Hp(float hp) {
        currHP = Mathf.Clamp(hp, 0f, maxHp);
        Update_HealthBar();
        if (currHP <= 0f) {
            //Die();
        }
    }
    public void Increase_Hp(float amount) {
        Set_Hp(currHP + amount);
    }

    public void Decrease_Hp(float amount) {
        Set_Hp(currHP - amount);
    }

    void Update_HealthBar() {
        hpImg.fillAmount = currHP / maxHp;
        if (updateCoroutine != null) {
            StopCoroutine(updateCoroutine);
        }
        updateCoroutine = StartCoroutine(Update_HpEffect());
    }

    IEnumerator Update_HpEffect() {
        float effectLenth = effectImg.fillAmount - hpImg.fillAmount;
        float elapsedTime = 0f;
        while (elapsedTime < buffTime && effectLenth >= 0) {
            effectImg.fillAmount = Mathf.Lerp(hpImg.fillAmount + effectLenth, hpImg.fillAmount, elapsedTime / buffTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        //避免减多了
        effectImg.fillAmount = hpImg.fillAmount;
    }
}
