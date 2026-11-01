using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine;
using System;
using System.Collections.Generic;

// [RequireComponent(typeof(ItemHandle))]
public class EntityData : MonoBehaviour
{
    [Header("Information (Entity Data)")]
    public string _entityName;

    [Space]
    [Header("Health and Resistance (Entity Data)")]
    public Stat _health;
    public float _heathLost;

    [Space]
    [Header("Weapon Damage")]
    public Stat _firingSpeed;
    public Stat _weaponDamage;
    public Stat _weaponCriticalChance;
    public Stat _weaponCriticalDamage;
    public Stat _weaponPierce;

    [Space]
    [Header("Misc")]
    public Stat _moveSpeed;
    public Stat _luck;
    public Stat _zoom;
    public Stat _projectileLifeTime;
    public Stat _turretCount;

    [Space]
    [Header("Attribute")]
    public bool _isWeaponDamageResist;
    public bool _isEnemy;
    public bool _isInvulnerabled = false;


    [Header("Damage Flash")]
    public float _damageFlashDuration = 0.1f;

    private Renderer[] _renderers;
    private MaterialPropertyBlock _block;
    private Coroutine _flashRoutine;

    private readonly List<Color> _originalColors = new();



    // public void ProcOnHit(EntityData enemy, Weapon weapon = null)
    // {
    //     OnHit?.Invoke(this, enemy, weapon);
    // }


    public virtual void Dead()
    {
        if (_isEnemy)
        {

        }
        else
        {
            _isInvulnerabled = true;
        }
        

    }


    protected virtual float DamageResistance(float resistance)
    {
        float totalReduction = resistance / (resistance + 100);
        return totalReduction;
    }

    public void TakeDamage(float weaponDamage)
    {
        if (_isInvulnerabled)
            return;

        float finalDamage = weaponDamage;

        Debug.Log($"{_entityName} takes {finalDamage}");

        FlashDamage();

        _heathLost += finalDamage;

        if (_heathLost >= _health._totalValue)
            Dead();
    }

    public void ClearAllModifiers()
    {
        var fields = GetType().GetFields();

        foreach (var field in fields)
        {
            if (field.FieldType == typeof(Stat))
            {
                Stat stat = (Stat)field.GetValue(this);
                stat?.ClearModifiers();
            }
        }
    }


    public virtual void CriticalCalculation(out bool weaponCritical)
    {
        weaponCritical = UnityEngine.Random.value <= _weaponCriticalChance._totalValue * _luck._totalValue;
    }

    void CacheOriginalColors()
    {
        _originalColors.Clear();

        foreach (var r in _renderers)
        {
            foreach (var mat in r.sharedMaterials)
            {
                if (mat != null && mat.HasProperty("_BaseColor"))
                    _originalColors.Add(mat.GetColor("_BaseColor"));
                else
                    _originalColors.Add(Color.white);
            }
        }
    }

    void SetColor(Color color)
    {
        foreach (var r in _renderers)
        {
            for (int i = 0; i < r.sharedMaterials.Length; i++)
            {
                r.GetPropertyBlock(_block, i);
                _block.SetColor("_BaseColor", color);
                r.SetPropertyBlock(_block, i);
            }
        }
    }

    void ResetColor()
    {
        int colorIndex = 0;

        foreach (var r in _renderers)
        {
            for (int i = 0; i < r.sharedMaterials.Length; i++)
            {
                r.GetPropertyBlock(_block, i);

                if (colorIndex < _originalColors.Count)
                    _block.SetColor("_BaseColor", _originalColors[colorIndex]);

                r.SetPropertyBlock(_block, i);
                colorIndex++;
            }
        }
    }

    IEnumerator DamageFlashRoutine()
    {
        SetColor(Color.red);

        yield return new WaitForSeconds(_damageFlashDuration);

        ResetColor();

        _flashRoutine = null;
    }

    public void FlashDamage()
    {
        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(DamageFlashRoutine());
    }
}