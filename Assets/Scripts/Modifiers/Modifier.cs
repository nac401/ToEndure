using System;
using Random = System.Random;
using UnityEngine;

[Serializable]
public class Modifier
{
    public bool isNegative = false;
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
    public float multMax = 2.3f;
    
    //word size
    public int wordSize = 0;
    public int minSize = 6;
    public int maxSize = 12;
    
    //time
    public float additionalTime = 0;
    public float minTime = 0.5f;
    public float maxTime = 2f;

    public Modifier(ModifierType t)
    {
        isNegative = false;
        Generate(t);
    }

    public Modifier(NegativeType t)
    {
        isNegative = true;
        GenerateNegative(t);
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
            case ModifierType.PointsPerWordEnhance:
                TypingManager.Instance.pointsPerWord += enhanceStrength;
                break;
            case ModifierType.DoubleLetterMult:
                TypingManager.Instance.doubleLetterMult = multStrength;
                ModifierManager.Instance.modifierPool.Remove(ModifierType.DoubleLetterMult);
                break;
            case ModifierType.SameLetterFrontBackMult:
                TypingManager.Instance.sameLetterFrontBackMult = multStrength;
                ModifierManager.Instance.modifierPool.Remove(ModifierType.SameLetterFrontBackMult);
                break;
            case ModifierType.IncreaseTimer:
                TypingManager.Instance.startingTime += additionalTime;
                break;
            case ModifierType.IncreaseTimePerWord:
                TypingManager.Instance.timePerWord += additionalTime;
                break;
            case ModifierType.IncreaseMaxStrikes:
                StrikesManager.Instance.IncreaseMaxStrikes();
                if (StrikesManager.Instance.maxStrikes >= 4) ModifierManager.Instance.modifierPool.Remove(ModifierType.IncreaseMaxStrikes);
                break;
            case ModifierType.ClearAllStrikes:
                StrikesManager.Instance.ClearAllStrikes();
                break;
        }
    }

    public void ImplementNegativeModifier()
    {
        switch (BadType)
        {
            case NegativeType.WordSizeOnly:
                TypingManager.Instance.wordSizeOnly = wordSize;
                ModifierManager.Instance.negativePool.Remove(NegativeType.WordSizeOnly);
                break;
            case NegativeType.FirstLetterOnly:
                TypingManager.Instance.firstLetterOnly = character;
                ModifierManager.Instance.negativePool.Remove(NegativeType.FirstLetterOnly);
                break;
            case NegativeType.LastLetterOnly:
                TypingManager.Instance.lastLetterOnly = character;
                ModifierManager.Instance.negativePool.Remove(NegativeType.LastLetterOnly);
                break;
        }
    }
    
    private void Generate(ModifierType t)
    {
        Type = t;
        
        character = Alphabet[UnityEngine.Random.Range(0, Alphabet.Length)];
        
        //generate strengths
        enhanceStrength = UnityEngine.Random.Range(enhanceMin, enhanceMax);
        multStrength = UnityEngine.Random.Range(multMin, multMax);
        
        //generate word size
        wordSize = UnityEngine.Random.Range(minSize, maxSize);
        
        //time 
        additionalTime = UnityEngine.Random.Range(minTime, maxTime);

        switch (Type)
        {
            case ModifierType.FirstLetterMult:
                description = "words with the first letter '" + character + "' will multiply earned task progress by " + GeneralTools.Format(multStrength);
                break;
            case ModifierType.SingleLetterEnhance:
                description = "all instances of the letter '" + character + "' will accrue an additional " + enhanceStrength + " task progress";
                break;
            case ModifierType.WordSizeMult:
                multStrength += wordSize / 4f;
                description = "all words with " + wordSize + " letters or more will multiply earned task progress by  " + GeneralTools.Format(multStrength);
                break;
            case ModifierType.PointsPerWordEnhance:
                enhanceStrength *= 2;
                description = "all words generate an additional " + enhanceStrength;
                break;
            case ModifierType.DoubleLetterMult:
                multStrength *= 2;
                description = "any word with double letters will multiply earned task progress by "  + GeneralTools.Format(multStrength);
                break;
            case ModifierType.SameLetterFrontBackMult:
                multStrength *= 4;
                description = "any word with the same first and last letter will multiply earned task progress by " + GeneralTools.Format(multStrength);
                break;
            case ModifierType.IncreaseTimer:
                description = "increase task timer by " + GeneralTools.Format(additionalTime) + " seconds";
                break;
            case ModifierType.IncreaseTimePerWord:
                additionalTime /= 3;
                description = "increase bonus time per word by " + GeneralTools.Format(additionalTime) + " seconds";
                break;
            case ModifierType.IncreaseMaxStrikes:
                description = "increase max strikes by 1";
                break;
            case ModifierType.ClearAllStrikes:
                description = "clear all strikes";
                break;
        }
    }

    private void GenerateNegative(NegativeType t)
    {
        BadType = t;
        
        //generate character
        character = Alphabet[UnityEngine.Random.Range(0, Alphabet.Length)];
        
        //generate word size
        wordSize = UnityEngine.Random.Range(4, 8);
        
        switch (BadType)
        {
            case NegativeType.WordSizeOnly:
                description = "you may only submit words with " + wordSize + " letters or more";
                break;
            case NegativeType.FirstLetterOnly:
                description = "you may only submit words that start with " + character;
                break;
            case NegativeType.LastLetterOnly:
                description = "you may only submit words that end with "  + character;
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
    IncreaseTimePerWord,
    IncreaseMaxStrikes,
    ClearAllStrikes
}

public enum NegativeType
{
    WordSizeOnly,
    FirstLetterOnly,
    LastLetterOnly,
}
