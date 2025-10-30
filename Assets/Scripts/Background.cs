using UnityEngine;

public class Background : MonoBehaviour
{
    public GameObject backgroundPrefab;
    public int boardSize = 5;
    public Vector2 startPos = Vector2.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Color32 customPurple = new Color32(227, 180, 255, 255);
        for (int i = 0; i < boardSize; i++)
        {
            for (int j = 0; j < boardSize; j++)
            {
                Vector2 spawnPos = new Vector2(5 * i, 5 * j);
                GameObject tile = Instantiate(backgroundPrefab, startPos + spawnPos, Quaternion.identity);
                tile.transform.parent = this.transform;
                if ((i + j) % 2 == 0)
                {
                    tile.GetComponent<SpriteRenderer>().color = customPurple;
                }
            }
        }
    }
}
