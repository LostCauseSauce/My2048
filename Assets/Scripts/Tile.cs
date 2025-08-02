using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Tile : MonoBehaviour
{
    public TileState state { get; private set; }
    public TileCell cell { get; private set; }
    public int number { get; private set; }
    public bool locked { get; set; }

    private Image background;
    private TextMeshProUGUI text;

    private void Awake()
    {
        background = GetComponent<Image>();
        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void SetState(TileState state, int number)
    {
        this.state = state;
        this.number = number;

        background.color = state.backgroundColor;
        text.color = state.textColor;

        text.text = number.ToString();
    }

    public void Spawn(TileCell cell)
    {
        if (this.cell != null)
        {
            this.cell.tile = null;
        }

        this.cell = cell;
        this.cell.tile = this;

        transform.position = cell.transform.position;
    }

    public void MoveTo(TileCell cell)
    {
        if (this.cell != null)
            this.cell.tile = null;

        this.cell = cell;
        this.cell.tile = this;

        StartCoroutine(AnimateTileMovement(cell.transform.position));
    }

    public void Merge(TileCell cell)
    {
        if (this.cell != null)
            this.cell.tile = null;

        this.cell = null;
        cell.tile.locked = true;

        StartCoroutine(AnimateTileMerge(cell.transform.position));
    }

    private IEnumerator AnimateTileMovement(Vector3 moveTo)
    {
        Vector3 moveFrom = transform.position;

        float elapsed = 0.0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(moveFrom, moveTo, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = moveTo;
    }

    private IEnumerator AnimateTileMerge(Vector3 moveTo)
    {
        Vector3 moveFrom = transform.position;

        float elapsed = 0.0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(moveFrom, moveTo, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = moveTo;

        Destroy(gameObject);
    }
}
