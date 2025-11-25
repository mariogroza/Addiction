using DarkDeepDemo;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Player player;
    public ScoreManager scoreManager;
    bool checkIfScoreCalculated = false;
    public AudioSource nextLevel;
    [HideInInspector] public Vector2 levelStartingPosition;

    private void Start()
    {
        levelStartingPosition = player.rb.position;
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 5)
        {
            player.rb.transform.position = new Vector2(-254, -471);
            if (!checkIfScoreCalculated)
            {
                player.GetComponent<Player>().enabled = false;
                scoreManager.CalculateAndShowFinalScore();
                checkIfScoreCalculated = true;
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                scoreManager.DisableAndSaveFinalScore();
                player.GetComponent<Player>().enabled = true;
                LoadFirstScene();
            }
           
        }
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            checkIfScoreCalculated = false;
            player.resetCounter.resetCounter = 0;
            player.resetCounter.UpdateResetCounterText();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("CheckPoint"))
        {
            nextLevel.pitch = Random.Range(.4f, .6f);
            nextLevel.Play();
            LoadNextScene();
        }
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Respawn"))
        {
            player.respawn();
        }
    }
    private void LoadNextScene()
    {
        levelStartingPosition = player.rb.position;
        player.respawnPoint = levelStartingPosition;
        player.remainingBullets = 4;
        player.BulletUI.resetBulletUI();
        StartCoroutine(NextScene());
    }

    private void LoadFirstScene()
    {
        levelStartingPosition = new Vector2(-254, -471);
        player.respawnPoint = levelStartingPosition;
        player.remainingBullets = 4;
        player.BulletUI.resetBulletUI();
        StartCoroutine(FirstScene());
    }

    private IEnumerator NextScene()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
        { 
            SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
            yield return new WaitForSeconds(.1f);
            SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1, LoadSceneMode.Additive);
            yield return new WaitForSeconds(.1f);
            SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private IEnumerator FirstScene()
    {
        SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
        player.transform.position = levelStartingPosition;
        yield return new WaitForSeconds(.1f);
        SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    
}
