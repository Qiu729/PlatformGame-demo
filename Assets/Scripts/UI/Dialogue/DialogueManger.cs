using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using UnityEngine.Experimental.AI;

public class DialogueManger : MonoBehaviour {

    [SerializeField] private GameObject dialogueParent;
    [SerializeField] private DialogueTrigger dialogueTrigger;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject buttonsHolder;
    [SerializeField] private Button option1Button;
    [SerializeField] private Button option2Button;

    [SerializeField] private float typingSpeed = 0.05f;

    private List<DialogueString> dialogueList;

    [Header("Player")]
    private GameObject player;
    private PlayerControler playerControler;
    // playerCamera

    private int currentDialogueIndex = 0;

    private void Start() {

        dialogueParent.SetActive(false);

        ReGetPlayerControler();

    }

    private void Update() {
        ReGetPlayerControler();
    }

    void ReGetPlayerControler() {
        //在玩家切换形态后重新得到玩家脚本

        player = GameObject.FindGameObjectWithTag("Player");
        playerControler = PlayerFunction.GetPlayerControler(player);
    }

    public void DialogueStart(List<DialogueString> textToPrint, Transform NPC, DialogueTrigger dialogueTrigger) {
        //由外部对话触发器调用，开启对话

        dialogueParent.SetActive(true);
        playerControler.enabled = false;

        this.dialogueTrigger = dialogueTrigger;

        //StartCoroutine(TurnCameraToNPC);

        dialogueList = textToPrint;
        currentDialogueIndex = 0;

        DisableButtons();

        //打印对话
        StartCoroutine(PrintDialogue());

    }

    private void DisableButtons() {
        //隐藏对话选择按钮

        option1Button.interactable = false;
        option2Button.interactable = false;

        option1Button.GetComponentInChildren<TMP_Text>().text = "No Option";
        option2Button.GetComponentInChildren<TMP_Text>().text = "No Option";

        buttonsHolder.SetActive(false);

    }

    private bool optionSelcted = false;

    private IEnumerator PrintDialogue() {

        while (currentDialogueIndex < dialogueList.Count) {

            DialogueString line = dialogueList[currentDialogueIndex];

            line.startDialogueEvent?.Invoke();

            if (line.isQuestion) {

                yield return StartCoroutine(TypeText(line.text));

                //显示对话选择按钮
                buttonsHolder.SetActive(true);

                option1Button.interactable = true;
                option2Button.interactable = true;

                option1Button.GetComponentInChildren<TMP_Text>().text = line.answerOption1;
                option2Button.GetComponentInChildren<TMP_Text>().text = line.answerOption2;

                option1Button.onClick.AddListener(() => HandleOptionSelected(line.option1IndexJump));
                option2Button.onClick.AddListener(() => HandleOptionSelected(line.option2IndexJump));

                yield return new WaitUntil(() => optionSelcted);

            } else {

                yield return StartCoroutine(TypeText(line.text));

            }

            line.endDialogueEvent?.Invoke();

            optionSelcted = false;

        }

        DialogueStop();

    }

    private void HandleOptionSelected(int indexJump) {
        //处理按钮互动

        optionSelcted = true;
        DisableButtons();

        currentDialogueIndex = indexJump;

    }

    private IEnumerator TypeText(string text) {
        //逐字打印对话框内容

        dialogueText.text = "";
        foreach (char letter in text.ToCharArray()) {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        if (!dialogueList[currentDialogueIndex].isQuestion) {
            yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
        }

        if (dialogueList[currentDialogueIndex].isEnd) {
            DialogueStop();
        }

        currentDialogueIndex++;

    }

    private void DialogueStop() {

        StopAllCoroutines();
        dialogueText.text = "";
        dialogueParent.SetActive(false);

        dialogueTrigger.OnDialogueStop();

        playerControler.enabled = true;

        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = true;

    }

}


