using System;
using UnityEngine;

public class TownBehaviour : MonoBehaviour
{
    private GlobalConfig _config = new GlobalConfig()
    {

    };

    private Town _town = new Town()
    {
        farms = 1,
        workers = 1,
    };

    public string preview;

    public void Start()
    {
        InvokeRepeating(nameof(Tick), 0f, 1f);
    }

    void Tick()
    {
        _town.Tick(_config);
        preview = JsonUtility.ToJson(_town);
    }
}
