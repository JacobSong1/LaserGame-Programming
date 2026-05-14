using UnityEngine;
using TMPro;

public class SimpleDialogueTrigger : MonoBehaviour
{
    public Canvas dialogueCanvas;
    public TextMeshProUGUI dialogueText;
    public string textToShow = "The coin is near the exit. I'll be waiting.";

    private bool triggered = false;

    private void OnTriggerStay(Collider other)
    {
        if(!triggered && other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            triggered = true;

            dialogueCanvas.gameObject.SetActive(true);
            dialogueText.text = textToShow;

            Invoke("HideDialogue", 3f);
        }
    }

    void HideDialogue()
    {
        dialogueCanvas.gameObject.SetActive(false);
    }
}
