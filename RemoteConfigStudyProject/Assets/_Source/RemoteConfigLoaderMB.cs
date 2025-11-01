using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class RemoteConfigLoaderMB : MonoBehaviour
{
    [SerializeField] private string url;
    [SerializeField] private float timeout;

    [Header("Config Cash")]
    [SerializeField] private string configCashName;

    [Header("Default")]
    [SerializeField] private WeaponConfigsList defaultConfig;

    private string ConfigCashPath
    {
        get
        {
            string name = configCashName + ".json";
            string path = Path.Combine(Application.persistentDataPath, name);
            return path;
        }
    }

    private void Start()
    {
        StartCoroutine(LoadingRemoteConfig());
    }

    private IEnumerator LoadingRemoteConfig()
    {
        using UnityWebRequest request = UnityWebRequest.Get(url);
        request.timeout = (int)timeout;

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("Web request failed. Unable to load remote config.");

            LoadLocalConfigCash();
            yield break;
        }

        string csv = request.downloadHandler.text;
        Debug.Log(csv);

        string[] lines = csv.Split('\n');
        //TODO: optional add encoding sheet headers

        List<WeaponConfig> weapons = new();
        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            if (!TryCreateWeaponConfig(values, out WeaponConfig weapon))
            {
                Debug.Log("Remote config contains invalid data and won't be used.");

                //Or just remove invalid data from remote config
                LoadLocalConfigCash();
                yield break;
            }
            weapons.Add(weapon);
        }

        WeaponConfigsList weaponConfigsList = new(weapons);
        SaveLocalConfigCash(weaponConfigsList);
        ApplyConfig(weaponConfigsList);
    }

    private bool TryCreateWeaponConfig(string[] values, out WeaponConfig weaponConfig)
    {
        weaponConfig = null;

        string name = values[0];
        int damage = int.Parse(values[1]);
        float cooldown;
        try
        {
            cooldown = float.Parse(values[2], CultureInfo.InvariantCulture);
        }
        catch
        {
            Debug.Log("Weapon cooldown is invalid");

            return false;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            Debug.Log("Weapon name is invalid");

            return false;
        }

        if (damage <= 0)
        {
            Debug.Log("Weapon damage is invalid");

            return false;
        }

        if (cooldown <= 0.0f)
        {
            Debug.Log("Weapon cooldown is invalid");

            return false;
        }

        weaponConfig = new(name, damage, cooldown);

        return true;
    }

    private void SaveLocalConfigCash(WeaponConfigsList weaponConfigsList)
    {
        string json = JsonConvert.SerializeObject(weaponConfigsList);
        string path = ConfigCashPath;
        File.WriteAllText(path, json);

        Debug.Log($"Local config cash saved as json: [{path}]");
    }

    private void LoadLocalConfigCash()
    {
        string path = ConfigCashPath;

        if (!File.Exists(path))
        {
            Debug.Log($"Local config cash does not exist at: [{path}]");

            UseDefaultConfig();
            return;
        }

        string json = File.ReadAllText(path);
        WeaponConfigsList weaponConfigsList = JsonConvert.DeserializeObject<WeaponConfigsList>(json);

        Debug.Log($"Local config cash loaded from json: [{path}]");

        ApplyConfig(weaponConfigsList);
    }

    private void UseDefaultConfig()
    {
        ApplyConfig(defaultConfig);
    }

    private void ApplyConfig(WeaponConfigsList config)
    {
        foreach (var weapon in config.Weapons)
        {
            Debug.Log($"Weapon '{weapon.Name}' with damage {weapon.Damage} and cooldown {weapon.Cooldown}");
        }
    }
}
