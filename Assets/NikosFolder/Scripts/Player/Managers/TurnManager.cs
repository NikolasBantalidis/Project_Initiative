using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TurnManager : MonoBehaviour
{

    private void Start()
    {
        TurnOrderIndicator.Instance.StartBattleLoop();
    }
}
