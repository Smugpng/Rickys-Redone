using Mono.Cecil;
using UnityEngine;

public class PathGenarator : MonoBehaviour
{
    [Header("Map Size")]
    [SerializeField] private int mapWidth,mapHeight;

    [SerializeField] private GameObject tempPath;

    private int curX, curY;
    private bool forceTurn = false;
    private bool continueLeft = false;
    private bool continueRight = false;
    private int currentCount = 0;

    private enum CurrDirection
    {
        Left,
        Right,
        Up,
        Down
    };
    private CurrDirection currentDir = CurrDirection.Up;

    public struct TileData
    {
        public Transform transform;
        public int tileID;
    }

    TileData[,] tileData;

    void Awake()
    {
        tileData = new TileData[mapWidth, mapHeight];
        GeneratePath();
    }

    void GeneratePath()
    {
        for (int x = mapWidth - 1; x >= 0; x--)
        {
            for(int y = mapHeight - 1; y < mapHeight; y--)
            {
                float xOffset = (x + y) / 2f;
                float yOffset = (x - y) / 4f;
                GameObject newTile = Instantiate(tempPath, new Vector2(xOffset, yOffset), Quaternion.identity);
                tileData[x, y].tileID = 0;
                tileData[x, y].transform = newTile.transform;
            }
        }
        //StartCoroutine(GenerateStage());
    }
}
