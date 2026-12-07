using Newtonsoft.Json.Linq;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using static Adri888.Adri888Core;

public class LevelController : LevelController8<LevelSO>
{
    public override void StartLevel(int n)
    {
        core.LoadSceneAsync(n);
        TextAsset json = levels[n].Json;
        JObject level = JObject.Parse(json.text);
        Vector2Int size = new((int)level["size"][0], (int)level["size"][1]);
        Vector2Int offset = size / -2;
        foreach (JArray cell in level["tiles"].Cast<JArray>())
        {
            int x = (int)cell[0], y = (int)cell[1];
            string tileName = (string)cell[2];
            TileBase tile = Resources.Load<TileBase>($"Tiles/{tileName}");
            if (tile != null) ((GameManager)gameManager).tilemap.SetTile(new Vector3Int(x + offset.x, y + offset.y), tile);
            else Debug.LogWarning($"Tile no encontrado en Resources: {tileName}");
        }
        Debug.Log($"Nivel cargado y centrado ({size.x}x{size.y}).");
    }
}