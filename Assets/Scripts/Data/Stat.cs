using System;
using UnityEngine;

[Serializable]
public class Stat
{
    public float _baseValue;
    public float _bonusValue;

    public float _totalValue => Mathf.Max(0f, _baseValue + _bonusValue);

    public void AddModifier(float value)
    {
        _bonusValue += value;
    }

    public void ClearModifiers()
    {
        _bonusValue = 0f;
    }
}