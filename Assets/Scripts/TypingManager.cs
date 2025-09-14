using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TypingManager : MonoBehaviour
{
    public static bool InGame;
    
    [Header("Typing")]
    [SerializeField] private TMP_Text typingText;
    private string _currentWord = string.Empty;

    [Header("Score")]
    public int currentScore = 0;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private int startingTarget = 15;
    [SerializeField] private float scoreIncrement = 1.2f;
    public int tasks = 0;
    public float doubleLetterMult = 1f;
    public float sameLetterFrontBackMult = 1f;
    public int pointsPerWord = 0;
    private int _targetScore = 0;

    [Header("Timer")] 
    public float timePerWord = 2f;
    public float startingTime = 10f;
    [SerializeField] private ProgressBar timerBar;

    [Header("Feedback")] 
    [SerializeField] private GameObject acceptedFeedback;
    [SerializeField] private GameObject invalidFeedback;
    [SerializeField] private GameObject repeatedFeedback;
    [SerializeField] private GameObject restrictionFeedback;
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
    private Coroutine _startGameCoroutine;

    [Header("Timing")] 
    [SerializeField] private float shortWait = 0.4f;
    [SerializeField] private float regWait = 0.7f;
    [SerializeField] private float longWait = 1f;
    [SerializeField] private float extraWait = 1f;

    private WaitForSeconds _shortWait;
    private WaitForSeconds _wait;
    private WaitForSeconds _longWait;
    private WaitForSeconds _extraLongWait;

    [Header("Tutorial")] 
    [SerializeField] private bool enableTutorial = false;
    [SerializeField] private bool skipLoading = false;
    [SerializeField] private GameObject tutorial;
    public bool tutorialFinished = false;

    [Header("Modifiers")] 
    [SerializeField] private int roundsPerModifier = 3;
    [SerializeField] private ModifierManager modifierManager;
    public Dictionary<char, int> enhanceLetterDic = new Dictionary<char, int>();
    public Dictionary<char, float> firstLetterMultDic = new Dictionary<char, float>();
    public Dictionary<int, float> wordSizeMultDic = new Dictionary<int, float>();
    private Coroutine _modifierCoroutine;
    
    [Header("Strikes")]
    [SerializeField] private StrikesManager strikeManager;
    [SerializeField] private TMP_Text failureDisplay;
    [SerializeField] private GameObject finalDisplay;
    private Coroutine _errorCoroutine;
    private Coroutine _failureCoroutine;

    [Header("Restrictions")]
    public char firstLetterOnly = '?';
    public char lastLetterOnly = '?';
    public int wordSizeOnly = 0;

    [Header("Audio")] 
    [SerializeField] private AudioClip startupClip;
    [SerializeField] private float volume;
    [SerializeField] private ErrorAudio errorAudio;
    
    
    #region Singleton
    //THE SINGLETON EXPERIENCE
    public static TypingManager Instance;

    private void Awake()
    {
        //THERE CAN ONLY BE ONE
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    #endregion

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
        
        //start game
        StartGame();
    }

    private void Update()
    {
        if (!InGame) return;
        GetPlayerInput();
        
        //see if timer is finished
        if (timerBar.timerDone)
        {
            TriggerFailure(true);
            return;
        }
        
        //see if score finished
        if (currentScore < _targetScore) return;
        EndRound();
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
        //if word not word, return
        if (_currentWord == string.Empty) return;
        
        //check first letter
        if (firstLetterOnly != '?' && _currentWord[0] != firstLetterOnly)
        {
            Debug.Log("FIRST LETTER FAILED");
            
            //entry denied
            EntryDenied();

            //feedback
            ShowForSeconds(restrictionFeedback, timeShown);
            
            return;
        }

        //check last letter
        if (lastLetterOnly != '?' && _currentWord[^1] != lastLetterOnly)
        {
            Debug.Log("LAST LETTER FAILED");
            
            //entry denied
            EntryDenied();
            
            //feedback
            ShowForSeconds(restrictionFeedback, timeShown);

            return;
        }

        //check word size
        if (wordSizeOnly != 0 && _currentWord.Length < wordSizeOnly)
        {
            Debug.Log("WORD SIZE FAILED");
            
            //entry denied
            EntryDenied();
            
            //feedback
            ShowForSeconds(restrictionFeedback, timeShown);

            return;
        }
        
        //if word is not verified
        if (!WordsManager.Instance.VerifyWord(_currentWord))
        {
            //entry denied
            EntryDenied();
            
            //show feedback
            if (WordsManager.Instance.repeated) ShowForSeconds(repeatedFeedback, timeShown);
            else ShowForSeconds(invalidFeedback, timeShown);
            
            return;
        }
        
        //do score
        CalculateScore();
        SetScoreText();
        
        //add time
        timerBar.AddTime(timePerWord);
        
        //make current word nothing
        _currentWord = "";
        
        //print to tmp
        typingText.text = _currentWord;
        
        //show feedback
        ShowForSeconds(acceptedFeedback, timeShown);
        
        //put sfx here
    }

    private void EntryDenied()
    {
        //make current word nothing
        _currentWord = "";
        
        //print to tmp
        typingText.text = _currentWord;
            
        //trigger strike
        TriggerStrike();
        
        //put sfx here
        errorAudio.Play();
    }

    #region Score

    private void CalculateScore()
    {
        float tempScore = 0;
        
        //add score
        foreach (char c in _currentWord)
        {
            //add enhanced points
            foreach (char key in enhanceLetterDic.Keys)
            {
                if (c == key) tempScore += enhanceLetterDic[key];
            }
            
            //add standard point
            tempScore++;
        }

        //add bonus per word
        tempScore += pointsPerWord;
        
        //---NOW CALC MULT
        
        //double letter mult
        for (int i = 1; i < _currentWord.Length - 1; i++)
        {
            if (_currentWord[i] == _currentWord[i - 1] || _currentWord[i] == _currentWord[i + 1])
            {
                Debug.Log("HAS DOUBLE LETTER");
                tempScore *= doubleLetterMult;
                break;
            }   
        }
        
        //first letter front back mult
        if (_currentWord[0] == _currentWord[^1])
        {
            Debug.Log("HAS SAME FIRST AND LAST LETTER");
            tempScore *= sameLetterFrontBackMult;
        }
        
        //mult first letter
        foreach (char key in firstLetterMultDic.Keys)
        {
            if (key == _currentWord[0]) tempScore *= firstLetterMultDic[key];
        }

        //mult size
        foreach (int key in wordSizeMultDic.Keys)
        {
            if (key <= _currentWord.Length) tempScore *= wordSizeMultDic[key];
        }

        currentScore += Mathf.RoundToInt(tempScore);
        Debug.Log(tempScore);
    }

    private void IncrementScore()
    {
        tasks++;
        currentScore = 0;
        _targetScore = Mathf.RoundToInt(startingTarget * Mathf.Pow(scoreIncrement, tasks));
        SetScoreText();
    }

    private void SetScoreText()
    {
        scoreText.text = currentScore + " / " + _targetScore;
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
    
    #region Start Round

    public void StartGame()
    {
        if (_startGameCoroutine != null) StopCoroutine(_startGameCoroutine);
        _startGameCoroutine = StartCoroutine(StartGameCoroutine());
    }

    private IEnumerator StartGameCoroutine()
    {
        //not in game
        InGame = false;
        
        //TURN OFF ALL DISPLAYS
        TurnOffAllDisplays();

        //SET LOADING IF NOT SKIPPED
        if (!skipLoading)
        {
            AudioManager.Instance.PlaySound(startupClip, volume);
            
            yield return _shortWait;
        
            loadingDisplay.SetActive(true);

            yield return _extraLongWait;
            
            yield return _extraLongWait;
        
            loadingDisplay.SetActive(false);
        }
        
        yield return _shortWait;
        
        if (enableTutorial)
        {
            TurnOffAllDisplays();
            tutorial.SetActive(true);
            yield return new WaitUntil(() => tutorialFinished);
        }
        
        TurnOffAllDisplays();
        
        //SET LOADING IF NOT SKIPPED
        if (!skipLoading)
        {
            yield return _shortWait;
        
            loadingDisplay.SetActive(true);
            
            yield return _longWait;
        
            loadingDisplay.SetActive(false);
        }
        
        InitializeGameDisplay();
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
        //not in game anymore
        InGame = false;
        
        //ALL DISPLAYS OFF AND TIMER PAUSED
        timerBar.paused = true;
        
        yield return _shortWait;
        
        //TURN OFF ALL DISPLAYS
        TurnOffAllDisplays();

        yield return _wait;

        //SET END ROUND
        endRoundText.text = "TASK " + tasks;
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
        
        //LOADING OFF
        loadingDisplay.gameObject.SetActive(false);

        //TRIGGER MODIFIER IF APPROPRIATE # ROUNDS HAVE PASSED
        if (tasks % roundsPerModifier == 0)
        {
            OfferModifier();
            yield break;
        }

        if (tasks == 5 || tasks == 11 || tasks == 23)
        {
            OfferNegativeModifier();
            yield break;
        }
        
        InitializeGameDisplay();
    }

    #endregion

    #region Failure and Strikes
    
    private void TriggerStrike()
    {
        if (_errorCoroutine != null) StopCoroutine(_errorCoroutine);
        _errorCoroutine = StartCoroutine(TriggerErrorCoroutine());
    }

    private IEnumerator TriggerErrorCoroutine()
    {
        yield return _shortWait;
        
        strikeManager.Strike();
        
        //put sfx here
        
        if (strikeManager.OutOfStrikes()) TriggerFailure(false);
    }

    private void TriggerFailure(bool byTime)
    {
        if (_failureCoroutine != null) StopCoroutine(_failureCoroutine);
        _failureCoroutine = StartCoroutine(TriggerFailureCoroutine(byTime)); 
    }

    private IEnumerator TriggerFailureCoroutine(bool byTime)
    {
        //is failed
        InGame = false;
        
        yield return _shortWait;
        
        //TURN OFF ALL DISPLAYS
        TurnOffAllDisplays();
        
        yield return _shortWait;
        
        //TRIGGER FAILURE DISPLAY
        failureDisplay.gameObject.SetActive(true);

        if (byTime) failureDisplay.text = "QUOTA MISSED";
        else failureDisplay.text = "INCOMPETENCE";
        
        yield return _longWait;
        
        failureDisplay.gameObject.SetActive(false);
        
        loadingDisplay.SetActive(true);

        yield return _longWait;
        
        TurnOffAllDisplays();

        yield return _shortWait;

        finalDisplay.SetActive(true);
    }

    #endregion

    #region Modifier Section

    private void OfferModifier()
    {
        if (_modifierCoroutine != null) StopCoroutine(_modifierCoroutine);
        _modifierCoroutine = StartCoroutine(OfferModifierCoroutine());
    }

    private IEnumerator OfferModifierCoroutine()
    {
        //turn all off
        TurnOffAllDisplays();
        
        yield return _shortWait;
        
        modifierManager.gameObject.SetActive(true);
        modifierManager.GenerateModifiers();
        
        yield return new WaitUntil(() => modifierManager.modifierSelected);
        
        modifierManager.gameObject.SetActive(false);

        yield return _shortWait;
        
        loadingDisplay.gameObject.SetActive(true);

        yield return _longWait;
        
        InitializeGameDisplay();
    }

    private void OfferNegativeModifier()
    {
        if (_modifierCoroutine != null) StopCoroutine(_modifierCoroutine);
        _modifierCoroutine = StartCoroutine(OfferNegativeModifierCoroutine());
    }

    private IEnumerator OfferNegativeModifierCoroutine()
    {
        //turn all off
        TurnOffAllDisplays();
        
        yield return _shortWait;
        
        modifierManager.gameObject.SetActive(true);
        modifierManager.GenerateNegativeModifiers();
        
        yield return new WaitUntil(() => modifierManager.modifierSelected);
        
        modifierManager.gameObject.SetActive(false);

        yield return _shortWait;
        
        loadingDisplay.gameObject.SetActive(true);

        yield return _longWait;
        
        InitializeGameDisplay();
    }

    #endregion

    private void TurnOffAllDisplays()
    {
        tutorial.SetActive(false);
        gameDisplay.SetActive(false);
        endRoundText.gameObject.SetActive(false);
        endRoundMessage.gameObject.SetActive(false);
        loadingDisplay.SetActive(false);
        modifierManager.gameObject.SetActive(false);
        finalDisplay.SetActive(false);
        failureDisplay.gameObject.SetActive(false);
    }

    private void InitializeGameDisplay()
    {
        //TURN OFF ALL DISPLAYS
        TurnOffAllDisplays();
        
        //GAME START
        gameDisplay.SetActive(true);
        timerBar.ResetTimer(startingTime);
        
        //increment score
        IncrementScore();
        
        //in game now
        InGame = true;
    }
}
