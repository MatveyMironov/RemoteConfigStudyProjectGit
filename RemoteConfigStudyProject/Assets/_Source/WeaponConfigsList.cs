using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WeaponConfigsList
{
    [field: SerializeField] public List<WeaponConfig> Weapons { get; private set; }

    public WeaponConfigsList(List<WeaponConfig> weapons)
    {
        Weapons = weapons ?? throw new ArgumentNullException(nameof(weapons));
    }
}
