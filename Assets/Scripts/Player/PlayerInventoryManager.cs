using System.Collections.Generic;
using UnityEngine;


// 건틀릿 / 로브처럼 강화 레벨이 필요한 장비 데이터
[System.Serializable]
public class EquipmentInventoryData
{
    public string itemId;
    public int upgradeLevel;

    public EquipmentInventoryData(string id)
    {
        itemId = id;
        upgradeLevel = 0;
    }
}


// 포션 등 수량이 필요한 아이템 데이터
[System.Serializable]
public class ItemInventoryData
{
    public string itemId;
    public int quantity;

    public ItemInventoryData(string id, int amount)
    {
        itemId = id;
        quantity = amount;
    }
}


public class PlayerInventoryManager : MonoBehaviour
{
    private const string DefaultGauntletId = "Fire Gauntlet";
    private const string SaveKey = "DragonBane.Inventory.v1";
    private const int MaxPlayerLevel = 10;
    private const int FirstLevelExperience = 200;
    private const int ExperienceIncreasePerLevel = 50;
    private const int DamagePerLevel = 5;
    private const int HealthPerLevel = 20;
    public const string BlazePetId = "Blaze";
    public const string BloomPetId = "Bloom";

    public static PlayerInventoryManager Instance { get; private set; }
    public event System.Action<int> LevelChanged;


    [Header("Currency")]
    [SerializeField] private int gold = 0;
    [SerializeField] private int upgradeStone = 0;

    [Header("Progression")]
    [SerializeField] private int playerLevel = 1;
    [SerializeField] private int currentExperience;


    [Header("Owned Gauntlets")]
    [SerializeField]
    private List<EquipmentInventoryData> ownedGauntlets
        = new List<EquipmentInventoryData>();


    [Header("Owned Robes")]
    [SerializeField]
    private List<EquipmentInventoryData> ownedRobes
        = new List<EquipmentInventoryData>();


    [Header("Owned Items")]
    [SerializeField]
    private List<ItemInventoryData> ownedItems
        = new List<ItemInventoryData>();


    [Header("Owned Pets")]
    [SerializeField]
    private List<string> ownedPetIds
        = new List<string>();


    [Header("Equipped")]
    [SerializeField]
    private ElementType equippedGauntlet = ElementType.Fire;

    [SerializeField] private string equippedGauntletId = DefaultGauntletId;

    [SerializeField]
    private string equippedRobeId = "";

    [SerializeField]
    private bool equippedRobeHasElement = false;

    [SerializeField]
    private ElementType equippedRobeElement = ElementType.Fire;

    [SerializeField]
    private StoreItemData equippedRobeData;

    [SerializeField] private int equippedRobeBaseHealthBonus;

    [SerializeField]
    private string equippedPetId = "";


    [Header("Consumable Items")]
    [SerializeField] private int healthPotion = 0;


    // =========================
    // 외부 데이터 확인용
    // =========================

    public int Gold => gold;
    public int UpgradeStone => upgradeStone;
    public int HealthPotion => healthPotion;
    public int PlayerLevel => playerLevel;
    public int CurrentExperience => currentExperience;
    public int LevelDamageBonus => (playerLevel - 1) * DamagePerLevel;
    public int LevelHealthBonus => (playerLevel - 1) * HealthPerLevel;
    public int ExperienceToNextLevel => playerLevel >= MaxPlayerLevel
        ? 0
        : FirstLevelExperience + (playerLevel - 1) * ExperienceIncreasePerLevel;

    public ElementType EquippedGauntlet => equippedGauntlet;
    public string EquippedGauntletId => equippedGauntletId;
    public string EquippedRobeId => equippedRobeId;
    public string EquippedPetId => equippedPetId;


    // 기존 EquipmentInventoryUI와 호환하기 위한 ID 목록
    public List<string> OwnedGauntletIds
    {
        get
        {
            return ownedGauntlets.ConvertAll(
                item => item.itemId
            );
        }
    }

    public List<string> OwnedRobeIds
    {
        get
        {
            return ownedRobes.ConvertAll(
                item => item.itemId
            );
        }
    }

    public List<string> OwnedItemIds
    {
        get
        {
            return ownedItems.ConvertAll(
                item => item.itemId
            );
        }
    }

    public List<string> OwnedPetIds => ownedPetIds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        Instance = null;
    }

    [System.Serializable]
    private class InventorySaveData
    {
        public int gold;
        public int upgradeStone;
        public int playerLevel;
        public int currentExperience;
        public List<EquipmentInventoryData> ownedGauntlets;
        public List<EquipmentInventoryData> ownedRobes;
        public List<ItemInventoryData> ownedItems;
        public List<string> ownedPetIds;
        public ElementType equippedGauntlet;
        public string equippedGauntletId;
        public string equippedRobeId;
        public bool equippedRobeHasElement;
        public ElementType equippedRobeElement;
        public int equippedRobeBaseHealthBonus;
        public string equippedPetId;
        public int healthPotion;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureInventoryExists()
    {
        if (Instance == null)
            new GameObject("PlayerData").AddComponent<PlayerInventoryManager>();
    }


    private void Awake()
    {
        // PlayerInventoryManager 중복 생성 방지
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadInventory();

        // 씬이 변경되어도 플레이어 데이터 유지
        DontDestroyOnLoad(gameObject);

        // 기본 장비: 불 속성 건틀릿은 처음부터 보유한다.
        AddGauntlet(DefaultGauntletId);
    }

    private void OnApplicationQuit()
    {
        SaveInventory();
    }

    private void SaveInventory()
    {
        if (Instance != this)
            return;

        InventorySaveData data = new InventorySaveData
        {
            gold = gold,
            upgradeStone = upgradeStone,
            playerLevel = playerLevel,
            currentExperience = currentExperience,
            ownedGauntlets = ownedGauntlets,
            ownedRobes = ownedRobes,
            ownedItems = ownedItems,
            ownedPetIds = ownedPetIds,
            equippedGauntlet = equippedGauntlet,
            equippedGauntletId = equippedGauntletId,
            equippedRobeId = equippedRobeId,
            equippedRobeHasElement = equippedRobeHasElement,
            equippedRobeElement = equippedRobeElement,
            equippedRobeBaseHealthBonus = equippedRobeBaseHealthBonus,
            equippedPetId = equippedPetId,
            healthPotion = healthPotion
        };

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private void LoadInventory()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return;

        try
        {
            InventorySaveData data = JsonUtility.FromJson<InventorySaveData>(
                PlayerPrefs.GetString(SaveKey)
            );
            if (data == null || data.ownedGauntlets == null ||
                data.ownedRobes == null || data.ownedItems == null ||
                data.ownedPetIds == null)
                throw new System.InvalidOperationException("Inventory data is incomplete.");

            gold = data.gold;
            upgradeStone = data.upgradeStone;
            playerLevel = Mathf.Clamp(data.playerLevel == 0 ? 1 : data.playerLevel,
                1, MaxPlayerLevel);
            currentExperience = playerLevel >= MaxPlayerLevel
                ? 0 : Mathf.Max(0, data.currentExperience);
            ownedGauntlets = data.ownedGauntlets;
            ownedRobes = data.ownedRobes;
            ownedItems = data.ownedItems;
            ownedPetIds = data.ownedPetIds;
            equippedGauntlet = data.equippedGauntlet;
            equippedGauntletId = string.IsNullOrEmpty(data.equippedGauntletId)
                ? DefaultGauntletId : data.equippedGauntletId;
            equippedRobeId = data.equippedRobeId ?? "";
            equippedRobeHasElement = data.equippedRobeHasElement;
            equippedRobeElement = data.equippedRobeElement;
            equippedRobeBaseHealthBonus = data.equippedRobeBaseHealthBonus;
            equippedRobeData = null;
            equippedPetId = data.equippedPetId ?? "";
            healthPotion = data.healthPotion;
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning($"Inventory save could not be loaded: {exception.Message}");
        }
    }


    // =========================
    // Gauntlet
    // =========================

    // 건틀릿 보유 여부 확인
    public bool HasGauntlet(string itemId)
    {
        return ownedGauntlets.Exists(
            item => item.itemId == itemId
        );
    }


    // 건틀릿 추가
    public void AddGauntlet(string itemId)
    {
        if (HasGauntlet(itemId))
            return;

        ownedGauntlets.Add(
            new EquipmentInventoryData(itemId)
        );
        SaveInventory();
    }


    // 건틀릿 강화 레벨 확인
    public int GetGauntletUpgradeLevel(string itemId)
    {
        EquipmentInventoryData data =
            ownedGauntlets.Find(
                item => item.itemId == itemId
            );

        return data != null
            ? data.upgradeLevel
            : 0;
    }


    // =========================
    // Robe
    // =========================

    // 로브 보유 여부 확인
    public bool HasRobe(string itemId)
    {
        return ownedRobes.Exists(
            item => item.itemId == itemId
        );
    }


    // 로브 추가
    public void AddRobe(string itemId)
    {
        if (HasRobe(itemId))
            return;

        ownedRobes.Add(
            new EquipmentInventoryData(itemId)
        );
        SaveInventory();
    }


    // 로브 강화 레벨 확인
    public int GetRobeUpgradeLevel(string itemId)
    {
        EquipmentInventoryData data =
            ownedRobes.Find(
                item => item.itemId == itemId
            );

        return data != null
            ? data.upgradeLevel
            : 0;
    }

    // 로브 강화
    public bool UpgradeRobe(string itemId)
    {
        EquipmentInventoryData data =
            ownedRobes.Find(
                item => item.itemId == itemId
            );

        if (data == null)
            return false;

        // 최대 +17
        if (data.upgradeLevel >= 17)
            return false;

        data.upgradeLevel++;

        SaveInventory();

        return true;
    }

    // 로브의 최종 최대 체력 증가량
    public int GetRobeHealthBonus(StoreItemData itemData)
    {
        if (itemData == null)
            return 0;

        int level =
            GetRobeUpgradeLevel(
                itemData.ItemId
            );

        float finalHealthBonus =
            itemData.HealthBonus *
            (1f + level * 0.2f);

        return Mathf.RoundToInt(finalHealthBonus);
    }

    public int GetEquippedRobeHealthBonus()
    {
        if (string.IsNullOrEmpty(equippedRobeId))
            return 0;

        int baseBonus = equippedRobeData != null
            ? equippedRobeData.HealthBonus
            : equippedRobeBaseHealthBonus;
        return Mathf.RoundToInt(baseBonus *
            (1f + GetRobeUpgradeLevel(equippedRobeId) * 0.2f));
    }


    // =========================
    // Item
    // =========================

    // 일반 아이템 보유 여부 확인
    public bool HasItem(string itemId)
    {
        return ownedItems.Exists(
            item => item.itemId == itemId
        );
    }


    // 일반 아이템 추가
    public void AddItem(string itemId, int amount = 1)
    {
        ItemInventoryData item =
            ownedItems.Find(
                data => data.itemId == itemId
            );

        // 이미 가지고 있으면 수량 증가
        if (item != null)
        {
            item.quantity += amount;
        }
        else
        {
            // 처음 얻은 아이템이면 새로 추가
            ownedItems.Add(
                new ItemInventoryData(itemId, amount)
            );
        }
        SaveInventory();
    }


    // 아이템 수량 확인
    public int GetItemQuantity(string itemId)
    {
        ItemInventoryData item =
            ownedItems.Find(
                data => data.itemId == itemId
            );

        return item != null
            ? item.quantity
            : 0;
    }

    public bool UseItem(string itemId)
    {
        ItemInventoryData item =
            ownedItems.Find(
                data => data.itemId == itemId
            );

        if (item == null || item.quantity <= 0)
            return false;

        item.quantity--;

        SaveInventory();

        return true;
    }


    // =========================
    // Pet
    // =========================

    // 펫 보유 여부 확인
    public bool HasPet(string itemId)
    {
        return ownedPetIds.Contains(itemId);
    }


    // 펫 추가
    public void AddPet(string itemId)
    {
        if (!ownedPetIds.Contains(itemId))
        {
            ownedPetIds.Add(itemId);
            SaveInventory();
        }
    }


    // =========================
    // Currency
    // =========================

    public int AddExperience(int amount)
    {
        if (amount <= 0 || playerLevel >= MaxPlayerLevel)
            return 0;

        int remainingCapacity = -currentExperience;
        for (int level = playerLevel; level < MaxPlayerLevel; level++)
            remainingCapacity += FirstLevelExperience +
                (level - 1) * ExperienceIncreasePerLevel;

        int creditedAmount = Mathf.Min(amount, Mathf.Max(0, remainingCapacity));

        int previousLevel = playerLevel;
        currentExperience += creditedAmount;

        while (playerLevel < MaxPlayerLevel &&
            currentExperience >= ExperienceToNextLevel)
        {
            currentExperience -= ExperienceToNextLevel;
            playerLevel++;
        }

        if (playerLevel >= MaxPlayerLevel)
            currentExperience = 0;

        SaveInventory();

        if (playerLevel != previousLevel)
            LevelChanged?.Invoke(playerLevel);

        return creditedAmount;
    }

    // 골드가 충분한지 확인
    public bool HasEnoughGold(int amount)
    {
        return gold >= amount;
    }

    public void AddGold(int amount)
    {
        gold += Mathf.Max(0, amount);
        SaveInventory();
    }


    // 골드 사용
    public bool SpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;
        SaveInventory();
        return true;
    }

    // 건틀릿 장착
    public void EquipGauntlet(
        string itemId,
        ElementType elementType)
    {
        // 보유하지 않은 건틀릿은 장착 불가
        if (!HasGauntlet(itemId))
            return;

        equippedGauntlet = elementType;
        equippedGauntletId = itemId;
        SaveInventory();
    }


    // 로브 장착
    public void EquipRobe(StoreItemData robeData)
    {
        if (robeData == null ||
            robeData.ItemType != StoreItemType.Robe)
            return;

        // 보유하지 않은 로브는 장착 불가
        if (!HasRobe(robeData.ItemId))
            return;

        equippedRobeId = robeData.ItemId;
        equippedRobeHasElement = robeData.HasElement;
        equippedRobeElement = robeData.ElementType;
        equippedRobeData = robeData;
        equippedRobeBaseHealthBonus = robeData.HealthBonus;
        SaveInventory();
    }

    public bool TryGetEquippedRobeElement(
        out ElementType robeElement)
    {
        robeElement = equippedRobeElement;

        return !string.IsNullOrEmpty(equippedRobeId) &&
               equippedRobeHasElement;
    }

    public void EquipPet(string itemId)
    {
        if (!HasPet(itemId))
            return;

        equippedPetId = itemId;
        SaveInventory();
    }

    public bool IsPetEquipped(string itemId)
    {
        return equippedPetId == itemId && HasPet(itemId);
    }

    // 강화에 필요한 강화석이 충분한지 확인
    public bool HasEnoughUpgradeStone(int amount)
    {
        return upgradeStone >= amount;
    }

    public void AddUpgradeStone(int amount)
    {
        upgradeStone += Mathf.Max(0, amount);
        SaveInventory();
    }


    // 강화석 사용
    public bool SpendUpgradeStone(int amount)
    {
        if (upgradeStone < amount)
            return false;

        upgradeStone -= amount;
        SaveInventory();
        return true;
    }
    public bool UpgradeGauntlet(string itemId)
    {
        EquipmentInventoryData data =
            ownedGauntlets.Find(
                item => item.itemId == itemId
            );

        if (data == null)
            return false;

        // 강화 레벨 최대 +17
        if (data.upgradeLevel >= 17)
            return false;

        data.upgradeLevel++;

        SaveInventory();

        return true;
    }

    public int GetGauntletDamage(StoreItemData itemData)
    {
        if (itemData == null)
            return 0;

        int level =
            GetGauntletUpgradeLevel(
                itemData.ItemId
            );

        float finalDamage =
            itemData.Damage *
            (1f + level * 0.2f);

        return Mathf.RoundToInt(finalDamage);
    }
}
