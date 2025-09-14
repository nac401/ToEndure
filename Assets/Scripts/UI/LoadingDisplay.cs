using TMPro;
using UnityEngine;

public class LoadingDisplay : MonoBehaviour
{
    [SerializeField] private float interval = 0.5f;
    private string[] loadings = new[] { "loading", "loading.", "loading..", "loading..." };
    private TMP_Text _text;
    private float _timer;
    private int _index;

    private void Start()
    {
        //get tmp
        _text = GetComponent<TMP_Text>();
        
        //set timer
        _timer = interval;
        
        //set text
        _text.text = loadings[_index];
    }

    private void Update()
    {
        //subtract time from timer
        _timer -= Time.deltaTime;

        //if 0 do:
        if (_timer <= 0f)
        {
            _index++;
            if (_index >= loadings.Length) _index = 0;
            _timer = interval;
            _text.text = loadings[_index];
            
        }
    }
}
