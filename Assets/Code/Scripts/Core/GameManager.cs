using Adri888.Gameplay;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static Adri888.Adri888Core;

public class GameManager : GameManager8, IUpdatable
{
    private int rojosN, rojosRem;
    public event Action<Vector2Int> MoveRojo;
    public event Action UndoRojo;
    public Cuadrado[] cuadrados;
    public Tilemap tilemap;

    #region OLD
    private int cFalsoFaltantes;
    private Dictionary<Vector2Int, Vector2> Teleports = new();
    public GameObject prefabNegro;
    public event Action UpdateVerde;
    public bool invertVerde { get; private set; }
    #endregion

    /*void Awake()
    {
        #region OLD
        //cFalsoFaltantes = GameObject.FindGameObjectsWithTag("CelesteFalso").Length;
        //if (cFalsoFaltantes > 0) GameObject.FindGameObjectWithTag("Celeste").SetActive(false);
        #endregion
    }*/

    protected override void GameplayLoaded()
    {
        rojosN = rojosRem = 0;
        tilemap.ClearAllTiles();

        ((LevelController)levelController).StartNextLevel();
        UpdateManager.RegisterUpdate(this);
    }
    public void RegisterRojo() => rojosN++;

    public void OnUpdate()
    {
        if (inputManager.GetButtonFrame(0)) //Skip
        {
            ((Core)core).Win();
        }
        else if (rojosRem == 0 && inputManager.GetButtonFrame(1)) //Undo
        {
            UndoRojo();
        }
        else if (rojosRem == 0 && inputManager.GetVector2(0) != Vector2.zero) //MoveDir
        {
            rojosRem = rojosN;
            MoveRojo(Vector2Int.RoundToInt(inputManager.GetVector2(0))); //MoveDir
        }
    }
    public void RojoQuieto() => rojosRem--;

    #region OLD
    public int AddTeleport(Vector2 m1, Vector2 m2)
    {
        int aux = Teleports.Count / 2;
        Teleports.Add(new Vector2Int(aux, 1), m1);
        Teleports.Add(new Vector2Int(aux, 2), m2);
        return aux;
    }

    public Vector2 GetTeleportNewPos(string name)
    {
        return Teleports[new Vector2Int(int.Parse(name[0].ToString()), name[1] == '1' ? 2 : 1)];
    }

    public void CelesteFalsoCollected()
    {
        cFalsoFaltantes--;
        if (cFalsoFaltantes == 0) GameObject.FindGameObjectWithTag("Celeste").SetActive(true);
    }

    public void InvertVerde()
    {
        invertVerde = !invertVerde;
        UpdateVerde();
    }
    #endregion

    public override bool IsGameplay() => core.CurrentSceneIndex is 4 or 5 or 6 or (int)ScenesEnum.Gameplay;
}