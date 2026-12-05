using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFriendData : SolarSchoolRecordBase
{
	private int LastMaxFavorReachedOrder;

	private readonly Dictionary<int, SolarSchoolRoleData> RoleMap = new Dictionary<int, SolarSchoolRoleData>();

	public IReadOnlyCollection<SolarSchoolRoleData> Roles => RoleMap.Values;

	public void InitRoles()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		LastMaxFavorReachedOrder = 0;
		RoleMap.Clear();
		int activityId = SolarSchoolGamePlayModel.Instance.GetActivityId();
		IReadOnlyList<SolarSchoolRole> allRoles = SolarSchoolConfig.Instance.GetAllRoles(activityId);
		if (allRoles == null)
		{
			return;
		}
		foreach (SolarSchoolRole item in allRoles)
		{
			SolarSchoolRole current = item;
			RoleMap[current.Id] = new SolarSchoolRoleData(current);
		}
	}

	public SolarSchoolRoleData? GetRoleData(int roleId)
	{
		return RoleMap.GetValueOrDefault(roleId);
	}

	public void FillTodayOptions(int activityId, int instanceId)
	{
		Dictionary<int, List<SolarSchoolOptions>> dictionary = new Dictionary<int, List<SolarSchoolOptions>>();
		SolarSchoolUtils.CollectOptionRows(activityId, instanceId, ESolarSchoolOptionOwnerType.Role, dictionary);
		foreach (KeyValuePair<int, SolarSchoolRoleData> item in RoleMap)
		{
			item.Value.SetOptionRows(dictionary.GetValueOrDefault(item.Key));
		}
	}

	public List<SolarSchoolOptionInfo> GetRoleOptions(int roleId)
	{
		SolarSchoolRoleData roleData = GetRoleData(roleId);
		if (roleData != null)
		{
			return roleData.GetOptions();
		}
		return new List<SolarSchoolOptionInfo>();
	}

	public bool IsRoleUnlocked(int roleId)
	{
		return GetRoleData(roleId)?.IsUnlocked ?? false;
	}

	public bool UnlockRole(int roleId)
	{
		SolarSchoolRoleData roleData = GetRoleData(roleId);
		if (roleData == null || !roleData.Unlock())
		{
			return false;
		}
		SolarSchoolController.Instance.EnqueueUnlockNpc(roleId);
		EventSystem.Instance.Emit(EEventName.SolarSchoolFavorChanged, roleId);
		return true;
	}

	public int GetFavor(int roleId)
	{
		return GetRoleData(roleId)?.FavorValue ?? 0;
	}

	public int AddFavor(int roleId, int delta)
	{
		if (delta == 0)
		{
			return GetFavor(roleId);
		}
		SolarSchoolRoleData roleData = GetRoleData(roleId);
		if (roleData == null || !roleData.IsUnlocked)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("delta", delta);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 好感增减失败：角色未解锁", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		int favorValue = roleData.FavorValue;
		int num = roleData.AddFavor(delta);
		if (num == favorValue)
		{
			return favorValue;
		}
		SolarSchoolController.Instance.EnqueueNpcFavorChange(roleId, num, roleData.FavorLevel);
		EventSystem.Instance.Emit(EEventName.SolarSchoolFavorChanged, roleId);
		return num;
	}

	public int GetFavorLevel(int roleId)
	{
		return GetRoleData(roleId)?.FavorLevel ?? 0;
	}

	public string GetFavorLevelText(int roleId)
	{
		return SolarSchoolUtils.GetTextWithPlaceholder(Math.Max(GetFavorLevel(roleId), 1) switch
		{
			1 => "SolarSchool_humanitiesClassFavor_1", 
			2 => "SolarSchool_humanitiesClassFavor_2", 
			3 => "SolarSchool_humanitiesClassFavor_3", 
			_ => "SolarSchool_humanitiesClassFavor_4", 
		});
	}

	public SolarSchoolRoleTalkInfo PickTalk(int roleId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel model = SolarSchoolGamePlayModel.Instance;
		int unviewedTalkBehaviorIdByRole = SolarSchoolSpecialBehaviorCenter.Instance.GetUnviewedTalkBehaviorIdByRole(roleId);
		if (unviewedTalkBehaviorIdByRole != 0)
		{
			Nullable val = PickTalkRow(roleId, ESolarSchoolRoleTalkType.Special, (SolarSchoolRoleTalk _) => true);
			if (val.HasValue)
			{
				return CreateTalkInfo(val.Value, unviewedTalkBehaviorIdByRole);
			}
		}
		int locationId = model.MapData.CurrentLocationId;
		SolarSchoolLocationRole locationRole = model.MapData.GetLocationRole(locationId);
		Nullable val2 = ((locationRole.IsResident && locationRole.RoleId == roleId) ? PickTalkRow(roleId, ESolarSchoolRoleTalkType.Resident, (SolarSchoolRoleTalk talk) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return MatchLocation(talk, locationId);
		}) : PickTalkRow(roleId, ESolarSchoolRoleTalkType.NonResident, (SolarSchoolRoleTalk talk) => talk.StartDayIndex <= model.TimeData.DayIndex && model.TimeData.DayIndex <= talk.EndDayIndex));
		if (val2.HasValue)
		{
			return CreateTalkInfo(val2.Value, 0);
		}
		return default;
	}

	private SolarSchoolRoleTalkInfo CreateTalkInfo(SolarSchoolRoleTalk row, int specialBehaviorId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSpine = SolarSchoolConfig.Instance.GetRoleSpine(row.RoleSpineId);
		if (roleSpine.HasValue)
		{
			return new SolarSchoolRoleTalkInfo(roleSpine.Value, specialBehaviorId);
		}
		return default;
	}

	private bool MatchLocation(SolarSchoolRoleTalk talk, int locationId)
	{
		for (int i = 0; i < talk.LocationIdListLength; i++)
		{
			if (talk.LocationIdList(i) == locationId)
			{
				return true;
			}
		}
		return false;
	}

	private Nullable PickTalkRow(int roleId, ESolarSchoolRoleTalkType talkType, Func<SolarSchoolRoleTalk, bool> match)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolRoleTalk> roleTalkList = SolarSchoolConfig.Instance.GetRoleTalkList(SolarSchoolGamePlayModel.Instance.ActivityId, roleId, talkType);
		if (roleTalkList == null)
		{
			return null;
		}
		List<SolarSchoolRoleTalk> list = new List<SolarSchoolRoleTalk>();
		foreach (SolarSchoolRoleTalk item in roleTalkList)
		{
			if (match(item))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list[RandomSystem.GetRandomInteger() % list.Count];
	}

	public bool IsFavorValueFull(int roleId)
	{
		return GetRoleData(roleId)?.IsFavorValueFull() ?? false;
	}

	public bool IsFavorFrozen(int roleId)
	{
		return GetRoleData(roleId)?.IsFavorFrozen() ?? false;
	}

	public int GetNextLevelPreUnlockConditionId(int roleId)
	{
		return GetRoleData(roleId)?.GetNextLevelPreUnlockConditionId() ?? 0;
	}

	public bool IsFavorLevelMaxed(int roleId)
	{
		return GetRoleData(roleId)?.IsFavorLevelMaxed() ?? false;
	}

	public int GetMaxFavorReachedOrder(int roleId)
	{
		return GetRoleData(roleId)?.MaxFavorReachedOrder ?? 0;
	}

	public int GetGiftReceivedCount(int roleId)
	{
		return GetRoleData(roleId)?.GiftReceivedCount ?? 0;
	}

	public void RecordGiftReceived(int roleId)
	{
		GetRoleData(roleId)?.AddGiftReceivedCount();
	}

	public List<int> GetMaxFavorRoleIds()
	{
		List<SolarSchoolRoleData> list = new List<SolarSchoolRoleData>();
		foreach (SolarSchoolRoleData value in RoleMap.Values)
		{
			if (value.MaxFavorReachedOrder > 0)
			{
				list.Add(value);
			}
		}
		list.Sort((SolarSchoolRoleData left, SolarSchoolRoleData right) => left.MaxFavorReachedOrder.CompareTo(right.MaxFavorReachedOrder));
		List<int> list2 = new List<int>(list.Count);
		foreach (SolarSchoolRoleData item in list)
		{
			list2.Add(item.RoleId);
		}
		return list2;
	}

	public int GetCurrentLevelFavorCap(int roleId)
	{
		return GetRoleData(roleId)?.GetCurrentLevelFavorCap() ?? 0;
	}

	public bool LevelUp(int roleId)
	{
		SolarSchoolRoleData roleData = GetRoleData(roleId);
		if (roleData == null || !roleData.LevelUp())
		{
			return false;
		}
		OnFavorLevelChanged(roleData);
		return true;
	}

	public bool GmSetMaxFavorLevel(int roleId)
	{
		SolarSchoolRoleData roleData = GetRoleData(roleId);
		if (roleData == null || !roleData.GmSetMaxFavorLevel())
		{
			return false;
		}
		OnFavorLevelChanged(roleData);
		return true;
	}

	private void OnFavorLevelChanged(SolarSchoolRoleData role)
	{
		if (role.IsFavorLevelMaxed())
		{
			LastMaxFavorReachedOrder++;
			role.TrySetMaxFavorReachedOrder(LastMaxFavorReachedOrder);
		}
		SolarSchoolController.Instance.EnqueueNpcFavorChange(role.RoleId, role.FavorValue, role.FavorLevel);
		EventSystem.Instance.Emit(EEventName.SolarSchoolFavorChanged, role.RoleId);
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		SolarSchoolCharacterDataPb val = SolarSchoolCharacterDataPb.Create();
		foreach (KeyValuePair<int, SolarSchoolRoleData> item in RoleMap)
		{
			if (item.Value.IsUnlocked)
			{
				SolarSchoolNpcPb val2 = SolarSchoolNpcPb.Create();
				val2.NpcId = item.Key;
				val2.Favor = item.Value.FavorValue;
				val2.FavorLevel = item.Value.FavorLevel;
				val2.MaxFavorReachedOrder = item.Value.MaxFavorReachedOrder;
				val2.GiftReceivedCount = item.Value.GiftReceivedCount;
				val.Npc.Add(val2);
			}
		}
		gameData.Character = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		LastMaxFavorReachedOrder = 0;
		if (gameData.Character == null)
		{
			return;
		}
		foreach (SolarSchoolNpcPb item in gameData.Character.Npc)
		{
			SolarSchoolRoleData roleData = GetRoleData(item.NpcId);
			if (roleData == null)
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 读档角色不在配表中，已跳过", new ReadOnlySpan<(string, object)>(("npcId", (object)item.NpcId)));
				continue;
			}
			roleData.RestoreFromSave(item.Favor, item.FavorLevel, item.MaxFavorReachedOrder, item.GiftReceivedCount);
			LastMaxFavorReachedOrder = Math.Max(LastMaxFavorReachedOrder, item.MaxFavorReachedOrder);
		}
	}
}
