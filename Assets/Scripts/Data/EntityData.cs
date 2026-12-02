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
    [Header("Weapon")]
    public Stat _firingSpeed;
    public Stat _weaponDamage;
    public Stat _weaponCriticalChance;
    public Stat _weaponCriticalDamage;
    public Stat _reloadSpeed;

    [Space]
    [Header("Misc")]
    public Stat _moveSpeed;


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


    public event Action<EntityData> OnDeath;

    public virtual void Dead()
    {
        if (_isEnemy)
        {
            OnDeath?.Invoke(this);
            gameObject.SetActive(false);
        }
    }

    public void TakeDamage(float weaponDamage)
    {
        if (_isInvulnerabled)
            return;

        float finalDamage = weaponDamage;

        Debug.Log($"{_entityName} takes {finalDamage}");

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
        weaponCritical = UnityEngine.Random.value <= _weaponCriticalChance._totalValue;
    }




}