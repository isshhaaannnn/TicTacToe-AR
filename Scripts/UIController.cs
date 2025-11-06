using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [SerializeField] private TicTacToeManager ticTacToeManager;
    [SerializeField] private ARPlacementController arPlacementController;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject newGameButton;

    void Start()
    {
        if (gameUI != null)
            gameUI.SetActive(false);

        if (newGameButton != null)
            newGameButton.SetActive(true); // Always show New Game button
    }

    void Update()
    {
        // Show game UI when board is placed
        if (gameUI != null)
        {
            TicTacToeManager manager = FindObjectOfType<TicTacToeManager>();
            if (manager != null && !gameUI.activeSelf)
            {
                gameUI.SetActive(true);
            }
        }
    }

    public void OnResetButtonClicked()
    {
        Debug.Log("Reset Game Button Clicked");

        // Find GameBoard in scene
        TicTacToeManager manager = FindObjectOfType<TicTacToeManager>();

        if (manager != null)
        {
            manager.ResetGame();
            Debug.Log("Game Reset Successfully");
        }
        else
        {
            Debug.LogError("TicTacToeManager not found!");
        }
    }

    public void OnNewGameButtonClicked()
    {
        Debug.Log("New Game Button Clicked");

        // Find AR Placement Controller
        ARPlacementController controller = FindObjectOfType<ARPlacementController>();

        if (controller != null)
        {
            controller.ResetBoard();

            // Hide UI
            if (gameUI != null)
                gameUI.SetActive(false);

            Debug.Log("New Board Setup - Ready to place new board");
        }
        else
        {
            Debug.LogError("ARPlacementController not found!");
        }
    }
}
