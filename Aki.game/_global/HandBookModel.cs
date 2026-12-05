using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;

[Model(0)]
public class HandBookModel : ModelBase
{
	private readonly Dictionary<EHandBookTabType, List<HandBookEntry>> HandBookActiveStateMap;

	private List<EHandBookTabType> HandBookRedDotList;

	private readonly Dictionary<int, AnimalHandBook> AnimalConfigMap;

	public int CurrentSelectMonsterHandBookId;

	public int CurrentSelectWeaponHandBookId;

	public Dictionary<int, bool> RoleOpenTimeLockMap;

	public Dictionary<int, bool> WeaponOpenTimeLockMap;

	private static HandBookModel? _Instance;

	public static HandBookModel Instance => _Instance;

	public HandBookModel()
	{
		HandBookActiveStateMap = new Dictionary<EHandBookTabType, List<HandBookEntry>>();
		HandBookRedDotList = new List<EHandBookTabType>();
		AnimalConfigMap = new Dictionary<int, AnimalHandBook>();
		RoleOpenTimeLockMap = new Dictionary<int, bool>();
		WeaponOpenTimeLockMap = new Dictionary<int, bool>();
	}

	public void UpdateHandBookActiveStateMap(IllustratedType type, IllustratedEntry entry)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		EHandBookTabType clientHandBookType = GetClientHandBookType(type, entry.PhotographSubType);
		int id = entry.Id;
		DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(entry.CreateTime * TimeUtil.Instance.InverseMillisecond).LocalDateTime;
		string createTime = TimeUtil.Instance.DateFormat4(localDateTime);
		bool isRead = entry.IsRead;
		int num = entry.Num;
		HandBookEntry handBookEntry = new HandBookEntry(id, createTime, num, isRead, entry.CreateTime);
		if (!HandBookActiveStateMap.TryGetValue(clientHandBookType, out List<HandBookEntry> value))
		{
			List<HandBookEntry> list = new List<HandBookEntry>();
			list.Add(handBookEntry);
			HandBookActiveStateMap[clientHandBookType] = list;
		}
		else
		{
			int count = value.Count;
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				HandBookEntry handBookEntry2 = value[i];
				if (handBookEntry2.Id == handBookEntry.Id)
				{
					handBookEntry2.CreateTime = handBookEntry.CreateTime;
					handBookEntry2.CreateTimeStampSecond = handBookEntry.CreateTimeStampSecond;
					handBookEntry2.IsRead = handBookEntry.IsRead;
					handBookEntry2.Num = handBookEntry.Num;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				value.Add(handBookEntry);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnHandBookDataUpdate, clientHandBookType, entry.Id);
	}

	public void ClearHandBookActiveStateMap()
	{
		HandBookActiveStateMap.Clear();
	}

	public void InitHandBookActiveStateMap(IllustratedType type, IllustratedEntry[] entryList)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		List<HandBookEntry> clientHandBookEntryList = GetClientHandBookEntryList(entryList);
		List<HandBookEntry> list = new List<HandBookEntry>();
		int count = clientHandBookEntryList.Count;
		if ((int)type != 7)
		{
			EHandBookTabType clientHandBookType = GetClientHandBookType(type);
			for (int i = 0; i < count; i++)
			{
				HandBookEntry item = clientHandBookEntryList[i];
				list.Add(item);
			}
			HandBookActiveStateMap[clientHandBookType] = list;
		}
		else
		{
			InitHandBookActiveStateMapQuestType();
			for (int j = 0; j < count; j++)
			{
				HandBookEntry item2 = clientHandBookEntryList[j];
				EHandBookTabType clientHandBookType2 = GetClientHandBookType(type, entryList[j].PhotographSubType);
				HandBookActiveStateMap[clientHandBookType2].Add(item2);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnHandBookDataInit);
	}

	private void InitHandBookActiveStateMapQuestType()
	{
		HandBookActiveStateMap[EHandBookTabType.MainQuest] = new List<HandBookEntry>();
		HandBookActiveStateMap[EHandBookTabType.RoleQuest] = new List<HandBookEntry>();
		HandBookActiveStateMap[EHandBookTabType.Quest] = new List<HandBookEntry>();
	}

	public void InitHandBookRedDotList(IReadOnlyList<IllustratedType> typeList)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		HandBookRedDotList = new List<EHandBookTabType>();
		int count = typeList.Count;
		for (int i = 0; i < count; i++)
		{
			EHandBookTabType clientHandBookType = GetClientHandBookType(typeList[i]);
			if (clientHandBookType == EHandBookTabType.Item)
			{
				IReadOnlyList<ItemHandBookType> itemHandBookTypeConfigList = HandBookConfig.Instance.GetItemHandBookTypeConfigList();
				int count2 = itemHandBookTypeConfigList.Count;
				for (int j = 0; j < count2; j++)
				{
					ItemHandBookType val = itemHandBookTypeConfigList[j];
					EventSystem.Instance.Emit(EEventName.OnItemReadRedDotUpdate, val.Id);
				}
			}
			HandBookRedDotList.Add(clientHandBookType);
		}
		EventSystem.Instance.Emit(EEventName.OnHandBookRedDotUpdate);
	}

	public void UpdateRedDot(EHandBookTabType type, int id)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (!HandBookActiveStateMap.TryGetValue(type, out List<HandBookEntry> value))
		{
			return;
		}
		int count = value.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookEntry handBookEntry = value[i];
			if (handBookEntry.Id == id)
			{
				handBookEntry.IsRead = true;
				EventSystem.Instance.Emit(EEventName.OnHandBookRead, type, handBookEntry.Id);
				EventSystem.Instance.Emit(EEventName.OnPhantomReadRedDotUpdate);
				if (type == EHandBookTabType.Item)
				{
					Nullable itemHandBookConfigById = HandBookConfig.Instance.GetItemHandBookConfigById(id);
					EventSystem instance = EventSystem.Instance;
					ItemHandBook value2 = itemHandBookConfigById.Value;
					instance.Emit(EEventName.OnItemReadRedDotUpdate, value2.Type);
				}
				break;
			}
		}
	}

	public bool IsShowRedDot(EHandBookTabType type)
	{
		int count = HandBookRedDotList.Count;
		for (int i = 0; i < count; i++)
		{
			if (type == HandBookRedDotList[i])
			{
				return true;
			}
		}
		return false;
	}

	public int GetCollectCount(EHandBookTabType type)
	{
		if (!HandBookActiveStateMap.TryGetValue(type, out List<HandBookEntry> value))
		{
			return 0;
		}
		return value.Count;
	}

	public List<HandBookEntry> GetClientHandBookEntryList(IllustratedEntry[] entryList)
	{
		List<HandBookEntry> list = new List<HandBookEntry>();
		int num = entryList.Length;
		for (int i = 0; i < num; i++)
		{
			IllustratedEntry val = entryList[i];
			int id = val.Id;
			DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(val.CreateTime * TimeUtil.Instance.InverseMillisecond).LocalDateTime;
			string createTime = TimeUtil.Instance.DateFormat4(localDateTime);
			bool isRead = val.IsRead;
			int num2 = val.Num;
			HandBookEntry item = new HandBookEntry(id, createTime, num2, isRead, val.CreateTime);
			list.Add(item);
		}
		return list;
	}

	public HandBookEntry? GetHandBookInfo(EHandBookTabType type, int id)
	{
		if (!HandBookActiveStateMap.TryGetValue(type, out List<HandBookEntry> value))
		{
			return null;
		}
		int count = value.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookEntry handBookEntry = value[i];
			if (handBookEntry.Id == id)
			{
				return handBookEntry;
			}
		}
		return null;
	}

	public List<HandBookEntry>? GetHandBookInfoList(EHandBookTabType type)
	{
		if (!HandBookActiveStateMap.TryGetValue(type, out List<HandBookEntry> value))
		{
			return null;
		}
		return value;
	}

	public EHandBookTabType GetClientHandBookType(IllustratedType type, Nullable subType = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected I4, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		switch ((int)type)
		{
		case 0:
			return EHandBookTabType.Monster;
		case 1:
			return EHandBookTabType.Phantom;
		case 2:
			return EHandBookTabType.Geography;
		case 3:
			return EHandBookTabType.Weapon;
		case 4:
			return EHandBookTabType.Animal;
		case 5:
			return EHandBookTabType.Item;
		case 6:
			return EHandBookTabType.Chip;
		case 7:
		{
			if (!subType.HasValue)
			{
				return EHandBookTabType.Quest;
			}
			PhotographSubType value = subType.Value;
			return (value - 7) switch
			{
				0 => EHandBookTabType.Quest, 
				2 => EHandBookTabType.MainQuest, 
				1 => EHandBookTabType.RoleQuest, 
				_ => EHandBookTabType.Quest, 
			};
		}
		case 8:
			return EHandBookTabType.Noun;
		default:
			Log.Instance.Error((ELogModule)183, (ELogAuthor)5, "GetClientHandBookType 错误，不在目标类型内", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return EHandBookTabType.Monster;
		}
	}

	public IllustratedType GetServerHandBookType(EHandBookTabType type)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		return type switch
		{
			EHandBookTabType.Monster => (IllustratedType)0, 
			EHandBookTabType.Phantom => (IllustratedType)1, 
			EHandBookTabType.Geography => (IllustratedType)2, 
			EHandBookTabType.Weapon => (IllustratedType)3, 
			EHandBookTabType.Animal => (IllustratedType)4, 
			EHandBookTabType.Item => (IllustratedType)5, 
			EHandBookTabType.Chip => (IllustratedType)6, 
			EHandBookTabType.Quest => (IllustratedType)7, 
			EHandBookTabType.MainQuest => (IllustratedType)7, 
			EHandBookTabType.RoleQuest => (IllustratedType)7, 
			EHandBookTabType.Noun => (IllustratedType)8, 
			_ => (IllustratedType)7, 
		};
	}

	public IllustratedType[] GetServerHandBookTypeList(List<EHandBookTabType> typeList)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		int count = typeList.Count;
		IllustratedType[] array = new IllustratedType[count];
		for (int i = 0; i < count; i++)
		{
			IllustratedType serverHandBookType = GetServerHandBookType(typeList[i]);
			array[i] = (IllustratedType)(int)serverHandBookType;
		}
		return array;
	}

	public Nullable GetAnimalConfigByMeshId(int meshId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (AnimalConfigMap.Count == 0)
		{
			IReadOnlyList<AnimalHandBook> animalHandBookConfigList = HandBookConfig.Instance.GetAnimalHandBookConfigList();
			int count = animalHandBookConfigList.Count;
			for (int i = 0; i < count; i++)
			{
				AnimalHandBook value = animalHandBookConfigList[i];
				AnimalConfigMap[value.MeshId] = value;
			}
		}
		if (AnimalConfigMap.TryGetValue(meshId, out var value2))
		{
			return value2;
		}
		return null;
	}

	public int[] GetRoleHandBookCount()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		IReadOnlyList<RoleInfo>? roleList = RoleConfig.Instance.GetRoleList();
		List<RoleInfo> list = new List<RoleInfo>();
		foreach (RoleInfo item in roleList)
		{
			RoleInfo current = item;
			if (current.RoleType == 1 && !RoleModel.Instance.IsMainRole(current.Id) && GetRoleCanShowInHandBook(current.Id))
			{
				list.Add(current);
			}
		}
		foreach (RoleInfo item2 in list)
		{
			RoleInfo current2 = item2;
			if (RoleModel.Instance.GetRoleDataById(current2.Id) != null)
			{
				num++;
			}
		}
		return new int[2]
		{
			num + 1,
			list.Count + 1
		};
	}

	public int[] GetQuestCount()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		IReadOnlyList<PhotographHandBook> allPlotHandBookConfig = HandBookConfig.Instance.GetAllPlotHandBookConfig();
		foreach (PhotographHandBook item in allPlotHandBookConfig)
		{
			PhotographHandBook current = item;
			PlotType value = HandBookConfig.Instance.GetPlotTypeConfig(current.Type).Value;
			int type = value.Type;
			if (Instance.GetHandBookInfo((EHandBookTabType)type, current.Id) != null)
			{
				num++;
			}
		}
		return new int[2] { num, allPlotHandBookConfig.Count };
	}

	public int[] GetMonsterCount()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (MonsterHandBook monsterHandBookConfig in HandBookConfig.Instance.GetMonsterHandBookConfigList())
		{
			MonsterHandBook current = monsterHandBookConfig;
			if (current.IsSkin || current.OriginalFormInfoId > 0)
			{
				continue;
			}
			if (current.DefaultUnlock)
			{
				num++;
				num2++;
				continue;
			}
			if (GetHandBookInfo(EHandBookTabType.Monster, current.Id) != null)
			{
				num++;
			}
			num2++;
		}
		return new int[2] { num, num2 };
	}

	public int[] GetAllHandBookMonsterIdList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (MonsterHandBook monsterHandBookConfig in HandBookConfig.Instance.GetMonsterHandBookConfigList())
		{
			MonsterHandBook current = monsterHandBookConfig;
			if (!current.IsSkin)
			{
				list.Add(current.Id);
			}
		}
		return list.ToArray();
	}

	public int[] GetAllHandBookWeaponIdList()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (WeaponConf item in WeaponConfig.Instance.GetWeaponForHandBook())
		{
			WeaponConf current = item;
			if (!(WeaponOpenTimeLockMap.TryGetValue(current.ItemId, out var value) & value))
			{
				list.Add(current.ItemId);
			}
		}
		return list.ToArray();
	}

	public int[] GetAllHandBookWeaponSkinIdList()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (WeaponSkin item in WeaponConfig.Instance.GetWeaponSkinForHandBook())
		{
			WeaponSkin current = item;
			if (!(WeaponOpenTimeLockMap.TryGetValue(current.Id, out var value) & value))
			{
				list.Add(current.Id);
			}
		}
		return list.ToArray();
	}

	public void RefreshRoleHandBookOpenTime(RoleIllustratedInfo[] dataList)
	{
		foreach (RoleIllustratedInfo val in dataList)
		{
			RoleOpenTimeLockMap[val.RoleId] = (double)MathUtils.Instance.LongToNumber(val.UnlockTime) > TimeUtil.Instance.GetServerTime();
		}
	}

	public bool GetRoleCanShowInHandBook(int roleId)
	{
		if (RoleOpenTimeLockMap.TryGetValue(roleId, out var value))
		{
			return !value;
		}
		return true;
	}

	public void RefreshWeaponHandBookOpenTime(WeaponIllustratedInfo[] dataList)
	{
		foreach (WeaponIllustratedInfo val in dataList)
		{
			WeaponOpenTimeLockMap[val.WeaponId] = (double)MathUtils.Instance.LongToNumber(val.UnlockTime) > TimeUtil.Instance.GetServerTime();
		}
	}

	public static HandBookModel GetOrCreateInstance()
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
		_Instance = new HandBookModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HandBookModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
