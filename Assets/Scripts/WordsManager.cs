using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// words txt from bvacaliuc on Github
// https://github.com/dwyl/english-words/blob/master/words_alpha.txt

public class WordsManager : MonoBehaviour
{
    private Dictionary<char, List<string>> _allWords = new Dictionary<char, List<string>>();
    
    public List<string> usedWords;
    
    [SerializeField] private TextAsset dictionary;

    public bool repeated;
    
    #region Singleton
    //THE SINGLETON EXPERIENCE
    public static WordsManager Instance;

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
    
    private void Start()
    {
        ReadText();
    }

    private void ReadText()
    {
        string[] words = dictionary.text.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            char first = word[0];

            if (!_allWords.ContainsKey(first))
            {
                _allWords[first] = new List<string>();
            }
            
            string formatted = new string(word.Where(c => char.IsLetter(c)).ToArray());
            _allWords[first].Add(formatted);
        }
    }

    public bool VerifyWord(string word)
    {
        string temp = word.ToLower();
        
        //check if already used
        if (usedWords.Contains(temp))
        {
            repeated = true;
            return false;
        }
        
        //check if in dictionary
        char first = word[0];
        if (_allWords.ContainsKey(first))
        {
            if (_allWords[first].Contains(word))
            {
                usedWords.Add(word);
                return true;
            }
        }
        
        //false otherwise
        repeated = false;
        return false;
    }
}
