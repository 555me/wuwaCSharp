using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

[Model(0)]
public class NewFlagModel : ModelBase
{
	private readonly Dictionary<ELocalStoragePlayerKey, HashSet<int>> NewFlagMap = new Dictionary<ELocalStoragePlayerKey, HashSet<int>>();

	private readonly List<int> TempArray = new List<int>();

	private readonly Dictionary<ELocalStoragePlayerKey, bool> FlagDirtyMap = new Dictionary<ELocalStoragePlayerKey, bool>();

	private List<ELocalStoragePlayerKey> NewFlagLocalStoragePlayerKeyList = new List<ELocalStoragePlayerKey>
	{
		ELocalStoragePlayerKey.ComposeLevelKey,
		ELocalStoragePlayerKey.CookerLevelKey,
		ELocalStoragePlayerKey.ForgingLevelKey,
		ELocalStoragePlayerKey.FlySkinRedDot,
		ELocalStoragePlayerKey.InventoryAttributeItem,
		ELocalStoragePlayerKey.InventoryCommonItem,
		ELocalStoragePlayerKey.InventoryAttributeItemRedDot,
		ELocalStoragePlayerKey.InventoryCommonItemRedDot,
		ELocalStoragePlayerKey.MoonChasingShopItemUnlock,
		ELocalStoragePlayerKey.MoonChasingShopItemChecked,
		ELocalStoragePlayerKey.MoonChasingRoleUnlock,
		ELocalStoragePlayerKey.MoonChasingQuestUnlock,
		ELocalStoragePlayerKey.PersonalDataItem,
		ELocalStoragePlayerKey.RoleDataItem,
		ELocalStoragePlayerKey.RouletteAssemblyItemRedDot,
		ELocalStoragePlayerKey.VisionSkin,
		ELocalStoragePlayerKey.WeaponSkinRedDot,
		ELocalStoragePlayerKey.RoleSkinRedDot,
		ELocalStoragePlayerKey.DockyardListItemRead,
		ELocalStoragePlayerKey.PayShopTabItemChecked,
		ELocalStoragePlayerKey.RoguelikeShopItemChecked,
		ELocalStoragePlayerKey.FishingHandBookItemRecord,
		ELocalStoragePlayerKey.FishingShipSkinRecord,
		ELocalStoragePlayerKey.CalabashSkinRedDot,
		ELocalStoragePlayerKey.RouletteVehicleIntegrationNew
	};

	private readonly Dictionary<ELocalStoragePlayerKey, EClientStorageSystemIdType> localToServerStorageKey = new Dictionary<ELocalStoragePlayerKey, EClientStorageSystemIdType>
	{
		{
			ELocalStoragePlayerKey.CalabashSkinRedDot,
			(EClientStorageSystemIdType)8
		},
		{
			ELocalStoragePlayerKey.FlySkinRedDot,
			(EClientStorageSystemIdType)7
		},
		{
			ELocalStoragePlayerKey.VisionSkin,
			(EClientStorageSystemIdType)2
		},
		{
			ELocalStoragePlayerKey.RoleSkinRedDot,
			(EClientStorageSystemIdType)12
		},
		{
			ELocalStoragePlayerKey.WeaponSkinRedDot,
			(EClientStorageSystemIdType)6
		}
	};

	private static NewFlagModel? _Instance;

	public static NewFlagModel Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)LoadNewFlagConfig);
		EventSystem.Instance.Add(EEventName.LogOut, (Action)ClearNewFlag);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnGetPlayerBasicInfo, (Action)LoadNewFlagConfig);
		EventSystem.Instance.Remove(EEventName.LogOut, (Action)ClearNewFlag);
	}

	public void LoadNewFlagConfig()
	{
		foreach (ELocalStoragePlayerKey newFlagLocalStoragePlayerKey in NewFlagLocalStoragePlayerKeyList)
		{
			List<int> player = LocalStorage.GetPlayer<List<int>>(newFlagLocalStoragePlayerKey);
			HashSet<int> value = ((player != null) ? new HashSet<int>(player) : new HashSet<int>());
			NewFlagMap[newFlagLocalStoragePlayerKey] = value;
			FlagDirtyMap[newFlagLocalStoragePlayerKey] = false;
		}
		EventSystem.Instance.Emit(EEventName.OnLoadedNewFlagConfig);
	}

	public void ClearNewFlag()
	{
		NewFlagMap.Clear();
		TempArray.Clear();
		FlagDirtyMap.Clear();
	}

	public bool SaveNewFlagConfig(ELocalStoragePlayerKey key)
	{
		if (!NewFlagMap.TryGetValue(key, out HashSet<int> value))
		{
			return false;
		}
		if (localToServerStorageKey.TryGetValue(key, out var _))
		{
			return true;
		}
		if (!FlagDirtyMap.TryGetValue(key, out var value3) || !value3)
		{
			return false;
		}
		TempArray.Clear();
		TempArray.AddRange(value);
		FlagDirtyMap[key] = false;
		return LocalStorage.SetPlayer(key, TempArray);
	}

	public bool AddNewFlag(ELocalStoragePlayerKey key, int value)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!NewFlagMap.TryGetValue(key, out HashSet<int> value2))
		{
			return false;
		}
		if (localToServerStorageKey.TryGetValue(key, out var value3))
		{
			(ServerStorageModel.Instance.Get(value3) as ServerStorageSet).Add(value);
		}
		else
		{
			value2.Add(value);
			FlagDirtyMap[key] = true;
		}
		return true;
	}

	public bool RemoveNewFlag(ELocalStoragePlayerKey key, int value)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!NewFlagMap.TryGetValue(key, out HashSet<int> value2))
		{
			return false;
		}
		if (localToServerStorageKey.TryGetValue(key, out var value3))
		{
			(ServerStorageModel.Instance.Get(value3) as ServerStorageSet).Remove(value);
			return true;
		}
		bool flag = value2.Remove(value);
		bool flag2 = FlagDirtyMap[key];
		FlagDirtyMap[key] = flag | flag2;
		return flag;
	}

	public bool HasNewFlag(ELocalStoragePlayerKey key, int value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (localToServerStorageKey.TryGetValue(key, out var value2))
		{
			return (ServerStorageModel.Instance.Get(value2) as ServerStorageSet).Has(value);
		}
		if (!NewFlagMap.TryGetValue(key, out HashSet<int> value3))
		{
			return false;
		}
		return value3.Contains(value);
	}

	[Obsolete("该接口仅为条件检测使用，之后条件检测修改获取数据方式后，该接口废除，不让外部获取")]
	public HashSet<int>? GetNewFlagSet(ELocalStoragePlayerKey key)
	{
		NewFlagMap.TryGetValue(key, out HashSet<int> value);
		return value;
	}

	public static NewFlagModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new NewFlagModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NewFlagModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
