using System;
using TMPro;
using UnityEngine;

public class Cursor : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private Vector2 offset = new Vector2(10, -10);
    [SerializeField] private Vector2 startingPosition = new Vector2(10, 0);
    private RectTransform _rectTransform;
    

    private void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (text.text == String.Empty)
        {
            _rectTransform.anchoredPosition = startingPosition;
            return;
        }
        _rectTransform.anchoredPosition = text.GetRenderedValues() + offset;
    }
}
