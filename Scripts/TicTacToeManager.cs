using UnityEngine;
using TMPro;

public class TicTacToeManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI turnText;

    private int currentPlayer = 0; // 0 = X, 1 = O
    private int[] boardState = new int[9]; // -1 = empty, 0 = X, 1 = O
    private int turnCount = 0;
    private bool gameOver = false;
    private GameCell[] cells;
    private TextMesh[] cellTexts = new TextMesh[9];

    void Start()
    {
        cells = GetComponentsInChildren<GameCell>();

        Debug.Log("Found " + cells.Length + " cells");

        // Create text meshes on each cell
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i].Initialize(i, this);

            // Add a TextMesh to display X or O
            GameObject textObj = new GameObject("CellText_" + i);
            textObj.transform.parent = cells[i].transform;
            textObj.transform.localPosition = Vector3.zero;
            textObj.transform.localRotation = Quaternion.Euler(90, 0, 0);
            textObj.transform.localScale = new Vector3(1, 1, 1);

            TextMesh tm = textObj.AddComponent<TextMesh>();
            tm.text = "";
            tm.fontSize = 40;
            tm.characterSize = 0.1f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;

            cellTexts[i] = tm;
        }

        InitializeGame();
    }

    void InitializeGame()
    {
        for (int i = 0; i < boardState.Length; i++)
        {
            boardState[i] = -1;
        }

        currentPlayer = 0;
        turnCount = 0;
        gameOver = false;

        // Clear all cell texts
        for (int i = 0; i < cellTexts.Length; i++)
        {
            cellTexts[i].text = "";
        }

        UpdateUI();
    }

    public void OnCellClicked(int cellIndex, GameObject cellObject)
    {
        Debug.Log("=== CELL CLICKED ===");
        Debug.Log("Cell Index: " + cellIndex);
        Debug.Log("Current Player: " + (currentPlayer == 0 ? "X" : "O"));

        if (gameOver)
        {
            Debug.Log("Game already over!");
            return;
        }

        if (boardState[cellIndex] != -1)
        {
            Debug.Log("Cell already occupied!");
            return;
        }

        // Mark the cell
        boardState[cellIndex] = currentPlayer;
        turnCount++;

        // Display marker as text
        if (currentPlayer == 0)
        {
            cellTexts[cellIndex].text = "X";
            cellTexts[cellIndex].color = Color.blue;
            Debug.Log("X placed at cell " + cellIndex);
        }
        else
        {
            cellTexts[cellIndex].text = "O";
            cellTexts[cellIndex].color = Color.red;
            Debug.Log("O placed at cell " + cellIndex);
        }

        // Check for winner after turn 5 (minimum possible winning condition)
        if (turnCount >= 5)
        {
            CheckWinner();
        }

        // Check for draw
        if (turnCount >= 9 && !gameOver)
        {
            gameOver = true;
            if (statusText != null)
            {
                statusText.text = "It's a Draw!";
            }
            Debug.Log("DRAW!");
            return;
        }

        // Switch player
        if (!gameOver)
        {
            currentPlayer = 1 - currentPlayer;
            UpdateUI();
        }
    }

    void CheckWinner()
    {
        // All possible winning combinations
        int[][] winConditions = new int[][]
        {
            // Rows
            new int[] {0, 1, 2},
            new int[] {3, 4, 5},
            new int[] {6, 7, 8},
            
            // Columns
            new int[] {0, 3, 6},
            new int[] {1, 4, 7},
            new int[] {2, 5, 8},
            
            // Diagonals
            new int[] {0, 4, 8},
            new int[] {2, 4, 6}
        };

        foreach (int[] condition in winConditions)
        {
            // Check if X wins (all three cells have 0)
            if (boardState[condition[0]] == 0 &&
                boardState[condition[1]] == 0 &&
                boardState[condition[2]] == 0)
            {
                gameOver = true;
                if (statusText != null)
                {
                    statusText.text = "Player X Wins!";
                }
                Debug.Log("X WINS!");
                return;
            }

            // Check if O wins (all three cells have 1)
            if (boardState[condition[0]] == 1 &&
                boardState[condition[1]] == 1 &&
                boardState[condition[2]] == 1)
            {
                gameOver = true;
                if (statusText != null)
                {
                    statusText.text = "Player O Wins!";
                }
                Debug.Log("O WINS!");
                return;
            }
        }
    }

    void UpdateUI()
    {
        if (!gameOver && turnText != null && statusText != null)
        {
            turnText.text = (currentPlayer == 0) ? "Turn: X" : "Turn: O";
            statusText.text = "Game in Progress";
        }
    }

    public void ResetGame()
    {
        Debug.Log("RESETTING GAME");
        InitializeGame();
    }
}
