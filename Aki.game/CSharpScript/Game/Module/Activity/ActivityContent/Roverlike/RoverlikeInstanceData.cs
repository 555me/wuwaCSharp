using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeInstanceData
{
	public int RoadTypeId;

	public List<int> RoadLayerIndexList = new List<int>();

	private int CurLayerInternal;

	private int MaxLayerInternal;

	private int CurRoomIdInternal;

	private int CurRoomTypeIdInternal;

	private readonly Dictionary<int, RoverlikeGainEntry> BlessMap = new Dictionary<int, RoverlikeGainEntry>();

	private readonly Dictionary<int, RoverlikeGainEntry> RoleEnhanceMap = new Dictionary<int, RoverlikeGainEntry>();

	private readonly Dictionary<int, RoverlikeGainEntry> LootItemMap = new Dictionary<int, RoverlikeGainEntry>();

	private readonly Dictionary<int, RoverlikeGainEntry> ItemMap = new Dictionary<int, RoverlikeGainEntry>();

	private readonly Dictionary<int, RoverRogueGainDataType> IncIdToGainTypeMap = new Dictionary<int, RoverRogueGainDataType>();

	public int RoleType;

	private readonly RoverlikeDialogLogic DialogLogic = new RoverlikeDialogLogic();

	private readonly Dictionary<int, List<int>> BlessVoicePool = new Dictionary<int, List<int>>();

	public int CurLayer => CurLayerInternal;

	public int MaxLayer => MaxLayerInternal;

	public int CurRoomId => CurRoomIdInternal;

	public int CurRoomTypeId => CurRoomTypeIdInternal;

	public static RoverlikeInstanceData Create()
	{
		return new RoverlikeInstanceData();
	}

	public void InitFromNotify(RoverRogueInfoNotify notify)
	{
		Clear();
		if (notify.Bless != null)
		{
			foreach (RoverRogueGainEntry item in notify.Bless)
			{
				IncIdToGainTypeMap[item.IncId] = (RoverRogueGainDataType)1;
				BlessMap[item.IncId] = new RoverlikeGainEntry(item);
			}
		}
		if (notify.RoleEnhance != null)
		{
			foreach (RoverRogueGainEntry item2 in notify.RoleEnhance)
			{
				IncIdToGainTypeMap[item2.IncId] = (RoverRogueGainDataType)2;
				RoleEnhanceMap[item2.IncId] = new RoverlikeGainEntry(item2);
			}
		}
		if (notify.LootItem != null)
		{
			foreach (RoverRogueGainEntry item3 in notify.LootItem)
			{
				IncIdToGainTypeMap[item3.IncId] = (RoverRogueGainDataType)3;
				LootItemMap[item3.IncId] = new RoverlikeLootGainEntry(item3);
			}
		}
		if (notify.Item != null)
		{
			foreach (RoverRogueGainEntry item4 in notify.Item)
			{
				IncIdToGainTypeMap[item4.IncId] = (RoverRogueGainDataType)4;
				ItemMap[item4.IncId] = new RoverlikeGainEntry(item4);
			}
		}
		RoleType = notify.RoverType;
		InitRoadType(notify.RoverRogueRoadType);
	}

	private void InitRoadType(int roadType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		RoadTypeId = roadType;
		IReadOnlyList<RoverRogueRoad> roadByRoadType = RoverlikeConfig.Instance.GetRoadByRoadType(roadType);
		int num = -1;
		for (int i = 0; i < roadByRoadType.Count; i++)
		{
			RoverRogueRoad val = roadByRoadType[i];
			if (val.Floor != num)
			{
				num = val.Floor;
				RoadLayerIndexList.Add(i);
			}
		}
	}

	public void UpdateRoomUpdateInfo(RoverRogueRoomInfoNotify notify)
	{
		CurLayerInternal = notify.CurLayer;
		MaxLayerInternal = notify.MaxLayer;
		CurRoomIdInternal = notify.RoomId;
		CurRoomTypeIdInternal = notify.RoomTypeId;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("RoomId", CurRoomIdInternal);
		buffer[1] = ("RoomTypeId", CurRoomTypeIdInternal);
		buffer[2] = ("Progress", CurLayerInternal + "/" + MaxLayerInternal);
		instance.Info((ELogModule)342, (ELogAuthor)38, "[俯视角肉鸽] 房间信息变更", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void Clear()
	{
		BlessMap.Clear();
		RoleEnhanceMap.Clear();
		LootItemMap.Clear();
		ItemMap.Clear();
		BlessVoicePool.Clear();
		StopAudio();
	}

	public void PlayBlessRoleVoice(int roleId)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		int? num = DrawBlessVoiceId(roleId);
		if (!num.HasValue)
		{
			return;
		}
		Nullable favorWordConfigById = RoleFavorConfig.Instance.GetFavorWordConfigById(num.Value);
		if (favorWordConfigById.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RoleId", roleId);
			buffer[1] = ("VoiceId", num.Value);
			instance.Info((ELogModule)342, (ELogAuthor)38, "[俯视角肉鸽] 祝福角色语音播放", (ReadOnlySpan<(string, object)>)buffer);
			FavorWord value = favorWordConfigById.Value;
			string voice = value.Voice;
			if (!StringUtils.IsEmpty(voice))
			{
				PlayAudio(voice);
			}
		}
	}

	private int? DrawBlessVoiceId(int roleId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		BlessVoicePool.TryGetValue(roleId, out List<int> value);
		if (value == null || value.Count == 0)
		{
			Nullable blessRoleConfig = RoverlikeConfig.Instance.GetBlessRoleConfig(roleId);
			object obj;
			if (!blessRoleConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoverRogueBlessRole valueOrDefault = blessRoleConfig.GetValueOrDefault();
				obj = valueOrDefault.BlessVoice();
			}
			int[] array = (int[])obj;
			if (array == null || array.Length == 0)
			{
				return null;
			}
			value = new List<int>();
			int[] array2 = array;
			foreach (int item in array2)
			{
				value.Add(item);
			}
			BlessVoicePool[roleId] = value;
		}
		int index = Random.Shared.Next(value.Count);
		int value2 = value[index];
		value.RemoveAt(index);
		return value2;
	}

	public void PlayAudio(string eventPath, Action? finishCallback = null)
	{
		DialogLogic.PlayAudio(eventPath, finishCallback);
	}

	public void StopAudio()
	{
		DialogLogic.Stop();
	}

	public void ApplyGainDataUpdate(RoverRogueGainDataUpdateNotify notify)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		foreach (int removeIncId in notify.RemoveIncIds)
		{
			Nullable type = (IncIdToGainTypeMap.TryGetValue(removeIncId, out var value) ? new Nullable(value) : ((Nullable)null));
			GetGainMapByType(type)?.Remove(removeIncId);
			IncIdToGainTypeMap.Remove(removeIncId);
		}
		foreach (RoverRogueGainEntry add in notify.Adds)
		{
			RoverRogueGainDataType type2 = add.Type;
			Dictionary<int, RoverlikeGainEntry> gainMapByType = GetGainMapByType(type2);
			RoverlikeGainEntry roverlikeGainEntry = CreateGainEntry(add, type2);
			if (gainMapByType != null)
			{
				gainMapByType[add.IncId] = roverlikeGainEntry;
			}
			IncIdToGainTypeMap[add.IncId] = type2;
			ExtraGainNewTipsCheck(roverlikeGainEntry);
		}
		foreach (RoverRogueGainEntry update in notify.Updates)
		{
			Nullable type3 = (IncIdToGainTypeMap.TryGetValue(update.IncId, out var value2) ? new Nullable(value2) : ((Nullable)null));
			Dictionary<int, RoverlikeGainEntry> gainMapByType2 = GetGainMapByType(type3);
			if (gainMapByType2 != null)
			{
				RoverlikeGainEntry lastEntry = (gainMapByType2.TryGetValue(update.IncId, out var value3) ? value3 : null);
				RoverlikeGainEntry roverlikeGainEntry2 = CreateGainEntry(update, type3);
				gainMapByType2[update.IncId] = roverlikeGainEntry2;
				ExtraGainUpdateTipsCheck(lastEntry, roverlikeGainEntry2);
			}
		}
		EventSystem.Instance.Emit(EEventName.RoverlikeGainDataUpdate);
	}

	private void ExtraGainNewTipsCheck(RoverlikeGainEntry newEntry)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)newEntry.Type != 1)
		{
			return;
		}
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(newEntry.ConfigId);
		if (blessConfig.HasValue)
		{
			RoverRogueBless value = blessConfig.Value;
			if (!StringUtils.IsEmpty(value.TriggerRoleInfo))
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeRoleBlessingTips, newEntry);
			}
		}
	}

	private void ExtraGainUpdateTipsCheck(RoverlikeGainEntry? lastEntry, RoverlikeGainEntry newEntry)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (lastEntry != null && (int)newEntry.Type == 3 && newEntry.ConfigId == lastEntry.ConfigId)
		{
			RoverlikeLootGainEntry roverlikeLootGainEntry = newEntry as RoverlikeLootGainEntry;
			RoverlikeLootGainEntry roverlikeLootGainEntry2 = lastEntry as RoverlikeLootGainEntry;
			if (roverlikeLootGainEntry != null && roverlikeLootGainEntry2 != null && roverlikeLootGainEntry.LootLv > roverlikeLootGainEntry2.LootLv)
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeLootTipsView, roverlikeLootGainEntry);
			}
		}
	}

	private RoverlikeGainEntry CreateGainEntry(RoverRogueGainEntry proto, Nullable type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)type.GetValueOrDefault() == 3)
		{
			return new RoverlikeLootGainEntry(proto);
		}
		return new RoverlikeGainEntry(proto);
	}

	public Dictionary<int, RoverlikeGainEntry>? GetGainMapByType(Nullable type)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		return type switch
		{
			(RoverRogueGainDataType)0L => BlessMap, 
			(RoverRogueGainDataType)1L => RoleEnhanceMap, 
			(RoverRogueGainDataType)2L => LootItemMap, 
			(RoverRogueGainDataType)3L => ItemMap, 
			_ => null, 
		};
	}

	public RoverlikeGainEntry? GetGainByIncId(int incId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected I4, but got Unknown
		RoverRogueGainDataType value;
		switch (IncIdToGainTypeMap.TryGetValue(incId, out value) ? new Nullable(value) : ((Nullable)null))
		{
		case (RoverRogueGainDataType)0L:
		{
			if (!BlessMap.TryGetValue(incId, out RoverlikeGainEntry value4))
			{
				return null;
			}
			return value4;
		}
		case (RoverRogueGainDataType)1L:
		{
			if (!RoleEnhanceMap.TryGetValue(incId, out RoverlikeGainEntry value3))
			{
				return null;
			}
			return value3;
		}
		case (RoverRogueGainDataType)2L:
		{
			if (!LootItemMap.TryGetValue(incId, out RoverlikeGainEntry value5))
			{
				return null;
			}
			return value5;
		}
		case (RoverRogueGainDataType)3L:
		{
			if (!ItemMap.TryGetValue(incId, out RoverlikeGainEntry value2))
			{
				return null;
			}
			return value2;
		}
		default:
			return null;
		}
	}

	public List<RoverlikeGainEntry> GetBlessList()
	{
		return new List<RoverlikeGainEntry>(BlessMap.Values);
	}

	public RoverlikeGainEntry? GetSameSlotIdBless(int configId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(configId);
		if (blessConfig.HasValue)
		{
			RoverRogueBless value = blessConfig.Value;
			if (value.SlotId != 0)
			{
				value = blessConfig.Value;
				int slotId = value.SlotId;
				RoverlikeActivityController instance = RoverlikeActivityController.Instance;
				object obj;
				if (instance == null)
				{
					obj = null;
				}
				else
				{
					RoverlikeActivityData? currentActivityData = instance.GetCurrentActivityData();
					if (currentActivityData == null)
					{
						obj = null;
					}
					else
					{
						Nullable paramConfig = currentActivityData.GetParamConfig();
						if (!paramConfig.HasValue)
						{
							obj = null;
						}
						else
						{
							RoverRogueActivity valueOrDefault = paramConfig.GetValueOrDefault();
							obj = valueOrDefault.SlotList();
						}
					}
				}
				int[] array = (int[])obj;
				if (!((array != null) ? new List<int>(array) : new List<int>()).Contains(slotId))
				{
					return null;
				}
				foreach (RoverlikeGainEntry value2 in BlessMap.Values)
				{
					Nullable blessConfig2 = RoverlikeConfig.Instance.GetBlessConfig(value2.ConfigId);
					if (blessConfig2.HasValue)
					{
						value = blessConfig2.Value;
						if (value.SlotId == slotId)
						{
							return value2;
						}
					}
				}
				return null;
			}
		}
		return null;
	}

	public List<RoverlikeGainEntry> GetRoleEnhanceList()
	{
		return new List<RoverlikeGainEntry>(RoleEnhanceMap.Values);
	}

	public List<RoverlikeLootGainEntry> GetLootItemList()
	{
		List<RoverlikeLootGainEntry> list = new List<RoverlikeLootGainEntry>();
		foreach (RoverlikeGainEntry value in LootItemMap.Values)
		{
			list.Add((RoverlikeLootGainEntry)value);
		}
		return list;
	}

	public List<RoverlikeGainEntry> GetItemList()
	{
		return new List<RoverlikeGainEntry>(ItemMap.Values);
	}

	public int GetGainCountByType(RoverRogueGainDataType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetGainMapByType(type)?.Count ?? 0;
	}

	private static int GetGainQuality(int configId, RoverRogueGainDataType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type != 1)
		{
			if ((int)type == 4)
			{
				Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(configId);
				if (!itemConfig.HasValue)
				{
					return 0;
				}
				RoverRogueItem valueOrDefault = itemConfig.GetValueOrDefault();
				return valueOrDefault.Quality;
			}
			return 0;
		}
		Nullable blessConfig = RoverlikeConfig.Instance.GetBlessConfig(configId);
		if (!blessConfig.HasValue)
		{
			return 0;
		}
		RoverRogueBless valueOrDefault2 = blessConfig.GetValueOrDefault();
		return valueOrDefault2.Quality;
	}

	public static void SortGainEntryList(List<RoverlikeGainEntry> list)
	{
		list.Sort((RoverlikeGainEntry a, RoverlikeGainEntry b) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			int gainQuality = GetGainQuality(a.ConfigId, a.Type);
			int gainQuality2 = GetGainQuality(b.ConfigId, b.Type);
			if (gainQuality != gainQuality2)
			{
				return gainQuality2 - gainQuality;
			}
			return (a.ItemRemainingRooms != b.ItemRemainingRooms) ? (b.ItemRemainingRooms - a.ItemRemainingRooms) : (a.ConfigId - b.ConfigId);
		});
	}

	public static List<int> SortGainConfigIds(IEnumerable<int> ids, RoverRogueGainDataType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(ids);
		list.Sort((int a, int b) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			int gainQuality = GetGainQuality(a, type);
			int gainQuality2 = GetGainQuality(b, type);
			return (gainQuality != gainQuality2) ? (gainQuality2 - gainQuality) : (a - b);
		});
		return list;
	}
}
