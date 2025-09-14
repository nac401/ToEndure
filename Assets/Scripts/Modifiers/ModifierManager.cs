using System.Collections.Generic;
using UnityEngine;

public class ModifierManager : MonoBehaviour
{
    [Header("Modifier Component Lists")]
    public List<Modifier> modifiers;
    public List<GameObject> modifierObjects;
    public List<ModUI> modifierUIs;
    
    [Header("Modifier Settings")]
    [SerializeField] private int modsAvailable = 2;
    public bool modifierSelected = false;
    
    [Header("Prefab")]
    [SerializeField] private GameObject prefab;

    private int _selectIndex = 0;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            modifierUIs[_selectIndex].Unselect();
            _selectIndex++;
            if (_selectIndex >= modsAvailable) _selectIndex = 0;
            modifierUIs[_selectIndex].Select();
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            modifierUIs[_selectIndex].Unselect();
            _selectIndex--;
            if (_selectIndex < 0) _selectIndex = modsAvailable - 1;
            modifierUIs[_selectIndex].Select();
        }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            modifiers[_selectIndex].ImplementModifier();
            modifierSelected = true;
        }
    }
    
    public void GenerateModifiers(bool quality)
    {
        //set selected bool to false
        modifierSelected = false;
        
        //clear all lists
        modifiers.Clear();
        modifierUIs.Clear();
        DestroyCurrentModifiers();
        
        //generate mods
        for (int i = 0; i < modsAvailable; i++)
        {
            modifiers.Add(new Modifier(quality));
            
            GameObject newModifier = Instantiate(prefab, transform);
            modifierObjects.Add(newModifier);
            modifierUIs.Add(newModifier.GetComponent<ModUI>());
            modifierUIs[^1].ChangeText(modifiers[^1].description);
        }

        //select first mod
        _selectIndex = 0;
        modifierUIs[_selectIndex].Select();
    }

    private void DestroyCurrentModifiers()
    {
        foreach (GameObject modifier in modifierObjects)
        {
            Destroy(modifier);
        }
        modifierObjects.Clear();
    }
}
