using System.Collections.Generic;
using UnityEngine;

public class ModifierManager : MonoBehaviour
{
    [Header("Modifier Component Lists")]
    public List<Modifier> modifiers;
    public List<GameObject> modifierObjects;
    public List<ModUI> modifierUIs;
    private List<ModifierType> currentTypeList =  new List<ModifierType>();
    
    [Header("Modifier Settings")]
    [SerializeField] private int modsAvailable = 2;
    public bool modifierSelected = false;
    
    [Header("Prefab")]
    [SerializeField] private GameObject prefab;
    
    [Header("Modifier Pool")]
    public List<ModifierType> modifierPool = new List<ModifierType>()
        {
            ModifierType.FirstLetterMult,
            ModifierType.FirstLetterMult,
            ModifierType.FirstLetterMult,
            ModifierType.SingleLetterEnhance,
            ModifierType.SingleLetterEnhance,
            ModifierType.SingleLetterEnhance,
            ModifierType.SingleLetterEnhance,
            ModifierType.WordSizeMult,
            ModifierType.WordSizeMult,
            ModifierType.PointsPerWordEnhance,
            ModifierType.PointsPerWordEnhance,
            ModifierType.PointsPerWordEnhance,
            ModifierType.DoubleLetterMult,
            ModifierType.SameLetterFrontBackMult,
            ModifierType.IncreaseTimer,
            ModifierType.IncreaseTimePerWord,
            ModifierType.IncreaseMaxStrikes,
            ModifierType.ClearAllStrikes,
            ModifierType.ClearAllStrikes
        };

    public List<NegativeType> negativePool = new List<NegativeType>()
    {
        NegativeType.WordSizeOnly,
        NegativeType.FirstLetterOnly,
        NegativeType.LastLetterOnly
    };

    private int _selectIndex = 0;
    
    #region Singleton
    //THE SINGLETON EXPERIENCE
    public static ModifierManager Instance;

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
            if (modifiers[_selectIndex].isNegative) modifiers[_selectIndex].ImplementNegativeModifier();
            else modifiers[_selectIndex].ImplementModifier();
            modifierSelected = true;
        }
    }
    
    public void GenerateModifiers()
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
            //get and add random type
            ModifierType randomType = modifierPool[Random.Range(0, modifierPool.Count)];
            
            //ensure no duplicates
            if (currentTypeList.Contains(randomType)) randomType = (ModifierType)(((int)randomType + 1) % 10);
            
            //add to type list to ensure no duplicates
            currentTypeList.Add(randomType);
            
            //add to modifier list
            modifiers.Add(new Modifier(randomType));
            
            //instantiate
            GameObject newModifier = Instantiate(prefab, transform);
            
            //add to remaining component lists
            modifierObjects.Add(newModifier);
            modifierUIs.Add(newModifier.GetComponent<ModUI>());
            modifierUIs[^1].ChangeText(modifiers[^1].description);
        }

        //select first mod
        _selectIndex = 0;
        modifierUIs[_selectIndex].Select();
    }
    
    public void GenerateNegativeModifiers()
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
            //get and add random type
            NegativeType randomType = negativePool[Random.Range(0, negativePool.Count)];
            modifiers.Add(new Modifier(randomType));
            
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
