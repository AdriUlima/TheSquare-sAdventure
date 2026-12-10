using Newtonsoft.Json.Linq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;
using static Adri888.Adri888Core;

public class LevelController : LevelController8<WorldSO>
{
    private int currentWorld = 0;
    private int currentLevel = -1;

    public override void StartLevel(int n)
    {
        if (n >= levels[currentWorld].levels.Length)
        {
            ((Core)core).LoadScene(ScenesEnum.PXI);
            return;
        }
        //core.LoadSceneAsync(n);
        TextAsset json = levels[currentWorld].levels[n].Json;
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
        currentLevel++;
        ExperimentManager.Instance.TakeScreenshot();
    }

    public void StartNextLevel() => StartLevel(currentLevel+1);

    public void SetSequence(int n)
    {
        currentWorld = n+1;
        currentLevel = -1;
    }
    public int GetCurrentIndex() => currentLevel;
}