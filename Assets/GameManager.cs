using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/manual/index.html")]
public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button[] cells;
    [SerializeField] private TextMeshProUGUI gameStatusText;
    [SerializeField] private Button resetButton;

    [Header("Game Settings")]
    [SerializeField] private string playerOneTag = "X";
    [SerializeField] private string playerTwoTag = "O";

    private string _currentPlayer;
    private string[] _boardState = new string[9];
    private bool _isGameActive = true;

    // Standard Win Patterns
    private readonly int[,] _winPatterns = {
        { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 }, // Rows
        { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 }, // Columns
        { 0, 4, 8 }, { 2, 4, 6 }               // Diagonals
    };

    private void Start()
    {
        InitializeBoard();
        resetButton.onClick.AddListener(ResetGame);
    }

    private void InitializeBoard()
    {
        _currentPlayer = playerOneTag;
        gameStatusText.text = $"Player {_currentPlayer}'s Turn";

        for (int i = 0; i < cells.Length; i++)
        {
            int index = i; // Local copy for closure
            cells[i].onClick.AddListener(() => OnCellClicked(index));
            _boardState[i] = string.Empty;
            
            // Ensure TMP text is cleared
            var cellText = cells[i].GetComponentInChildren<TextMeshProUGUI>();
            if (cellText != null) cellText.text = string.Empty;
        }
    }

    private void OnCellClicked(int index)
    {
        if (!_isGameActive || !string.IsNullOrEmpty(_boardState[index]))
            return;

        UpdateCell(index);

        if (CheckWin())
        {
            EndGame($"{_currentPlayer} Wins!");
        }
        else if (CheckDraw())
        {
            EndGame("It's a Draw!");
        }
        else
        {
            TogglePlayer();
        }
    }

    private void UpdateCell(int index)
    {
        _boardState[index] = _currentPlayer;
        cells[index].GetComponentInChildren<TextMeshProUGUI>().text = _currentPlayer;
    }

    private void TogglePlayer()
    {
        _currentPlayer = (_currentPlayer == playerOneTag) ? playerTwoTag : playerOneTag;
        gameStatusText.text = $"Player {_currentPlayer}'s Turn";
    }

    private bool CheckWin()
    {
        for (int i = 0; i < _winPatterns.GetLength(0); i++)
        {
            if (IsMatchingPattern(_winPatterns[i, 0], _winPatterns[i, 1], _winPatterns[i, 2]))
                return true;
        }
        return false;
    }

    private bool IsMatchingPattern(int a, int b, int c)
    {
        return !string.IsNullOrEmpty(_boardState[a]) && 
               _boardState[a] == _boardState[b] && 
               _boardState[a] == _boardState[c];
    }

    private bool CheckDraw()
    {
        return Array.TrueForAll(_boardState, cell => !string.IsNullOrEmpty(cell));
    }

    private void EndGame(string message)
    {
        gameStatusText.text = message;
        _isGameActive = false;
    }

    public void ResetGame()
    {
        _isGameActive = true;
        _currentPlayer = playerOneTag;
        gameStatusText.text = $"Player {_currentPlayer}'s Turn";

        for (int i = 0; i < cells.Length; i++)
        {
            _boardState[i] = string.Empty;
            cells[i].GetComponentInChildren<TextMeshProUGUI>().text = string.Empty;
        }
    }
}