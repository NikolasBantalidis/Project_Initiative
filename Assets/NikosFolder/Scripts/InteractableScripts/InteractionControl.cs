using TMPro;
using UnityEngine;

public class InteractionControl : MonoBehaviour
{
    // [SerializeField] private GameObject playerPanel;
    [SerializeField] Transform panel;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panel.gameObject.SetActive(true);
            Debug.Log("Interaction Started");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panel.gameObject.SetActive(false);
            Destroy(panel);
            Debug.Log("Interaction Ended");
        }
    }
}
