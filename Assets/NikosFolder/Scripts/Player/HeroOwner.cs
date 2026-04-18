using UnityEngine;

public class HeroOwner
{
     private PlayerIDs ownerId;

    public PlayerIDs GetOwnerdId() => ownerId;

    public void SetOwnerId(PlayerIDs myNewOwnerId)
    {
        ownerId = myNewOwnerId;
    }
}
