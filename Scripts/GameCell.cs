using UnityEngine;
using UnityEngine.EventSystems;

public class GameCell : MonoBehaviour, IPointerDownHandler
{
    private int cellIndex;
    private TicTacToeManager gameManager;

    public void Initialize(int index, TicTacToeManager manager)
    {
        cellIndex = index;
        gameManager = manager;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Pointer DOWN on Cell: " + cellIndex);

        if (gameManager != null)
        {
            gameManager.OnCellClicked(cellIndex, gameObject);
        }
    }

    public void ClearMarker()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
