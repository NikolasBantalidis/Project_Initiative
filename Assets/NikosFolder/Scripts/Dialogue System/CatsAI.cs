using TMPro;
using UnityEngine;

public class CatsAI : MonoBehaviour
{
    [SerializeField] private GameObject cat;
    [SerializeField] private TMP_Text catsName;
    [SerializeField] private TMP_Text catDialogue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            catsName.gameObject.SetActive(true);
            catDialogue.gameObject.SetActive(true);
            catsName.text = "Deceitful Cat";
            catDialogue.text = "\nThe correct portal is to the left";
            Debug.Log($" The cat is called : {catsName}");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Destroy(cat);
    }
}
