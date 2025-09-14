using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModUI : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text text;

    [SerializeField] private Color selectedTextColor;
    [SerializeField] private Color unselectedTextColor;

    [SerializeField] private Color selectedBackgroundColor;
    [SerializeField] private Color unselectedBackgroundColor;

    private void Awake()
    {
        Unselect();
    }

    public void ChangeText(string newText)
    {
        text.text = newText;
    }

    public void Select()
    {
        background.color = selectedBackgroundColor;
        text.color = selectedTextColor;
    }

    public void Unselect()
    {
        background.color = unselectedBackgroundColor;
        text.color = unselectedTextColor;
    }
}
