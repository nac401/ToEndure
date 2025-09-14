using System;
using UnityEngine;

public class GeneralTools : MonoBehaviour
{
    public static string Format(float value)
    {
        string formatted = String.Format("{0:0.0}", value);
        
        return formatted;
    }
}
