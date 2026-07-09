using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class DialogueController : MonoBehaviour
{
    public GameObject dialoguePanel; 

    public TextMeshProUGUI dialogueText; 

    [TextArea(2, 5)] public string[] messages; 

    public float typingSpeed = 0.03f; 

    private int currentMessageIndex = 0; 

    private bool isTyping = false; 

    private Action onDialogueFinished;

    public static DialogueController Instance { get; private set; }
    void Awake()
    {
        Instance = this;
    }
    public bool IsDialogueOpen
    {
        get
        {
            return dialoguePanel != null && dialoguePanel.activeSelf;
        }
    }

    void Start()
    {


        dialoguePanel.SetActive(true); 

        if (messages.Length > 0) 
        { StartCoroutine(TypeText(messages[0])); }
        else { dialoguePanel.SetActive(false); }
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                StopAllCoroutines();
                dialogueText.text = messages[currentMessageIndex];
                isTyping = false;
            }
            else
            {
                ShowNextMessage();
            }
        }
    }

    public void ShowSingleMessage(string message, Action finishedAction)
    {
        Time.timeScale = 0f; 

        dialoguePanel.SetActive(true); 

        messages = new string[] { message }; 

        currentMessageIndex = 0; 

        onDialogueFinished = finishedAction; 

        StopAllCoroutines(); 

        StartCoroutine(TypeText(messages[0]));
    }

    IEnumerator TypeText(string message)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in message)
        {
            dialogueText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
    }

    void ShowNextMessage()
    {
        currentMessageIndex++;

        if (currentMessageIndex < messages.Length)
        {
            StartCoroutine(TypeText(messages[currentMessageIndex]));
        }
        else
        {
            dialoguePanel.SetActive(false);
            

            if (onDialogueFinished != null)
            {
                onDialogueFinished.Invoke();
                onDialogueFinished = null;
            }
        }
    }

   
}