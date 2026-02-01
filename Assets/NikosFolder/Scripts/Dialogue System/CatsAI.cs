using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CatsAI : MonoBehaviour
{
    [SerializeField] private GameObject cat;
    [SerializeField] private TMP_Text catsName;
    [SerializeField] private TMP_Text catDialogue;
    [SerializeField] private Transform catTextGeneral;
    private float speed =15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //catTextGeneral.transform.rotation = Quaternion.RotateTowards();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            catTextGeneral.gameObject.SetActive(true);
            catsName.gameObject.SetActive(true);
            catDialogue.gameObject.SetActive(true);
            catsName.text = "Deceitful Cat";
            catDialogue.text = "\nThe correct portal is to the left";
            Debug.Log($" The cat is called : {catsName}");
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            catTextGeneral.transform.rotation = Quaternion.RotateTowards(catTextGeneral.rotation,other.gameObject.transform.rotation,speed*Time.deltaTime);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        catTextGeneral.gameObject.SetActive(false);
    }
}
