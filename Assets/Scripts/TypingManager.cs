using System.Collections;
using TMPro;
using UnityEngine;

public class TypingManager : MonoBehaviour
{
    [Header("Typing")]
    [SerializeField] private TMP_Text typingText;
    private string _currentWord = string.Empty;

    [Header("Score")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private int startingTarget = 15;
    [SerializeField] private float scoreIncrement = 1.2f;
    private int _tasks = 0;
    private int _currentScore = 0;
    private int _targetScore = 0;

    [Header("Timer")] 
    [SerializeField] private float timePerWord = 2f;
    [SerializeField] private ProgressBar timerBar;

    [Header("Feedback")] 
    [SerializeField] private GameObject acceptedFeedback;
    [SerializeField] private GameObject invalidFeedback;
    [SerializeField] private GameObject repeatedFeedback;
    [SerializeField] private float timeShown = 0.5f;
    private Coroutine _showCoroutine;

    [Header("End Round")] 
    [SerializeField] private GameObject gameDisplay;
    [SerializeField] private TMP_Text endRoundText;
    [SerializeField] private TMP_Text endRoundMessage;
    [SerializeField] private GameObject loadingDisplay;
    private string[] randomMessages = new[]
    {
        "the company thanks you", "your service is noted", "the company is watching", "keep up the good work",
        "we are fans of busy hands", "you are doing your part", "our work is necessary", "failure is not an option",
        "the company has noticed your diligence", "your industry is captivating", "blessed be the work"
    };
    private Coroutine _endRoundCoroutine;

    [Header("Timing")] 
    [SerializeField] private float shortWait = 0.4f;
    [SerializeField] private float regWait = 0.7f;
    [SerializeField] private float longWait = 1f;
    [SerializeField] private float extraWait = 1f;

    private WaitForSeconds _shortWait;
    private WaitForSeconds _wait;
    private WaitForSeconds _longWait;
    private WaitForSeconds _extraLongWait;

    #region Start and Update

    private void Start()
    {
        //set timings
        _shortWait = new WaitForSeconds(shortWait);
        _wait = new WaitForSeconds(regWait);
        _longWait = new WaitForSeconds(longWait);
        _extraLongWait = new WaitForSeconds(extraWait);
        
        //set typing to nothing
        typingText.text = string.Empty;
        
        //set target score
        _targetScore = startingTarget;
        
        //set target text
        SetScoreText();
    }

    private void Update()
    {
        GetPlayerInput();
        UpdateScore();
    }

    #endregion

    private void GetPlayerInput()
    {
        string input = Input.inputString;

        //did not input anything
        if (input.Equals("")) return;
        
        //submit word
        if (Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.Space))
        {
            SubmitWord();
            return;
        }
        
        //backspace
        if (Input.GetKey(KeyCode.Backspace))
        {
            //return if empty
            if (_currentWord == string.Empty) return;
            
            //delete last character
            _currentWord = _currentWord.Substring(0, _currentWord.Length - 1);
            
            //print to tmp
            typingText.text = _currentWord;
            return;
        }
        
        //get character and append to string
        char c = input[0];
        _currentWord += c.ToString();
        
        //print to tmp
        typingText.text = _currentWord;
    }

    private void SubmitWord()
    {
        //if word is not verified
        if (!WordsManager.Instance.VerifyWord(_currentWord))
        {
            //reset score
            _currentScore = 0;
            SetScoreText();
            
            //make current word nothing
            _currentWord = "";
        
            //print to tmp
            typingText.text = _currentWord;
            
            //show feedback
            if (WordsManager.Instance.repeated) ShowForSeconds(repeatedFeedback, timeShown);
            else ShowForSeconds(invalidFeedback, timeShown);
            
            return;
        }
        
        //add score
        foreach (char c in _currentWord)
        {
            _currentScore++;
        }
        SetScoreText();
        
        //add time
        timerBar.AddTime(timePerWord);
        
        //make current word nothing
        _currentWord = "";
        
        //print to tmp
        typingText.text = _currentWord;
        
        //show feedback
        ShowForSeconds(acceptedFeedback, timeShown);
    }

    #region Score

    private void UpdateScore()
    {
        if (_currentScore < _targetScore) return;
        IncrementScore();
        EndRound();
    }

    private void IncrementScore()
    {
        _tasks++;
        _currentScore = 0;
        _targetScore = Mathf.RoundToInt(startingTarget * Mathf.Pow(scoreIncrement, _tasks));
        SetScoreText();
    }

    private void SetScoreText()
    {
        scoreText.text = _currentScore + " / " + _targetScore;
    }

    #endregion
    
    #region Feedback

    private void ShowForSeconds(GameObject display, float seconds) 
    {
        if (_showCoroutine != null) StopCoroutine(_showCoroutine);
        _showCoroutine = StartCoroutine(ShowForSecondsCoroutine(display, seconds));
    }

    private IEnumerator ShowForSecondsCoroutine(GameObject display, float seconds)
    {
        acceptedFeedback.SetActive(false);
        invalidFeedback.SetActive(false);
        repeatedFeedback.SetActive(false);
        
        display.SetActive(true);
        
        yield return new WaitForSeconds(seconds);
        
        display.SetActive(false);
    }

    #endregion

    #region End Round

    private void EndRound()
    {
        if (_endRoundCoroutine != null) StopCoroutine(_endRoundCoroutine);
        _endRoundCoroutine = StartCoroutine(EndRoundCoroutine());
    }

    private IEnumerator EndRoundCoroutine()
    {
        //GAME DISPLAY OFF AND TIMER PAUSED
        timerBar.paused = true;
        gameDisplay.SetActive(false);

        yield return _wait;

        //SET END ROUND
        endRoundText.text = "TASK " + _tasks;
        endRoundText.gameObject.SetActive(true);

        yield return _longWait;
        
        //END ROUND OFF
        endRoundText.gameObject.SetActive(false);

        yield return _wait;
        
        //SET RANDOM MESSAGE
        endRoundMessage.text = randomMessages[Random.Range(0, randomMessages.Length)];
        endRoundMessage.gameObject.SetActive(true);

        yield return _longWait;
        
        //MESSAGE OFF
        endRoundMessage.gameObject.SetActive(false);

        yield return _shortWait;
        
        //LOADING
        loadingDisplay.gameObject.SetActive(true);

        yield return _extraLongWait;
        
        //LOADING OFF AND GAME START
        loadingDisplay.gameObject.SetActive(false);
        gameDisplay.SetActive(true);
        timerBar.ResetTimer();
    }

    #endregion
}
