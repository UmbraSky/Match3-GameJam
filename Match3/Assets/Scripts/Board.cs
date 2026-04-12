using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public sealed class Board : MonoBehaviour
{
    public static Board Instance { get; private set; }
    public Row[] rows;
    public Tile[,] Tiles { get; private set; }

    public int Width => Tiles.GetLength(0);
    public int Height => Tiles.GetLength(1);

    private readonly List<Tile> _selection = new List<Tile>();

    private const float TweenDuration = 0.25f;

    private void Awake() => Instance = this; 

    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioSource audioSource;

    private bool _isSwapping;

    private void Start()
    {
        Tiles = new Tile[rows.Max(row => row.tiles.Length), rows.Length];

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var tile = rows[y].tiles[x];
                tile.x = x;
                tile.y = y;

                tile.Item = GetRandomItem(x, y);
                Tiles[x, y] = tile;
            }
        }

    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.A)) return;

        foreach (var connectedTile in Tiles[0, 0].GetConnectedTiles())
        {
            connectedTile.icon.transform.DOScale(1.25f, TweenDuration).Play();
        }
    }

    public async void Select(Tile tile)
    {
        if (_isSwapping) return;

        if (_selection.Count == 0)
        {
            _selection.Add(tile);
            return;
        }

        // prevent double-click same tile
        if (_selection[0] == tile)
        {
            ResetSelection();
            return;
        }

        if (Array.IndexOf(_selection[0].Neighbours, tile) == -1)
        {
            ResetSelection();
            return;
        }

        _selection.Add(tile);

        _isSwapping = true;

        await Swap(_selection[0], _selection[1]);

        if (CanPop())
        {
            await Pop();;
        }
        else
        {
            await Swap(_selection[0], _selection[1]);
        }

        _selection.Clear();
        _isSwapping = false;
    }

    public async Task Swap(Tile tile1, Tile tile2)
    {
        var icon1 = tile1.icon;
        var icon2 = tile2.icon; 

        var icon1Transform = icon1.transform;
        var icon2Transform = icon2.transform;

        var sequence = DOTween.Sequence();

        sequence.Join(icon1Transform.DOMove(icon2Transform.position, TweenDuration))
                .Join(icon2Transform.DOMove(icon1Transform.position, TweenDuration));

        await sequence.Play().AsyncWaitForCompletion();

        icon1Transform.SetParent(tile2.transform);
        icon2Transform.SetParent(tile1.transform);

        tile1.icon = icon2;
        tile2.icon = icon1;

        var tile1Item = tile1.Item;
        tile1.Item = tile2.Item;
        tile2.Item = tile1Item;
    }

    private bool CanPop()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (Tiles[x,y].Item != null && Tiles[x,y].GetConnectedTiles().Count >= 3)
                    return true;
            }
        }

        return false;
    }

    private async Task Pop()
    {
        bool poppedAny = false;

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var tile = Tiles[x,y];

                if (tile.Item == null) continue;

                var connectedTiles = tile.GetConnectedTiles();

                if (connectedTiles.Count < 3) continue;

                poppedAny = true;

                UIAudioManager.Instance.sfxSource.PlayOneShot(collectSound);
                ScoreCounter.Instance.Score += tile.Item.value * connectedTiles.Count;

                var deflateSequence = DOTween.Sequence();
                foreach (var connectedTile in connectedTiles)
                {
                    deflateSequence.Join(connectedTile.icon.transform.DOScale(Vector3.zero, TweenDuration));
                }
                await deflateSequence.Play().AsyncWaitForCompletion();

                foreach (var connectedTile in connectedTiles)
                {
                    connectedTile.Item = null;
                }
            }
        }

        if (!poppedAny) return;

        await CollapseColumns();
        await RefillBoard();

        if (CanPop())
        {
            await Pop();
        }
    }

    private async Task CollapseColumns()
    {
        for (int x = 0; x < Width; x++)
        {
            int emptySpaces = 0;

            for (int y = Height - 1; y >= 0; y--)
            {
                var tile = Tiles[x, y];

                if (tile.Item == null)
                {
                    emptySpaces++;
                }
                else if (emptySpaces > 0)
                {
                    var targetTile = Tiles[x, y + emptySpaces];

                    // Move the DATA only
                    targetTile.Item = tile.Item;
                    tile.Item = null;

                    var icon = targetTile.icon;

                    Vector3 startPos = tile.transform.position;
                    Vector3 endPos = targetTile.transform.position;

                    icon.transform.position = startPos;

                    await icon.transform
                        .DOMove(endPos, TweenDuration)
                        .SetEase(Ease.InOutQuad)
                        .AsyncWaitForCompletion();
                }
            }
        }
    }

    private async Task RefillBoard()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var tile = Tiles[x, y];

                if (tile.Item != null) continue;

                var newItem = ItemDatabase.Items[UnityEngine.Random.Range(0, ItemDatabase.Items.Length)];
                tile.Item = newItem;

                var startPos = tile.transform.position + Vector3.up * 300f;
                tile.icon.transform.position = startPos;

                await tile.icon.transform
                    .DOMove(tile.transform.position, TweenDuration)
                    .SetEase(Ease.OutBounce)
                    .AsyncWaitForCompletion();
            }
        }
        if (!HasAnyValidMove())
        {
            await ShuffleBoard();
        }
    }
    private Item GetRandomItem(int x, int y)
    {
        Item newItem;

        do
        {
            newItem = ItemDatabase.Items[UnityEngine.Random.Range(0, ItemDatabase.Items.Length)];

        } while (
            (x >= 2 &&
            Tiles[x - 1, y]?.Item == newItem &&
            Tiles[x - 2, y]?.Item == newItem)
            ||
            (y >= 2 &&
            Tiles[x, y - 1]?.Item == newItem &&
            Tiles[x, y - 2]?.Item == newItem)
        );

        return newItem;
    }
    private void ResetSelection()
    {
        _selection.Clear();
    }

    private bool HasAnyValidMove()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var tile = Tiles[x, y];

                foreach (var n in tile.Neighbours)
                {
                    if (n == null) continue;

                    SwapItems(tile, n);

                    bool valid = CanPop();

                    SwapItems(tile, n);

                    if (valid)
                        return true;
                }
            }
        }

        return false;
    }

    private void SwapItems(Tile a, Tile b)
    {
        var tempItem = a.Item;
        a.Item = b.Item;
        b.Item = tempItem;
    }

    private async Task ShuffleBoard()
    {
        var allTiles = Tiles.Cast<Tile>().ToList();

        var items = allTiles.Select(t => t.Item).OrderBy(_ => UnityEngine.Random.value).ToList();

        for (int i = 0; i < allTiles.Count; i++)
        {
            allTiles[i].Item = items[i];
        }

        await Task.Yield();

        if (!HasAnyValidMove())
            await ShuffleBoard();
    }
    
}