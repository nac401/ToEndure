using System;
using TMPro;
using UnityEngine;

public class FinalDisplayScript : MonoBehaviour
{
    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }
    
    void OnEnable()
    {
        _text.text = "TASK " + TypingManager.Instance.tasks + " FAILED";
    }
}
