using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField]private GameObject playerInput;
    [SerializeField]private GameObject enemyShoot;

    private bool isGameOver;
    private void OnEnable()
    {
        Player.PlayerDie += GameOver;
    }

    private void OnDisable()
    {
        Player.PlayerDie -= GameOver;
    }

    private void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // Dừng Input
        playerInput.SetActive(false);

        // Dừng Spawner
        enemyShoot.SetActive(false);
        Time.timeScale = 0f;

        Debug.Log("Game Over");
    }
    //chưa tạo button restart game nên để tạm thời nút T để restart game
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            RestartGame();
        }
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        enemyShoot.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}