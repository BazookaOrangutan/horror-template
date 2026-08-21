using TMPro;
using UnityEngine;
using System.Collections;

public class UIMessage : MonoBehaviour
{
    public static UIMessage Instance;

    public TMP_Text messageText;

    Coroutine routine;

    private void Awake()
    {
        Instance = this;
        messageText.text = "";
    }

    public void Show(string message)
    {
        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        messageText.text = message;

        yield return new WaitForSeconds(2f);

        messageText.text = "";
    }
}