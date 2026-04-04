using System;
using UnityEngine;
using Random = System.Random;
using System.Collections;

public enum TileType
{
    SpawnZone,
    WalkableTile,
    ConnectingTile,
    EmptyVoid
}
public class TileGenerator : MonoBehaviour
{
    [Header("Grid Canvas Size")]
    [SerializeField] private int tileBoardX;
    [SerializeField] private int tileBoardY;
    
    [Header("Prefabs")]
    [SerializeField] private GameObject tileObject;
    [SerializeField] private Transform tileParent;

    [Header("Generation Settings")]
    [SerializeField] private int minZoneSize = 10; 
    [SerializeField] private int maxZoneSize = 18;
    
    
    private Vector3Int tilePosition;

    //Tile Regions/Zones 
    private RectInt middleZone;
    private RectInt leftZone;
    private RectInt rightZone;
    
    public GameObject[,] GenerateTileGrid()
    {
        //TileType[,] randomBlueprint =  new TileType[tileBoardX,tileBoardY];

        ////An attempt to fill out the whole blueprint with empty spaces (TileType.EmptyVoid) i dont know if it will work
        //for (int x = 0; x < tileBoardX; x++)
        //{
        //    for (int y = 0; y < tileBoardY; y++)
        //    {
        //        randomBlueprint[x,y] = TileType.EmptyVoid;
        //    }
        //}

        
        //Grid Space Multiplation
        
        //Normal Map Generation Attempt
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

    //Here each region will be split among three / five regions left middle right top and bottom (top and bottom may not will see)
    //private void DefineRegion()
    //{
    //    //Middle Region (Center of it all)
    //    int middleWidth = UnityEngine.Random.Range(minZoneSize, maxZoneSize);
    //    int middleHeight =  UnityEngine.Random.Range(minZoneSize, maxZoneSize);
    //    middleZone = new RectInt((tileBoardX/2)-(middleWidth/2),(tileBoardY/2) - (middleHeight/2),middleWidth,middleHeight);
        
        
    //    //Left Expanding Region
    //    int leftWidth = UnityEngine.Random.Range(minZoneSize, maxZoneSize);
    //    int leftHeight = UnityEngine.Random.Range(minZoneSize, maxZoneSize);
    //    //leftZone = new RectInt(middleZone.xMin-leftWidth,);//

    //    //Right Expanding Region
    //    int rightWidth = UnityEngine.Random.Range(minZoneSize, maxZoneSize);
    //    int rightHeight = UnityEngine.Random.Range(minZoneSize, maxZoneSize);
    //   //rightZone = new RectInt(middleZone.xMax,);//
    //}
}
