using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int version = 1;
    public long unixTimeUtc;

    public PlayerSave player = new PlayerSave();
    public InventorySave inventory = new InventorySave();
    public UpgradesSave upgrades = new UpgradesSave();
    public AreasSave areas = new AreasSave();
}

[Serializable]
public class PlayerSave
{
    public double money;
    public double lifetimeEarned; // opsiyonel ama faydalý
}

[Serializable]
public class InventorySave
{
    public int capacity;
    public List<ItemStackSave> items = new List<ItemStackSave>();
}

[Serializable]
public class ItemStackSave
{
    public string itemId;
    public int amount;
}

[Serializable]
public class UpgradesSave
{
    public int productionLevel;
    public int capacityLevel;
    // ileride: truck speed, click power vs.
}

[Serializable]
public class AreasSave
{
    public List<string> unlockedAreaIds = new List<string>();
    public string currentAreaId;
}
