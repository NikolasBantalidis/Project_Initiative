using TMPro;
using UnityEngine;

public class InteractionControl : MonoBehaviour
{
    // [SerializeField] private GameObject playerPanel;
    [SerializeField] Transform panel;
    [SerializeField] TMP_Text catText;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panel.gameObject.SetActive(false);
            catText.text = "A Mischevious named cat";
            Debug.Log("Interaction Started");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panel.gameObject.SetActive(false);
            Debug.Log("Interaction Ended");
        }
    }
}
