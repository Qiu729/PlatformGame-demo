using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour {

    [SerializeField] private List<DialogueString> dialogueStrings = new List<DialogueString>();
    [SerializeField] private Transform NPCTransform;

    private bool isSpoken = false;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
        }
    }

    private void OnTriggerStay2D(Collider2D collision) {
        if (isSpoken) {
            return;
        }
        if (collision.CompareTag("Player") && Input.GetKeyDown(KeyCode.E)) {
            //Debug.Log("进入对话");
            GameObject.FindGameObjectWithTag("DialogueManger").GetComponent<DialogueManger>().DialogueStart(dialogueStrings, NPCTransform, this);
            //collision.GetComponent<DialogueManger>().DialogueStart(dialogueStrings, NPCTransform, this);
            isSpoken = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
        }
    }

    public void OnDialogueStop() {
        //Debug.Log("NPC得知对话停止");
        isSpoken = false;
    }

}

[System.Serializable]
public class DialogueString {

    [Multiline]
    public string text; // 对话内容
    public bool isEnd; //是否对话结束

    [Header("Branch")]
    public bool isQuestion;
    public string answerOption1;
    public string answerOption2;
    public int option1IndexJump;
    public int option2IndexJump;

    [Header("Triggered Events")]
    public UnityEvent startDialogueEvent;
    public UnityEvent endDialogueEvent;
}
