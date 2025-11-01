using System;
using UnityEngine;

[Serializable]
public class WeaponConfig
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public int Damage { get; private set; }
    [field: SerializeField] public float Cooldown { get; private set; }

    public WeaponConfig(string name, int damage, float cooldown)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException($"\"{nameof(name)}\" не может быть пустым или содержать только пробел.", nameof(name));
        }

        Name = name;
        Damage = damage;
        Cooldown = cooldown;
    }
}
