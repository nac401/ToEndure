using UnityEngine;
using UnityEngine.UI;

public class StrikeScript : MonoBehaviour
{
    [SerializeField] private Sprite strike;
    [SerializeField] private Sprite noStrike;
    private Image _image;

    private void Start()
    {
        _image = GetComponent<Image>();
    }

    public void SetStrike(bool striken)
    {
        if (striken) _image.sprite = strike;
        else _image.sprite = noStrike;
    }
}
