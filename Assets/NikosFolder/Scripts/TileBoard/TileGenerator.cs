using System;
using UnityEngine;

public class TileGenerator : MonoBehaviour
{
    [SerializeField] private int tileBoardX;
    [SerializeField] private int tileBoardY;
    [SerializeField] private GameObject tileObject;
    [SerializeField] private Transform tileParent;

    private Vector3Int tilePosition;

   

    public GameObject[,] GenerateTileGrid()
    {
        GameObject[,] tiles = new GameObject[tileBoardX, tileBoardY];
        for (int x =0; x < tileBoardX; x++)
        {
            for (int y =0; y < tileBoardY; y++)
            {
                tilePosition = new Vector3Int(x,0,y);
                GameObject newTileObject = Instantiate(tileObject,tilePosition,Quaternion.identity,tileParent);
                tiles[x,y] = newTileObject;
            }
        }
        return tiles;
    }

  
}
