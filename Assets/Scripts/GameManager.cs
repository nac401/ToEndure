using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private float pressDuration = 1f;
    private bool _keyIsDown = false;
    private float _timer;

    private void Start()
    {
        _timer = pressDuration;
    }
    
    private void Update()
    {
        QuitOrReload();
    }

    private void QuitOrReload()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) _keyIsDown = true;
        else if (Input.GetKeyUp(KeyCode.Escape))
        {
            _keyIsDown = false;
            SceneManager.LoadScene(0);
        }

        if (_keyIsDown) _timer -= Time.deltaTime;
        else _timer = pressDuration;
        
        if (_timer <= 0) Application.Quit();
    }
}
