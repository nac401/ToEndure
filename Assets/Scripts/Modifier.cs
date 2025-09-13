using UnityEngine;

public class Modifier
{
    public ModifierType Type;
    public char RelevantChar;
    public char[] Alphabet = new [] { 'a', 'b', 'c', 'd', 'e', 'f', 'g',  'h', 'i', 'j', 'k', 'l', 'm', 'n',  'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
}

public enum ModifierType
{
    FirstLetterMult,
    SingleLetterEnhance,
    WordSizeMult,
    WordSizeOnly,
    FirstLetterOnly,
    DoubleLetterMult,
    SameLetterFrontBackMult,
    LastLetterOnly,
    SuffixOnly
}
