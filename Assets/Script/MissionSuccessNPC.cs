using TMPro;
using UnityEngine;

public class MissionSuccessNPC : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text text;
    [SerializeField] private GameObject gameOverUI;

    private void OnTriggerEnter(Collider other)
    {
        PlayerPickup pickup = other.GetComponentInParent<PlayerPickup>();
        if (pickup == null || !pickup.hasRelic) return;

        if (panel == null || text == null)
        {
            Debug.LogError("MissionSuccessNPC: Panel/Text not assigned in Inspector.");
            return;
        }

        if (gameOverUI != null) gameOverUI.SetActive(false);

        text.text = "Mission Success! You have successfully stolen the last relic.";
        panel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }
}
