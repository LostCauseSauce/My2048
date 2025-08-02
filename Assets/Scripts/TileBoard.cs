using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;
using UnityEditor.Tilemaps;
using System;

public partial class TileBoard : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private Tile tilePrefab;
    [SerializeField] private TileState[] tileStates;

    public TileGrid grid { get; set; }
    public List<Tile> tiles { get; set; }

    [SerializeField] int defaultCellCount = 16;

    private bool waiting = false;
    private float waitDuration = 0.2f;

    private void Awake()
    {
        AwakeInput();

        grid = GetComponentInChildren<TileGrid>();

        tiles = new List<Tile>(defaultCellCount);
    }

    private void Update()
    {
    }

    public void SetUpDefaultBoard()
    {
        CreateDefaultTile();
        CreateDefaultTile();
    }

    public void CreateTile(TileState tileState, int number)
    {
        Tile tile = Instantiate(tilePrefab, grid.transform);
        tile.SetState(tileState, number);
        tile.Spawn(grid.GetRandomEmptyCell());
        tiles.Add(tile);
    }

    public void CreateDefaultTile()
    {
        CreateTile(tileStates[0], 2);
    }

    public void ClearBoard()
    {
        foreach(var cell in grid.cells)
        {
            cell.tile = null;
        }

        foreach (var tile in tiles)
        {
            Destroy(tile.gameObject);
        }

        tiles.Clear();
    }

    private void MoveTiles(Vector2Int direction, int startX, int incrementX, int startY, int incrementY)
    {
        bool changed = false;
        for (int x = startX; x >= 0 && x < grid.GetWidth(); x += incrementX)
        {
            for (int y = startY; y >= 0 && y < grid.GetHeight(); y += incrementY)
            {
                TileCell cell = grid.GetCell(x, y);

                if (cell.occupied)
                    changed |= MoveTile(cell.tile, direction);
            }
        }

        if (changed)
        {
            StartCoroutine(WaitForChanges());
        }
    }

    private bool MoveTile(Tile tile, Vector2Int direction)
    {
        TileCell adjacentCell = grid.GetDirectionallyAdjacentCell(tile.cell, direction);

        TileCell newCell = null;

        while (adjacentCell != null)
        {
            if (adjacentCell.occupied)
            {
                if (CanMerge(tile, adjacentCell.tile))
                {
                    Merge(tile, adjacentCell.tile);
                    return true;
                }
                break;
            }
            newCell = adjacentCell;
            adjacentCell = grid.GetDirectionallyAdjacentCell(newCell, direction);
        }

        if (newCell != null)
        {
            tile.MoveTo(newCell);
            return true;
        }

        return false;
    }

    private IEnumerator WaitForChanges()
    {
        waiting = true;

        yield return new WaitForSeconds(waitDuration);

        waiting = false;

        foreach (Tile tile in tiles)
        {
            tile.locked = false;
        }

        if (tiles.Count < grid.GetSize())
        {
            CreateDefaultTile();
        }

        if (CheckForGameOver() == true)
        {
            gameManager.GameOver();
        }
    }

    private bool CanMerge(Tile a, Tile b)
    {
        return a.number == b.number && b.locked == false;
    }

    private void Merge(Tile a, Tile b)
    {
        tiles.Remove(a);
        a.Merge(b.cell);

        int index = Mathf.Clamp(FindIndexOfState(b.state) + 1, 0, tileStates.Length - 1);
        int number = b.number * 2;

        b.SetState(tileStates[index], number);

        gameManager.IncreaseScore(number);
    }

    private int FindIndexOfState(TileState state)
    {
        for (int i = 0; i < tileStates.Length; i++)
        {
            if (state == tileStates[i])
                return i;
        }

        return -1;
    }

    private bool CheckForGameOver()
    {
        if (tiles.Count != grid.GetSize())
            return false;

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        foreach (var tile in tiles)
        {
            foreach (var direction in directions)
            {
                TileCell adjacentCell = grid.GetDirectionallyAdjacentCell(tile.cell, direction);

                if (adjacentCell != null && CanMerge(tile, adjacentCell.tile))
                {
                        return false;
                }
            }
        }

        return true;
    }
}

public partial class TileBoard
{
    private PlayerInputActions playerInputActions;
    private InputAction tilesUp;
    private InputAction tilesDown;
    private InputAction tilesLeft;
    private InputAction tilesRight;

    private void AwakeInput()
    {
        playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        SetUpInput();
    }

    private void OnDisable()
    {
        DisableInput();
    }

    private void SetUpInput()
    {
        tilesUp = playerInputActions.Player.TilesUp;
        tilesUp.Enable();
        tilesUp.performed += MoveTilesUp;

        tilesDown = playerInputActions.Player.TilesDown;
        tilesDown.Enable();
        tilesDown.performed += MoveTilesDown;

        tilesLeft = playerInputActions.Player.TilesLeft;
        tilesLeft.Enable();
        tilesLeft.performed += MoveTilesLeft;

        tilesRight = playerInputActions.Player.TilesRight;
        tilesRight.Enable();
        tilesRight.performed += MoveTilesRight;
    }

    private void EnableInput()
    {
        tilesUp.Enable();
        tilesDown.Enable();
        tilesLeft.Enable();
        tilesRight.Enable();
    }

    private void DisableInput()
    {
        tilesUp.Disable();
        tilesDown.Disable();
        tilesLeft.Disable();
        tilesRight.Disable();
    }

    private void MoveTilesUp(InputAction.CallbackContext context)
    {
        if (waiting == false)
            MoveTiles(Vector2Int.up, 0, 1, 1, 1);
    }

    private void MoveTilesDown(InputAction.CallbackContext context)
    {
        if (waiting == false)
            MoveTiles(Vector2Int.down, 0, 1, grid.GetHeight() - 2, -1);
    }

    private void MoveTilesLeft(InputAction.CallbackContext context)
    {
        if (waiting == false)
            MoveTiles(Vector2Int.left, 1, 1, 0, 1);
    }

    private void MoveTilesRight(InputAction.CallbackContext context)
    {
        if (waiting == false)
            MoveTiles(Vector2Int.right, grid.GetWidth() - 2, -1, 0, 1);
    }
}