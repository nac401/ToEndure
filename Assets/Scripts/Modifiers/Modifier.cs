using System;
using Random = System.Random;
using UnityEngine;

[Serializable]
public class Modifier
{
    public ModifierType Type;
    public NegativeType BadType;
    public char character;
    public char[] Alphabet = new [] { 'a', 'b', 'c', 'd', 'e', 'f', 'g',  'h', 'i', 'j', 'k', 'l', 'm', 'n',  'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
    public string description = String.Empty;
    
    //enhance, linear
    public int enhanceStrength = 0;
    public int enhanceMin = 3;
    public int enhanceMax = 11;
    
    //mult, exponent
    public float multStrength = 0;
    public float multMin = 1.2f;
    public float multMax = 2f;
    
    //word size
    public int wordSize = 0;
    public int minSize = 5;
    public int maxSize = 10;

    public Modifier(bool quality)
    {
        if (quality) GenerateRandom();
        else GenerateRandomNegative();
    }

    public void ImplementModifier()
    {
        switch (Type)
        {
            case ModifierType.FirstLetterMult:
                if (TypingManager.Instance.firstLetterMultDic.ContainsKey(character))
                {
                    TypingManager.Instance.firstLetterMultDic[character] +=  multStrength;
                    break;
                }
                TypingManager.Instance.firstLetterMultDic.Add(character, multStrength);
                break;
            case ModifierType.SingleLetterEnhance:
                if (TypingManager.Instance.enhanceLetterDic.ContainsKey(character))
                {
                    TypingManager.Instance.enhanceLetterDic[character] +=  enhanceStrength;
                    break;
                }
                TypingManager.Instance.enhanceLetterDic.Add(character, enhanceStrength);
                break;
            case ModifierType.WordSizeMult:
                if (TypingManager.Instance.wordSizeMultDic.ContainsKey(wordSize))
                {
                    TypingManager.Instance.wordSizeMultDic[wordSize] +=  multStrength;
                    break;
                }
                TypingManager.Instance.wordSizeMultDic.Add(wordSize, multStrength);
                break;
        }
    }
    
    private void GenerateRandom()
    {
        int random = UnityEngine.Random.Range(0, 3);
        Type = (ModifierType) random;
        
        character = Alphabet[UnityEngine.Random.Range(0, Alphabet.Length)];
        
        //generate strengths
        enhanceStrength = UnityEngine.Random.Range(enhanceMin, enhanceMax);
        multStrength = UnityEngine.Random.Range(multMin, multMax);
        if (Type == ModifierType.WordSizeMult) multStrength *= 2;
        
        //generate word size
        wordSize = UnityEngine.Random.Range(minSize, maxSize);

        switch (Type)
        {
            case ModifierType.FirstLetterMult:
                description = "words with the first letter '" + character + "' will multiply earned task progress by " + GeneralTools.Format(multStrength);
                break;
            case ModifierType.SingleLetterEnhance:
                description = "all instances of the letter '" + character + "' will accrue an additional " + enhanceStrength + " task progress";
                break;
            case ModifierType.WordSizeMult:
                description = "all words with " + wordSize + " letters or more will multiply earned task progress by  " + GeneralTools.Format(multStrength);
                break;
        }
    }

    private void GenerateRandomNegative()
    {
        int random = UnityEngine.Random.Range(0, 2);
        BadType = (NegativeType) random;
        
        character = Alphabet[UnityEngine.Random.Range(0, Alphabet.Length)];
        
        switch (BadType)
        {
            case NegativeType.WordSizeOnly:
                break;
            case NegativeType.FirstLetterOnly:
                break;
        }
    }
}

public enum ModifierType
{
    FirstLetterMult,
    SingleLetterEnhance,
    WordSizeMult,
    PointsPerWordEnhance,
    DoubleLetterMult,
    SameLetterFrontBackMult,
    IncreaseTimer,
    IncreaseTimePerWord
}

public enum NegativeType
{
    WordSizeOnly,
    FirstLetterOnly,
    LastLetterOnly,
    SuffixOnly
}
