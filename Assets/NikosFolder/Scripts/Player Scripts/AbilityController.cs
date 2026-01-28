using UnityEngine;

public class AbilityController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private AbilitiesState currentAbility = AbilitiesState.HumanTransformation;
    [SerializeField] private GameObject player;
    private void Awake()
    {

    }
    void Start()
    {
        Debug.Log($"Current State {currentAbility}");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            currentAbility = AbilitiesState.CatTransformation;
        }
        else if (Input.GetKeyDown(KeyCode.J))
        {
            currentAbility = AbilitiesState.BearTrasformation;
        }

        switch(currentAbility) 
        {
            case AbilitiesState.CatTransformation:
                player.gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
                    
                     break;
        }
    }
}

enum AbilitiesState
{
    HumanTransformation,
    BearTrasformation,
    CatTransformation
}
