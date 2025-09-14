using System.Collections.Generic;
using UnityEngine;

public class StrikesManager : MonoBehaviour
{
    public int maxStrikes = 2;
    public int numStrikes = 0;

    [SerializeField] private GameObject prefab;

    private List<StrikeScript> strikes = new List<StrikeScript>();

    private void Start()
    {
        InitializeStrikes();
    }

    public void Strike()
    {
        strikes[numStrikes].SetStrike(true);
        numStrikes++;
    }

    private void InitializeStrikes()
    {
        if (strikes.Count > 0) DestroyAllStrikes();
        
        for (int i = 0; i < maxStrikes; i++)
        {
            GameObject newStrike = Instantiate(prefab, transform);
            strikes.Add(newStrike.GetComponent<StrikeScript>());
        }
    }

    private void IncreaseMaxStrikes()
    {
        //increase max
        maxStrikes++;
        
        //re-init strikes
        InitializeStrikes();
    }

    private void DestroyAllStrikes()
    {
        //destroy each in strikes
        foreach (StrikeScript strike in strikes)
        {
            Destroy(strike.gameObject);
        }
        
        //clear list
        strikes.Clear();
    }

    public bool OutOfStrikes()
    {
        return numStrikes >= maxStrikes;
    }
}
