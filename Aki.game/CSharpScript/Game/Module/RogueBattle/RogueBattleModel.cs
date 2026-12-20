using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.Module.RogueBattle;

[Model(0)]
public class RogueBattleModel : ModelBase
{
	public Dictionary<RogueResDataType, Dictionary<int, RogueResGainData>> TotalGainDataMap = new Dictionary<RogueResDataType, Dictionary<int, RogueResGainData>>();

	public Dictionary<int, RogueResGainData> GainDataMap = new Dictionary<int, RogueResGainData>();

	public Dictionary<int, ElementUnit> ElementMap = new Dictionary<int, ElementUnit>();

	public Dictionary<int, RoleBondInfo> RoleFetterMap = new Dictionary<int, RoleBondInfo>();

	public Dictionary<int, List<int>> BondAllRoleMap = new Dictionary<int, List<int>>();

	public List<RogueResFormation> FormationData = new List<RogueResFormation>();

	public EDescModel DescMode;

	public RogueResGainData? SelectGainData;

	public int CurrentBindId;

	public string CurrentRoomTypeId = string.Empty;

	public int CurrentRoomId;

	public int CurrentMapSummaryBond;

	public bool IsMapSummaryBondJumping;

	public int MaxRoleStar;

	public List<int> SummaryRoleList = new List<int>();

	private readonly StateRef CurrentRoomMusicStateInternal = new StateRef("game_rogue_room_type", "none");

	private readonly Dictionary<int, RogueResOption> OptionMap = new Dictionary<int, RogueResOption>();

	private static RogueBattleModel? _Instance;

	public string CurrentRoomMusicState
	{
		get
		{
			return CurrentRoomMusicStateInternal.State;
		}
		set
		{
			CurrentRoomMusicStateInternal.State = value ?? "none";
		}
	}

	public static RogueBattleModel Instance => _Instance;

	public void ChangeDescMode()
	{
		DescMode = ((DescMode == EDescModel.SIMPLE) ? EDescModel.DETAIL : EDescModel.SIMPLE);
		EventSystem.Instance.Emit(EEventName.RogueBattleDescModeChange);
	}

	public RogueResOption? GetOptionDataById(int index)
	{
		if (!OptionMap.TryGetValue(index, out RogueResOption value))
		{
			return null;
		}
		return value;
	}

	public void SetOptionData(int bindId, RogueResOption data)
	{
		OptionMap[bindId] = data;
	}

	public RogueResFormation? GetFormationDataByIndex(int index)
	{
		if (index < 0 || index >= FormationData.Count)
		{
			return null;
		}
		return FormationData[index];
	}

	public void UpdateFormationData(int index, RogueResFormation data)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (index < 0)
		{
			return;
		}
		if (index < FormationData.Count)
		{
			FormationData[index] = data;
			return;
		}
		while (FormationData.Count < index)
		{
			FormationData.Add(new RogueResFormation());
		}
		FormationData.Add(data);
	}

	public RogueResGainData? GetPhantomData()
	{
		if (!TotalGainDataMap.ContainsKey((RogueResDataType)3))
		{
			return null;
		}
		using (Dictionary<int, RogueResGainData>.ValueCollection.Enumerator enumerator = TotalGainDataMap[(RogueResDataType)3].Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return null;
	}

	public List<RogueResGainData> GetTokenData()
	{
		List<RogueResGainData> list = new List<RogueResGainData>();
		if (!TotalGainDataMap.ContainsKey((RogueResDataType)1))
		{
			return list;
		}
		foreach (RogueResGainData value in TotalGainDataMap[(RogueResDataType)1].Values)
		{
			list.Add(value);
		}
		return list;
	}

	public RogueResRole? GetRoleInfoById(int id)
	{
		if (!TotalGainDataMap.TryGetValue((RogueResDataType)4, out Dictionary<int, RogueResGainData> value))
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "没有角色数据", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (value.TryGetValue(id, out var value2))
		{
			return value2.RogueResRole;
		}
		return null;
	}

	public int GetIncIdByRoleId(int roleId)
	{
		if (!TotalGainDataMap.TryGetValue((RogueResDataType)4, out Dictionary<int, RogueResGainData> value))
		{
			return 0;
		}
		foreach (KeyValuePair<int, RogueResGainData> item in value)
		{
			RogueResRole rogueResRole = item.Value.RogueResRole;
			if (rogueResRole != null && rogueResRole.RoleIdOrTrialRoleId == roleId)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public List<RoleDataBase> GetRoleList()
	{
		if (!TotalGainDataMap.TryGetValue((RogueResDataType)4, out Dictionary<int, RogueResGainData> value))
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "没有角色数据", default(ReadOnlySpan<(string, object)>));
			return new List<RoleDataBase>();
		}
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (RogueResGainData value2 in value.Values)
		{
			int roleIdOrTrialRoleId = value2.RogueResRole.RoleIdOrTrialRoleId;
			RoleDataBase roleDataBase = ((roleIdOrTrialRoleId <= 100000) ? ((RoleDataBase)new RogueBattleRoleData(roleIdOrTrialRoleId)) : ((RoleDataBase)new RoleRobotData(roleIdOrTrialRoleId)));
			roleDataBase.GetLevelData().SetLevel(MapRogueModel.Instance.GetRogueRoleLevel());
			list.Add(roleDataBase);
		}
		return list;
	}

	public bool IsRoleGot(int roleId)
	{
		if (!TotalGainDataMap.TryGetValue((RogueResDataType)4, out Dictionary<int, RogueResGainData> value))
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)35, "没有角色数据", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		foreach (RogueResGainData value2 in value.Values)
		{
			if (value2.RogueResRole.RoleIdOrTrialRoleId == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public RoleBondInfo GetRoleBondDataById(int id)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		if (!RoleFetterMap.ContainsKey(id))
		{
			Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(id);
			int? num;
			if (!rogueResBond.HasValue)
			{
				num = null;
			}
			else
			{
				RogueResBond valueOrDefault = rogueResBond.GetValueOrDefault();
				num = valueOrDefault.GetStarMap(1);
			}
			int? num2 = num;
			int valueOrDefault2 = num2.GetValueOrDefault();
			return new RoleBondInfo
			{
				ConfigId = id,
				CurStar = 0,
				TargetStar = valueOrDefault2,
				Level = 0
			};
		}
		return RoleFetterMap[id];
	}

	public RoleBondInfo GetRoleBondPreviewDataById(int bondId, int upStar = 0, int? designatedLv = null, int? designatedStar = null)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(bondId);
		RoleBondInfo val = null;
		if (RoleFetterMap.ContainsKey(bondId))
		{
			val = RoleFetterMap[bondId];
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RogueResBond value;
		if (designatedLv.HasValue && designatedStar.HasValue)
		{
			num = designatedLv.Value;
			num2 = designatedStar.Value + upStar;
			int num4 = num + 1;
			if (num4 > MaxRoleStar)
			{
				num4 = MaxRoleStar;
			}
			value = rogueResBond.Value;
			num3 = value.GetStarMap(num4).Value;
		}
		else if (val != null)
		{
			num = val.Level;
			num2 = val.CurStar + upStar;
			num3 = val.TargetStar;
		}
		else
		{
			num2 = upStar;
			value = rogueResBond.Value;
			num3 = value.GetStarMap(1).Value;
		}
		while (num2 >= num3)
		{
			num = Math.Min(num + 1, MaxRoleStar);
			int num5 = num + 1;
			if (num5 > MaxRoleStar)
			{
				num5 = MaxRoleStar;
			}
			value = rogueResBond.Value;
			num3 = value.GetStarMap(num5).Value;
			if (num == MaxRoleStar)
			{
				break;
			}
		}
		return new RoleBondInfo
		{
			ConfigId = bondId,
			CurStar = num2,
			TargetStar = num3,
			Level = num
		};
	}

	public int GetBondRoleCount(int bondId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RogueResBondRole> allRogueResBondRole = RogueBattleConfig.Instance.GetAllRogueResBondRole();
		if (allRogueResBondRole == null)
		{
			return 0;
		}
		int num = 0;
		foreach (RogueResBondRole item in allRogueResBondRole)
		{
			RogueResBondRole current = item;
			bool flag = false;
			for (int i = 0; i < current.BondIdsLength; i++)
			{
				if (current.BondIds(i) == bondId)
				{
					flag = true;
					break;
				}
			}
			if (flag && (IsRoleGot(current.RoleId) || IsRoleGot(current.TrialRoleId)))
			{
				num++;
			}
		}
		return num;
	}

	public int GetLinkIdByRoleList(List<RoleDataBase> roleDataList)
	{
		List<int> list = new List<int>();
		foreach (RoleDataBase roleData in roleDataList)
		{
			list.Add(roleData.GetRoleId());
		}
		return GetLinkIdByRoleIdList(list);
	}

	public int GetLinkIdByRoleIdList(List<int> roleIdList)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int roleId in roleIdList)
		{
			Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(roleId);
			if (!rogueResBondRole.HasValue)
			{
				continue;
			}
			int num = 0;
			while (true)
			{
				int num2 = num;
				RogueResBondRole value = rogueResBondRole.Value;
				if (num2 >= value.BondIdsLength)
				{
					break;
				}
				value = rogueResBondRole.Value;
				int num3 = value.BondIds(num);
				hashSet.Add(num3);
				int num4 = 0;
				if (dictionary.ContainsKey(num3))
				{
					num4 = dictionary[num3];
				}
				dictionary[num3] = num4 + 1;
				num++;
			}
		}
		foreach (int item in hashSet)
		{
			RoleBondInfo roleBondDataById = GetRoleBondDataById(item);
			RogueResBond value2 = RogueBattleConfig.Instance.GetRogueResBond(item).Value;
			int num5 = value2.LinkRule(0);
			if (roleBondDataById.Level >= num5)
			{
				int num6 = 0;
				if (dictionary.ContainsKey(item))
				{
					num6 = dictionary[item];
				}
				if (num6 == value2.ActLinkNum)
				{
					return item;
				}
			}
		}
		return 0;
	}

	public bool IsBondLinkCanActivate(int bondId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo roleBondDataById = GetRoleBondDataById(bondId);
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(bondId);
		if (!rogueResBond.HasValue)
		{
			return false;
		}
		int bondRoleCount = GetBondRoleCount(bondId);
		RogueResBond value = rogueResBond.Value;
		if (bondRoleCount < value.ActLinkNum)
		{
			return false;
		}
		value = rogueResBond.Value;
		int num = value.LinkRule(0);
		return roleBondDataById.Level >= num;
	}

	public bool IsAnyBondLinkCanActivate()
	{
		foreach (RoleBondInfo allOwnedRoleBondDatum in GetAllOwnedRoleBondData())
		{
			if (IsBondLinkCanActivate(allOwnedRoleBondDatum.ConfigId))
			{
				return true;
			}
		}
		return false;
	}

	public List<RoleBondInfo> GetAllOwnedRoleBondData()
	{
		List<RoleBondInfo> list = new List<RoleBondInfo>();
		foreach (RoleBondInfo value in RoleFetterMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public void UpdateOptionData(RogueResInstOptionsUpdateNotify data)
	{
		foreach (KeyValuePair<int, RogueResOption> add in data.Adds)
		{
			int key = add.Key;
			RogueResOption value = add.Value;
			SetOptionData(key, value);
		}
		foreach (int remove in data.Removes)
		{
			OptionMap.Remove(remove);
		}
		foreach (KeyValuePair<int, RogueResOption> update in data.Updates)
		{
			int key2 = update.Key;
			RogueResOption value2 = update.Value;
			SetOptionData(key2, value2);
		}
	}

	public void UpdateGainData(RogueResGainDataUpdateNotify data)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Invalid comparison between Unknown and I4
		foreach (RogueResGainData add in data.Adds)
		{
			int key = add.IncId;
			if ((int)add.RogueResDataType == 4)
			{
				key = add.RogueResRole.RoleIdOrTrialRoleId;
				SetRogueResNewRoleFlag(bNew: true);
			}
			GainDataMap[add.IncId] = add;
			if (!TotalGainDataMap.ContainsKey(add.RogueResDataType))
			{
				TotalGainDataMap[add.RogueResDataType] = new Dictionary<int, RogueResGainData>();
			}
			TotalGainDataMap[add.RogueResDataType][key] = add;
		}
		foreach (RogueResGainData update in data.Updates)
		{
			int key2 = update.IncId;
			if ((int)update.RogueResDataType == 4)
			{
				key2 = update.RogueResRole.RoleIdOrTrialRoleId;
			}
			GainDataMap[update.IncId] = update;
			if (!TotalGainDataMap.ContainsKey(update.RogueResDataType))
			{
				TotalGainDataMap[update.RogueResDataType] = new Dictionary<int, RogueResGainData>();
			}
			TotalGainDataMap[update.RogueResDataType][key2] = update;
		}
		foreach (int remove in data.Removes)
		{
			if (!GainDataMap.TryGetValue(remove, out RogueResGainData value))
			{
				continue;
			}
			GainDataMap.Remove(remove);
			if (TotalGainDataMap.TryGetValue(value.RogueResDataType, out Dictionary<int, RogueResGainData> value2))
			{
				if ((int)value.RogueResDataType == 4)
				{
					int roleIdOrTrialRoleId = value.RogueResRole.RoleIdOrTrialRoleId;
					value2.Remove(roleIdOrTrialRoleId);
				}
				else
				{
					value2.Remove(remove);
				}
			}
		}
	}

	public void UpdateElementData(RogueResElementUpdateNotify notify)
	{
		foreach (ElementUnit elementUnit in notify.ElementUnits)
		{
			ElementMap[elementUnit.ElementId] = elementUnit;
		}
	}

	public void UpdateFetterData(RogueResRoleBondUpdateNotify notify)
	{
		foreach (RoleBondInfo roleBondInfo in notify.RoleBondInfos)
		{
			RoleFetterMap[roleBondInfo.ConfigId] = roleBondInfo;
		}
	}

	public void InitOptionData(RogueResInstOptionsNotify data)
	{
		foreach (KeyValuePair<int, RogueResOption> item in data.RogueResOptionDict)
		{
			int key = item.Key;
			RogueResOption value = item.Value;
			SetOptionData(key, value);
		}
	}

	public void InitGainData(RogueResGainDataTotalNotify data)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		RoleFetterMap.Clear();
		TotalGainDataMap.Clear();
		GainDataMap.Clear();
		RoleFetterMap.Clear();
		ElementMap.Clear();
		foreach (RogueResGainData rogueResGainData in data.RogueResGainDatas)
		{
			if (!TotalGainDataMap.ContainsKey(rogueResGainData.RogueResDataType))
			{
				TotalGainDataMap[rogueResGainData.RogueResDataType] = new Dictionary<int, RogueResGainData>();
			}
			if ((int)rogueResGainData.RogueResDataType == 4)
			{
				TotalGainDataMap[rogueResGainData.RogueResDataType][rogueResGainData.RogueResRole.RoleIdOrTrialRoleId] = rogueResGainData;
			}
			else
			{
				TotalGainDataMap[rogueResGainData.RogueResDataType][rogueResGainData.IncId] = rogueResGainData;
			}
			GainDataMap[rogueResGainData.IncId] = rogueResGainData;
		}
		ElementMap[1] = new ElementUnit
		{
			ElementId = 1,
			Count = 0
		};
		ElementMap[2] = new ElementUnit
		{
			ElementId = 2,
			Count = 0
		};
		ElementMap[3] = new ElementUnit
		{
			ElementId = 3,
			Count = 0
		};
		ElementMap[4] = new ElementUnit
		{
			ElementId = 4,
			Count = 0
		};
		foreach (ElementUnit elementUnit in data.ElementUnits)
		{
			ElementMap[elementUnit.ElementId] = elementUnit;
		}
		foreach (RoleBondInfo roleBondInfo in data.RoleBondInfos)
		{
			RoleFetterMap[roleBondInfo.ConfigId] = roleBondInfo;
		}
	}

	public void InitFormationData(List<RogueResFormation> data)
	{
		FormationData = data;
	}

	protected override bool OnClear()
	{
		OptionMap.Clear();
		TotalGainDataMap.Clear();
		GainDataMap.Clear();
		ElementMap.Clear();
		SelectGainData = null;
		CurrentBindId = 0;
		CurrentRoomTypeId = string.Empty;
		CurrentRoomId = 0;
		CurrentRoomMusicState = "none";
		return true;
	}

	public List<IRogueBattleElementInfo> GetTotalElementInfo(List<ElementUnit>? addElement = null)
	{
		Dictionary<int, IRogueBattleElementInfo> dictionary = new Dictionary<int, IRogueBattleElementInfo>();
		if (addElement != null)
		{
			foreach (ElementUnit item in addElement)
			{
				RogueBattleElementInfo value = new RogueBattleElementInfo
				{
					ElementId = item.ElementId,
					Count = item.Count,
					IsPreview = true
				};
				dictionary[item.ElementId] = value;
			}
		}
		foreach (ElementUnit value4 in ElementMap.Values)
		{
			if (!dictionary.ContainsKey(value4.ElementId))
			{
				RogueBattleElementInfo value2 = new RogueBattleElementInfo
				{
					ElementId = value4.ElementId,
					Count = value4.Count,
					IsPreview = false
				};
				dictionary[value4.ElementId] = value2;
			}
			else
			{
				dictionary[value4.ElementId].Count += value4.Count;
			}
		}
		List<IRogueBattleElementInfo> list = new List<IRogueBattleElementInfo>();
		foreach (IRogueBattleElementInfo value5 in dictionary.Values)
		{
			list.Add(value5);
		}
		for (int i = 0; i < list.Count - 1; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				if (list[i].ElementId > list[j].ElementId)
				{
					IRogueBattleElementInfo value3 = list[i];
					list[i] = list[j];
					list[j] = value3;
				}
			}
		}
		return list;
	}

	public int GetTotalElementCount()
	{
		int num = 0;
		foreach (ElementUnit value in ElementMap.Values)
		{
			num += value.Count;
		}
		return num;
	}

	public IRogueBattleElementInfo? GetElementInfoById(int id)
	{
		if (ElementMap.TryGetValue(id, out ElementUnit value))
		{
			return new RogueBattleElementInfo
			{
				ElementId = value.ElementId,
				Count = value.Count,
				IsPreview = false
			};
		}
		return null;
	}

	public bool CheckPhantomAffixCanUnlock(PhantomAffixInfo data)
	{
		bool result = true;
		foreach (ElementUnit elementUnit in data.ElementUnits)
		{
			if (!ElementMap.TryGetValue(elementUnit.ElementId, out ElementUnit value) || value.Count < elementUnit.Count)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public int GetCurrentSeasonId()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (instanceId == 0)
		{
			return 0;
		}
		Nullable config = ConfigRogueResDungeonConfigById.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			return ActivityPermanentRogueModel.Instance.GetNewSeasonId();
		}
		RogueResDungeonConfig value = config.Value;
		return value.SeasonId;
	}

	public List<IRogueBattleMapRoleGridInfo> GetRoleListByBond(int bondId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (BondAllRoleMap.Count == 0)
		{
			IReadOnlyList<RogueResBondRole> allRogueResBondRole = RogueBattleConfig.Instance.GetAllRogueResBondRole();
			if (allRogueResBondRole != null)
			{
				foreach (RogueResBondRole item4 in allRogueResBondRole)
				{
					RogueResBondRole current = item4;
					for (int i = 0; i < current.BondIdsLength; i++)
					{
						int key = current.BondIds(i);
						if (!BondAllRoleMap.ContainsKey(key))
						{
							BondAllRoleMap[key] = new List<int>();
						}
						BondAllRoleMap[key].Add(current.RoleId);
					}
				}
			}
		}
		if (!BondAllRoleMap.TryGetValue(bondId, out List<int> value))
		{
			return new List<IRogueBattleMapRoleGridInfo>();
		}
		List<IRogueBattleMapRoleGridInfo> list = new List<IRogueBattleMapRoleGridInfo>();
		List<IRogueBattleMapRoleGridInfo> list2 = new List<IRogueBattleMapRoleGridInfo>();
		int currentSeasonId = GetCurrentSeasonId();
		List<int> trailRole = ActivityPermanentRogueModel.Instance.GetTrailRole(currentSeasonId, ERogueResTrialType.Static);
		List<int> trailRole2 = ActivityPermanentRogueModel.Instance.GetTrailRole(currentSeasonId, ERogueResTrialType.Dynamic);
		foreach (int item5 in value)
		{
			if (IsRoleGot(item5))
			{
				RogueBattleMapRoleGridInfo item = new RogueBattleMapRoleGridInfo
				{
					IsGain = true,
					ConfigId = item5,
					NeedLevel = false
				};
				list.Add(item);
			}
			else if (!RoleModel.Instance.IsMainRole(item5))
			{
				RogueResBondRole value2 = RogueBattleConfig.Instance.GetRogueResBondRole(item5).Value;
				if (IsRoleGot(value2.TrialRoleId))
				{
					RogueBattleMapRoleGridInfo item2 = new RogueBattleMapRoleGridInfo
					{
						IsGain = true,
						ConfigId = value2.TrialRoleId,
						NeedLevel = false
					};
					list.Add(item2);
				}
				else
				{
					int num = 0;
					bool flag = trailRole.Contains(value2.TrialRoleId);
					bool flag2 = trailRole2.Contains(value2.TrialRoleId);
					num = ((!(flag | flag2)) ? item5 : value2.TrialRoleId);
					RogueBattleMapRoleGridInfo item3 = new RogueBattleMapRoleGridInfo
					{
						IsGain = false,
						ConfigId = num,
						NeedLevel = false
					};
					list2.Add(item3);
				}
			}
		}
		for (int j = 0; j < list.Count - 1; j++)
		{
			for (int k = j + 1; k < list.Count; k++)
			{
				RogueResRole roleInfoById = GetRoleInfoById(list[j].ConfigId);
				bool roleIsRogueTrial = GetRoleIsRogueTrial(list[j].ConfigId);
				RogueResRole roleInfoById2 = GetRoleInfoById(list[k].ConfigId);
				bool roleIsRogueTrial2 = GetRoleIsRogueTrial(list[k].ConfigId);
				bool flag3 = false;
				if (roleInfoById.Level == roleInfoById2.Level)
				{
					if (roleIsRogueTrial != roleIsRogueTrial2)
					{
						flag3 = !roleIsRogueTrial;
					}
					else if (list[j].ConfigId > list[k].ConfigId)
					{
						flag3 = true;
					}
				}
				else if (roleInfoById2.Level > roleInfoById.Level)
				{
					flag3 = true;
				}
				if (flag3)
				{
					IRogueBattleMapRoleGridInfo value3 = list[j];
					list[j] = list[k];
					list[k] = value3;
				}
			}
		}
		for (int l = 0; l < list2.Count - 1; l++)
		{
			for (int m = l + 1; m < list2.Count; m++)
			{
				bool roleIsRogueTrial3 = GetRoleIsRogueTrial(list2[l].ConfigId);
				bool roleCantGet = GetRoleCantGet(list2[l].ConfigId);
				bool roleIsRogueTrial4 = GetRoleIsRogueTrial(list2[m].ConfigId);
				bool roleCantGet2 = GetRoleCantGet(list2[m].ConfigId);
				bool flag4 = false;
				if (roleIsRogueTrial3 != roleIsRogueTrial4)
				{
					flag4 = !roleIsRogueTrial3;
				}
				else if (roleCantGet != roleCantGet2)
				{
					flag4 = roleCantGet && !roleCantGet2;
				}
				else if (list2[l].ConfigId > list2[m].ConfigId)
				{
					flag4 = true;
				}
				if (flag4)
				{
					IRogueBattleMapRoleGridInfo value4 = list2[l];
					list2[l] = list2[m];
					list2[m] = value4;
				}
			}
		}
		List<IRogueBattleMapRoleGridInfo> list3 = new List<IRogueBattleMapRoleGridInfo>();
		list3.AddRange(list);
		list3.AddRange(list2);
		return list3;
	}

	public bool GetRoleCantGet(int roleRogueId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleRogueId);
		if (!RoleConfig.Instance.IsTrialRole(roleRogueId))
		{
			RoleModel instance = RoleModel.Instance;
			RoleInfo value = roleConfig.Value;
			return instance.GetRoleInstanceById(value.Id) == null;
		}
		return false;
	}

	public bool GetRoleIsRogueTrial(int roleRogueId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleRogueId).Value;
		if (RoleConfig.Instance.IsTrialRole(roleRogueId))
		{
			return RoleModel.Instance.GetRoleInstanceById(value.Id) == null;
		}
		return false;
	}

	public List<IRogueBattleMapGridEffectInfo> GetEffectList()
	{
		Dictionary<string, IRogueBattleMapGridEffectInfo> dictionary = new Dictionary<string, IRogueBattleMapGridEffectInfo>();
		GetTeamStaticEffect(dictionary);
		GetTeamEffectList(dictionary);
		GetBondExploreEffect(dictionary);
		List<IRogueBattleMapGridEffectInfo> list = new List<IRogueBattleMapGridEffectInfo>();
		foreach (KeyValuePair<string, IRogueBattleMapGridEffectInfo> item in dictionary)
		{
			list.Add(item.Value);
		}
		return list;
	}

	private void GetTeamEffectList(Dictionary<string, IRogueBattleMapGridEffectInfo> infoMap)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		int teamLv = MapRogueModel.Instance.GameInfo.TeamLv;
		IReadOnlyList<RogueResTeamLvRule> allRogueResTeamLvRule = RogueBattleConfig.Instance.GetAllRogueResTeamLvRule();
		if (allRogueResTeamLvRule == null)
		{
			return;
		}
		foreach (RogueResTeamLvRule item in allRogueResTeamLvRule)
		{
			RogueResTeamLvRule current = item;
			RogueResEffect value;
			RogueResEffectTag value2;
			if (current.LevelRangeLength == 2 && current.RangeEffectsLength > 0 && teamLv >= current.LevelRange(0))
			{
				for (int i = 0; i < current.RangeEffectsLength; i++)
				{
					int id = current.RangeEffects(i);
					Nullable rogueResEffectById = RogueBattleConfig.Instance.GetRogueResEffectById(id);
					if (!rogueResEffectById.HasValue)
					{
						continue;
					}
					RogueBattleConfig instance = RogueBattleConfig.Instance;
					value = rogueResEffectById.Value;
					Nullable rogueResEffectTagById = instance.GetRogueResEffectTagById(value.Tag);
					if (rogueResEffectTagById.HasValue)
					{
						int num = ((teamLv >= current.LevelRange(1)) ? (current.LevelRange(1) - current.LevelRange(0) + 1) : (teamLv - current.LevelRange(0) + 1));
						value2 = rogueResEffectTagById.Value;
						if (!infoMap.ContainsKey(value2.Text))
						{
							RogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo = new RogueBattleMapGridEffectInfo();
							value2 = rogueResEffectTagById.Value;
							rogueBattleMapGridEffectInfo.TagKey = value2.Text;
							value = rogueResEffectById.Value;
							rogueBattleMapGridEffectInfo.Count = num * value.DescIntParam;
							value2 = rogueResEffectTagById.Value;
							rogueBattleMapGridEffectInfo.IsRatio = value2.IsRatio;
							value2 = rogueResEffectTagById.Value;
							rogueBattleMapGridEffectInfo.Icon = value2.Icon;
							RogueBattleMapGridEffectInfo value3 = rogueBattleMapGridEffectInfo;
							value2 = rogueResEffectTagById.Value;
							infoMap[value2.Text] = value3;
						}
						else
						{
							value2 = rogueResEffectTagById.Value;
							IRogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo2 = infoMap[value2.Text];
							int count = rogueBattleMapGridEffectInfo2.Count;
							value = rogueResEffectById.Value;
							rogueBattleMapGridEffectInfo2.Count = count + num * value.DescIntParam;
						}
					}
				}
			}
			if (current.TargetLevel == 0 || teamLv < current.TargetLevel || current.TargetEffectsLength <= 0)
			{
				continue;
			}
			for (int j = 0; j < current.TargetEffectsLength; j++)
			{
				int id2 = current.TargetEffects(j);
				Nullable rogueResEffectById2 = RogueBattleConfig.Instance.GetRogueResEffectById(id2);
				if (!rogueResEffectById2.HasValue)
				{
					continue;
				}
				RogueBattleConfig instance2 = RogueBattleConfig.Instance;
				value = rogueResEffectById2.Value;
				Nullable rogueResEffectTagById2 = instance2.GetRogueResEffectTagById(value.Tag);
				if (rogueResEffectTagById2.HasValue)
				{
					value2 = rogueResEffectTagById2.Value;
					if (!infoMap.ContainsKey(value2.Text))
					{
						RogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo3 = new RogueBattleMapGridEffectInfo();
						value2 = rogueResEffectTagById2.Value;
						rogueBattleMapGridEffectInfo3.TagKey = value2.Text;
						value = rogueResEffectById2.Value;
						rogueBattleMapGridEffectInfo3.Count = value.DescIntParam;
						value2 = rogueResEffectTagById2.Value;
						rogueBattleMapGridEffectInfo3.IsRatio = value2.IsRatio;
						value2 = rogueResEffectTagById2.Value;
						rogueBattleMapGridEffectInfo3.Icon = value2.Icon;
						RogueBattleMapGridEffectInfo value4 = rogueBattleMapGridEffectInfo3;
						value2 = rogueResEffectTagById2.Value;
						infoMap[value2.Text] = value4;
					}
					else
					{
						value2 = rogueResEffectTagById2.Value;
						IRogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo4 = infoMap[value2.Text];
						int count2 = rogueBattleMapGridEffectInfo4.Count;
						value = rogueResEffectById2.Value;
						rogueBattleMapGridEffectInfo4.Count = count2 + value.DescIntParam;
					}
				}
			}
		}
	}

	private void GetTeamStaticEffect(Dictionary<string, IRogueBattleMapGridEffectInfo> infoMap)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		int teamLv = MapRogueModel.Instance.GameInfo.TeamLv;
		IReadOnlyList<RogueResTeamLvRule> allRogueResTeamLvRule = RogueBattleConfig.Instance.GetAllRogueResTeamLvRule();
		if (allRogueResTeamLvRule == null)
		{
			return;
		}
		RogueResEffectTag value = RogueBattleConfig.Instance.GetRogueResEffectTagById(34).Value;
		RogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo = new RogueBattleMapGridEffectInfo
		{
			TagKey = value.Text,
			Count = 0,
			IsRatio = false,
			Icon = value.Icon
		};
		RogueResEffectTag value2 = RogueBattleConfig.Instance.GetRogueResEffectTagById(32).Value;
		RogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo2 = new RogueBattleMapGridEffectInfo
		{
			TagKey = value2.Text,
			Count = 0,
			IsRatio = false,
			Icon = value2.Icon
		};
		foreach (RogueResTeamLvRule item in allRogueResTeamLvRule)
		{
			RogueResTeamLvRule current = item;
			if (current.LevelRangeLength == 2 && current.RoleLevel > 0 && teamLv >= current.LevelRange(0))
			{
				int num = ((teamLv >= current.LevelRange(1)) ? (current.LevelRange(1) - current.LevelRange(0) + 1) : (teamLv - current.LevelRange(0) + 1));
				rogueBattleMapGridEffectInfo.Count += num * current.RoleLevel;
			}
		}
		rogueBattleMapGridEffectInfo2.Count = rogueBattleMapGridEffectInfo.Count;
		List<RogueResSkillLvRule> list = new List<RogueResSkillLvRule>(RogueBattleConfig.Instance.GetAllRogueResSkillLvRule() ?? new List<RogueResSkillLvRule>());
		list.Sort((RogueResSkillLvRule a, RogueResSkillLvRule b) =>
		{
			if (a.Level == b.Level)
			{
				return 0;
			}
			return (a.Level > b.Level) ? 1 : (-1);
		});
		RogueResEffectTag value3 = RogueBattleConfig.Instance.GetRogueResEffectTagById(33).Value;
		RogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo3 = new RogueBattleMapGridEffectInfo
		{
			TagKey = value3.Text,
			Count = 0,
			IsRatio = false,
			Icon = value3.Icon
		};
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			RogueResSkillLvRule val = list[num2];
			if (teamLv >= val.Level)
			{
				int count = 0;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					val = list[num2];
					if (num4 >= val.SkillLevelLength)
					{
						break;
					}
					val = list[num2];
					DicIntInt value4 = val.SkillLevel(num3).Value;
					if (value4.Key == teamLv)
					{
						val = list[num2];
						value4 = val.SkillLevel(num3).Value;
						count = value4.Value;
						break;
					}
					num3++;
				}
				rogueBattleMapGridEffectInfo3.Count = count;
				break;
			}
		}
		infoMap[value.Text] = rogueBattleMapGridEffectInfo;
		infoMap[value2.Text] = rogueBattleMapGridEffectInfo2;
		infoMap[value3.Text] = rogueBattleMapGridEffectInfo3;
	}

	private void GetBondExploreEffect(Dictionary<string, IRogueBattleMapGridEffectInfo> infoMap)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		foreach (RoleBondInfo allOwnedRoleBondDatum in GetAllOwnedRoleBondData())
		{
			if (allOwnedRoleBondDatum.Level == 0)
			{
				continue;
			}
			Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(allOwnedRoleBondDatum.ConfigId);
			if (!rogueResBond.HasValue)
			{
				continue;
			}
			RogueResBond value = rogueResBond.Value;
			if (value.ExploreEffectLength == 0)
			{
				continue;
			}
			int num = 0;
			while (true)
			{
				int num2 = num;
				value = rogueResBond.Value;
				if (num2 >= value.ExploreEffectLength)
				{
					break;
				}
				value = rogueResBond.Value;
				Nullable val = value.ExploreEffect(num);
				DicIntInt value2 = val.Value;
				int key = value2.Key;
				value2 = val.Value;
				int value3 = value2.Value;
				if (allOwnedRoleBondDatum.Level >= key)
				{
					Nullable rogueResEffectById = RogueBattleConfig.Instance.GetRogueResEffectById(value3);
					if (rogueResEffectById.HasValue)
					{
						RogueBattleConfig instance = RogueBattleConfig.Instance;
						RogueResEffect value4 = rogueResEffectById.Value;
						Nullable rogueResEffectTagById = instance.GetRogueResEffectTagById(value4.Tag);
						if (rogueResEffectTagById.HasValue)
						{
							RogueResEffectTag value5 = rogueResEffectTagById.Value;
							if (!infoMap.ContainsKey(value5.Text))
							{
								RogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo = new RogueBattleMapGridEffectInfo();
								value5 = rogueResEffectTagById.Value;
								rogueBattleMapGridEffectInfo.TagKey = value5.Text;
								value4 = rogueResEffectById.Value;
								rogueBattleMapGridEffectInfo.Count = value4.DescIntParam;
								value5 = rogueResEffectTagById.Value;
								rogueBattleMapGridEffectInfo.IsRatio = value5.IsRatio;
								value5 = rogueResEffectTagById.Value;
								rogueBattleMapGridEffectInfo.Icon = value5.Icon;
								RogueBattleMapGridEffectInfo value6 = rogueBattleMapGridEffectInfo;
								value5 = rogueResEffectTagById.Value;
								infoMap[value5.Text] = value6;
							}
							else
							{
								value5 = rogueResEffectTagById.Value;
								IRogueBattleMapGridEffectInfo rogueBattleMapGridEffectInfo2 = infoMap[value5.Text];
								int count = rogueBattleMapGridEffectInfo2.Count;
								value4 = rogueResEffectById.Value;
								rogueBattleMapGridEffectInfo2.Count = count + value4.DescIntParam;
							}
						}
					}
				}
				num++;
			}
		}
	}

	public bool GetRogueResNewRoleFlag()
	{
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.RogueResNewRoleFlag, (EClientStorageSystemIdType)82);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)82) as ServerStorageBoolean).Get() == true;
	}

	public void SetRogueResNewRoleFlag(bool bNew)
	{
		ServerStorageBoolean serverStorageBoolean = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)82) as ServerStorageBoolean;
		if (serverStorageBoolean.Get() != bNew)
		{
			serverStorageBoolean.Set(bNew);
			EventSystem.Instance.Emit(EEventName.RogueResNewRoleFlagChange);
		}
	}

	public void ClearData()
	{
		TotalGainDataMap.Clear();
		BondAllRoleMap.Clear();
		GainDataMap.Clear();
		ElementMap.Clear();
		RoleFetterMap.Clear();
		FormationData = new List<RogueResFormation>();
	}

	public static RogueBattleModel GetOrCreateInstance()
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
		_Instance = new RogueBattleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RogueBattleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public RogueBattleModel()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
	}
}
