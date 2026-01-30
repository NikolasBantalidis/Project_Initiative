using TMPro;
using UnityEngine;

public class CatsAI : MonoBehaviour
{
    [SerializeField] private GameObject cat;
    [SerializeField] private TMP_Text catsName;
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
            catsName.text = "Mischevious Named Cat";
            Debug.Log($" The cat is called : {catsName}");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Destroy(cat);
    }
}
