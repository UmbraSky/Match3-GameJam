using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class Tile : MonoBehaviour
{
    public int x;
    public int y;

    private Item _item;
    public Image icon;
    public Button button;

    public Tile Left => x > 0 ? Board.Instance.Tiles[x-1, y] : null;
    public Tile Top => y > 0 ? Board.Instance.Tiles[x, y - 1] : null;
    public Tile Right => x < Board.Instance.Width - 1 ? Board.Instance.Tiles[x+1, y] : null;
    public Tile Bottom => y < Board.Instance.Height - 1 ? Board.Instance.Tiles[x, y+1] : null;

    public Tile[] Neighbours => new[]{Left, Top, Right, Bottom,};


    public Item Item
    {
        get => _item;
        set
        {
            _item = value;

            if (_item != null)
            {
                icon.sprite = _item.sprite;
                icon.color = Color.white; 
                icon.enabled = true;
                icon.transform.localScale = Vector3.one;
            }
            else
            {
                icon.enabled = false;
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
{
    button.onClick.AddListener(() =>
    {
        if (Board.Instance.IsPowerupActive) return;
        Board.Instance.Select(this);
    });
}

    // Update is called once per frame
    void Update()
    {
        
    }

    public List<Tile> GetConnectedTiles()
    {
    List<Tile> result = new List<Tile>();

    if (Item == null) return result;

    List<Tile> horizontal = new List<Tile> { this };

    var current = Left;
    while (current != null && current.Item == Item)
    {
        horizontal.Add(current);
        current = current.Left;
    }

    current = Right;
    while (current != null && current.Item == Item)
    {
        horizontal.Add(current);
        current = current.Right;
    }

    if (horizontal.Count >= 3)
        result.AddRange(horizontal);

    List<Tile> vertical = new List<Tile> { this };

    current = Top;
    while (current != null && current.Item == Item)
    {
        vertical.Add(current);
        current = current.Top;
    }

    current = Bottom;
    while (current != null && current.Item == Item)
    {
        vertical.Add(current);
        current = current.Bottom;
    }

    if (vertical.Count >= 3)
        result.AddRange(vertical);

    return result.Distinct().ToList();
    }
}
