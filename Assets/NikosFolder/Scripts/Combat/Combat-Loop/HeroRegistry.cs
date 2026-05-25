using System.Collections.Generic;
using UnityEngine;

public class HeroRegistry : MonoBehaviour
{
    private static Dictionary<Collider, HeroActor> activeHeroes = new Dictionary<Collider, HeroActor>();

    public static void Register(Collider col, HeroActor actor)
    {
        if (col != null && !activeHeroes.ContainsKey(col))
        {
            activeHeroes.Add(col, actor);
        }
    }

    public static void Unregister(Collider col)
    {
        if (col != null)
        {
            activeHeroes.Remove(col);
        }
    }

    public static HeroActor GetHeroFromCollider(Collider col)
    {
        activeHeroes.TryGetValue(col, out HeroActor actor);
        return actor;
    }
}
