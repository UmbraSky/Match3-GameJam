using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using System.Collections;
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

    [SerializeField] private GameObject highlightPrefab;

    private enum PowerupMode { None, Explode, Cross }
    private PowerupMode _powerupMode = PowerupMode.None;

    private List<GameObject> _highlights = new List<GameObject>();

    public bool IsPowerupActive => _powerupMode != PowerupMode.None;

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
        // if (Input.GetKeyDown(KeyCode.Z))
        // {
        //     EmotionManager.Instance.AddCharge(EmotionType.Anger, 10);
        // }

        // if (Input.GetKeyDown(KeyCode.X))
        // {
        //     EmotionManager.Instance.AddCharge(EmotionType.Joy, 10);
        // }

        // if (Input.GetKeyDown(KeyCode.C))
        // {
        //     EmotionManager.Instance.AddCharge(EmotionType.Fear, 10);
        // }

        // if (Input.GetKeyDown(KeyCode.V))
        // {
        //     EmotionManager.Instance.AddCharge(EmotionType.Sadness, 15);
        // }

        // if (Input.GetKeyDown(KeyCode.B))
        // {
        //     EmotionManager.Instance.AddCharge(EmotionType.Empathy, 20);
        // }
        
        // if (Input.GetKeyDown(KeyCode.P))
        // {
        //     EmotionManager.Instance.AddCharge(EmotionType.Calm, 20);
        // }
    }

    public async void Select(Tile tile)
    {
        if (_isSwapping) return;
        if (EmotionBalanceManager.IsGameOver) return;

        if (_selection.Count == 0)
        {
            _selection.Add(tile);
            return;
        }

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

        sequence.Join(icon1Transform.DOMove(icon2Transform.position, TweenDuration)).SetUpdate(true)
                .Join(icon2Transform.DOMove(icon1Transform.position, TweenDuration)).SetUpdate(true);

        await sequence.Play().AsyncWaitForCompletion();

        icon1Transform.SetParent(tile2.transform);
        icon2Transform.SetParent(tile1.transform);

        tile1.icon = icon2;
        tile2.icon = icon1;

        var tile1Item = tile1.Item;
        tile1.Item = tile2.Item;
        tile2.Item = tile1Item;

        ScoreCounter.Instance?.OnSwapPerformed();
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
        if (EmotionBalanceManager.IsGameOver) return;

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var tile = Tiles[x,y];

                if (tile.Item == null) continue;

                var connectedTiles = tile.GetConnectedTiles();

                if (connectedTiles.Count < 3) continue;

                poppedAny = true;
                
                var item = tile.Item;

                if (item != null && EmotionManager.Instance != null)
                {
                    EmotionManager.Instance.AddCharge(item.type, connectedTiles.Count);
                    EmotionBalanceManager.Instance.ApplyBalanceChange(item.type, connectedTiles.Count);
                }

                AudioManager.Instance.sfxSource.PlayOneShot(collectSound);
                if (tile.Item != null && ScoreCounter.Instance != null)
                {
                    ScoreCounter.Instance.AddScore(tile.Item.value * connectedTiles.Count);
                }

                var deflateSequence = DOTween.Sequence();
                foreach (var connectedTile in connectedTiles)
                {
                    deflateSequence.Join(connectedTile.icon.transform.DOScale(Vector3.zero, TweenDuration)).SetUpdate(true);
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
                        .SetUpdate(true)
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
    
    private void ClearHighlights()
    {
        foreach (var h in _highlights)
            Destroy(h);

        _highlights.Clear();
    }

    private Tile GetTileUnderMouse()
    {
        Vector2 mousePos = Input.mousePosition;

        foreach (var tile in Tiles)
        {
            if (tile == null) continue;

            RectTransform rect = tile.GetComponent<RectTransform>();

            if (RectTransformUtility.RectangleContainsScreenPoint(
                rect,
                mousePos,
                Camera.main))
            {
                return tile;
            }
        }

        return null;
    }

    public void ShowExplosionPreview(Tile center)
    {
        ClearHighlights();

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int x = center.x + dx;
                int y = center.y + dy;

                if (x >= 0 && x < Width && y >= 0 && y < Height)
                {
                    var tile = Tiles[x, y];
                    var h = Instantiate(highlightPrefab, tile.transform);
                    h.transform.localPosition = Vector3.zero;
                    _highlights.Add(h);
                }
            }
        }

        StartCoroutine(ClearHighlightsAfterDelay(1.2f));
    }

    public void ShowCrossPreview(Tile center)
    {
        ClearHighlights();

        for (int x = 0; x < Width; x++)
        {
            var tile = Tiles[x, center.y];
            var h = Instantiate(highlightPrefab, tile.transform);
            h.transform.localPosition = Vector3.zero;
            _highlights.Add(h);
        }

        for (int y = 0; y < Height; y++)
        {
            var tile = Tiles[center.x, y];
            var h = Instantiate(highlightPrefab, tile.transform);
            h.transform.localPosition = Vector3.zero;
            _highlights.Add(h);
        }

        StartCoroutine(ClearHighlightsAfterDelay(1.2f));
    }

    private async Task PopTiles(List<Tile> tiles)
    {
        if (tiles.Count == 0) return;

        var unique = tiles.Distinct().ToList();

        var seq = DOTween.Sequence();

        int totalScore = 0;

        foreach (var t in unique)
        {
            if (t.Item != null)
            {
                totalScore += t.Item.value;
            }

            seq.Join(t.icon.transform
                .DOScale(Vector3.zero, TweenDuration)
                .SetUpdate(true));
        }

        await seq.Play().AsyncWaitForCompletion();

        foreach (var t in unique)
            t.Item = null;

        ScoreCounter.Instance.AddScore(totalScore);

        AudioManager.Instance.sfxSource.PlayOneShot(collectSound);

        await CollapseColumns();
        await RefillBoard();

        if (CanPop())
            await Pop();
    }

    private async Task Explode3x3(Tile center)
    {
        var list = new List<Tile>();

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int x = center.x + dx;
                int y = center.y + dy;

                if (x >= 0 && x < Width && y >= 0 && y < Height)
                {
                    var t = Tiles[x, y];
                    if (t.Item != null)
                        list.Add(t);
                }
            }
        }

        await PopTiles(list);
    }

    private async Task ClearCross(Tile center)
    {
        var list = new List<Tile>();

        for (int x = 0; x < Width; x++)
        {
            var t = Tiles[x, center.y];
            if (t.Item != null)
                list.Add(t);
        }

        for (int y = 0; y < Height; y++)
        {
            var t = Tiles[center.x, y];
            if (t.Item != null)
                list.Add(t);
        }

        await PopTiles(list);
    }
    public async Task<List<Tile>> TriggerFearConversion(int amount)
    {
        List<Tile> changed = new();

        var valid = Tiles.Cast<Tile>()
            .Where(t => t.Item != null && t.Item.type != EmotionType.Calm)
            .ToList();

        int count = Mathf.Min(amount, valid.Count);

        for (int i = 0; i < count; i++)
        {
            var t = valid[UnityEngine.Random.Range(0, valid.Count)];
            valid.Remove(t);

            t.Item = ItemDatabase.Get(EmotionType.Fear);
            changed.Add(t);
        }

        return changed;
    }

    public void TriggerAnger(Tile center)
    {
        _ = Explode3x3(center);
    }

    public void TriggerJoy(Tile center)
    {
        _ = ClearCross(center);
    }

    public void ClearBoard()
    {
        var allTiles = Tiles
            .Cast<Tile>()
            .Where(t => t.Item != null)
            .ToList();

        _ = PopTiles(allTiles);
    }
    
    public Tile GetRandomTile()
    {
        var all = Tiles.Cast<Tile>().ToList();
        return all[UnityEngine.Random.Range(0, all.Count)];
    }
    public void HighlightTiles(List<Tile> tiles)
    {
        ClearHighlights();

        foreach (var tile in tiles)
        {
            var h = Instantiate(highlightPrefab, tile.transform);
            h.transform.localPosition = Vector3.zero;
            _highlights.Add(h);
        }

        // Auto clear after short time
        StartCoroutine(ClearHighlightsAfterDelay(1.5f));
    }

    private IEnumerator ClearHighlightsAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ClearHighlights();
    }
}