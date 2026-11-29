using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class WorldSkillCdData
{
	private const int MIN_SHARE_GROUP_ID = 1000;

	public readonly Dictionary<int, SkillCdData> EntitySkillCdMap = new Dictionary<int, SkillCdData>();

	public readonly SkillCdData AllShareSkillCdData = new SkillCdData();

	public readonly Dictionary<long, SkillCdData> OffRoleSkillCdMap = new Dictionary<long, SkillCdData>();

	public readonly Dictionary<int, MultiSkillData> MultiSkillMap = new Dictionary<int, MultiSkillData>();

	public void Clear()
	{
		EntitySkillCdMap.Clear();
		AllShareSkillCdData.Clear();
		OffRoleSkillCdMap.Clear();
		MultiSkillMap.Clear();
	}

	public GroupSkillCdInfo InitSkillCd(Entity entity, int skillId, SSkillInfo skillInfo)
	{
		SSkillCooldownInfo cooldownConfig = skillInfo.CooldownConfig;
		return InitSkillCdCommon(entity, skillId, cooldownConfig.CdTime, cooldownConfig.CdDelay, cooldownConfig.MaxCount, cooldownConfig.ShareGroupId, cooldownConfig.IsShareAllCdSkill, cooldownConfig.CdTags);
	}

	public GroupSkillCdInfo InitSkillCdCommon(Entity entity, int skillId, float skillCd, float cdDelay, int maxCount, int shareGroupId, bool isShareAllCdSkill, TArray<FGameplayTag> cdTags)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		SkillCdData value;
		if (isShareAllCdSkill)
		{
			value = AllShareSkillCdData;
		}
		else
		{
			int id = ((ObjectBase)entity).Id;
			if (!EntitySkillCdMap.TryGetValue(id, out value))
			{
				CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
				if (component.IsRole())
				{
					int pbDataId = component.GetPbDataId();
					value = ((!OffRoleSkillCdMap.Remove(pbDataId, out SkillCdData value2)) ? new SkillCdData() : value2);
				}
				else
				{
					value = new SkillCdData();
				}
				value.NeedTick = true;
				EntitySkillCdMap[id] = value;
			}
		}
		if (value.SkillId2GroupIdMap.TryGetValue(skillId, out var value3))
		{
			GroupSkillCdInfo groupSkillCdInfo = value.GroupSkillCdInfoMap[value3];
			groupSkillCdInfo.SkillCdInfoMap[skillId].SkillCd = skillCd;
			groupSkillCdInfo.EntityIds.Add(((ObjectBase)entity).Id);
			return groupSkillCdInfo;
		}
		if (shareGroupId != 0 && shareGroupId < 1000)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "自定义的冷却组不能小于1000", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
		}
		value3 = value.GenerateCdShareGroupId(shareGroupId);
		if (!value.GroupSkillCdInfoMap.TryGetValue(value3, out GroupSkillCdInfo value4))
		{
			value4 = new GroupSkillCdInfo
			{
				GroupId = value3,
				CurMaxCd = 0f,
				ConfigMaxCount = maxCount,
				LimitCountModify = maxCount,
				LimitCountAdd = 0,
				LimitCount = maxCount,
				RemainingCount = maxCount
			};
			for (int num = cdTags.Num() - 1; num >= 0; num--)
			{
				value4.CdTags.Add(GameplayTagExtensions.TagId(cdTags.Get(num)));
			}
			if (shareGroupId != 0)
			{
				HandleServerCd(value.ServerGroupSkillCd, shareGroupId, value4, skillId);
			}
			else
			{
				HandleServerCd(value.ServerSkillCd, skillId, value4, skillId);
			}
			value.GroupSkillCdInfoMap[value3] = value4;
		}
		SkillCdInfo skillCdInfo = new SkillCdInfo
		{
			SkillId = skillId,
			SkillCd = skillCd,
			CdDelay = cdDelay,
			IsShareAllCdSkill = isShareAllCdSkill
		};
		if (maxCount != value4.ConfigMaxCount)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "同一个冷却组的技能，可使用次数配置不一致", new ReadOnlySpan<(string, object)>(("skillId", (object)skillCdInfo.SkillId)));
		}
		value4.SkillCdInfoMap[skillId] = skillCdInfo;
		value.SkillId2GroupIdMap[skillId] = value3;
		value4.EntityIds.Add(((ObjectBase)entity).Id);
		return value4;
	}

	private void HandleServerCd(Dictionary<int, List<long>> serverCdMap, int key, GroupSkillCdInfo groupSkillCdInfo, int skillId)
	{
		if (!serverCdMap.TryGetValue(key, out List<long> value))
		{
			return;
		}
		if (groupSkillCdInfo.IsInCd())
		{
			groupSkillCdInfo.ResetAllCd();
		}
		if (value.Count > 0)
		{
			double serverTimeStamp = Time.Instance.ServerTimeStamp;
			int num = 0;
			long num2 = 0L;
			foreach (long item in value)
			{
				if (!((double)item <= serverTimeStamp))
				{
					num++;
					if (num == 1)
					{
						groupSkillCdInfo.StartSkillCdTimer(skillId, (float)(((double)item - serverTimeStamp) * TimeUtil.Instance.Millisecond));
					}
					else
					{
						groupSkillCdInfo.SkillIdQueue.Push(skillId);
						groupSkillCdInfo.CdQueue.Push((float)((double)(item - num2) * TimeUtil.Instance.Millisecond));
					}
					num2 = item;
				}
			}
			groupSkillCdInfo.RemainingCount -= num;
			groupSkillCdInfo.OnCountChanged();
		}
		serverCdMap.Remove(key);
	}

	public MultiSkillData InitMultiSkill(int entityId)
	{
		if (MultiSkillMap.TryGetValue(entityId, out MultiSkillData value))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "重复初始化多段技能", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return value;
		}
		value = new MultiSkillData();
		MultiSkillMap[entityId] = value;
		return value;
	}

	public void RemoveEntity(Entity entity)
	{
		int id = ((ObjectBase)entity).Id;
		if (EntitySkillCdMap.Remove(id, out SkillCdData value))
		{
			CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
			if (component.IsRole())
			{
				int pbDataId = component.GetPbDataId();
				foreach (GroupSkillCdInfo value2 in value.GroupSkillCdInfoMap.Values)
				{
					value2.EntityIds.Clear();
				}
				OffRoleSkillCdMap[pbDataId] = value;
			}
		}
		foreach (GroupSkillCdInfo value3 in AllShareSkillCdData.GroupSkillCdInfoMap.Values)
		{
			value3.EntityIds.Remove(id);
		}
		RemoveMultiSkill(id);
	}

	public void RemoveMultiSkill(int entityId)
	{
		MultiSkillMap.Remove(entityId);
	}

	public void HandlePlayerSkillInfoPbNotify(PlayerSkillInfoPbNotify notify)
	{
		if (notify.PlayerSkillInfoPb == null)
		{
			return;
		}
		SkillInfoPb roleCommonSkillInfoPb = notify.PlayerSkillInfoPb.RoleCommonSkillInfoPb;
		if (roleCommonSkillInfoPb != null)
		{
			HandlePlayerSkillInfoPb(AllShareSkillCdData, roleCommonSkillInfoPb);
		}
		foreach (RoleSkillInfoPb roleSkillInfoPb in notify.PlayerSkillInfoPb.RoleSkillInfoPbList)
		{
			if (roleSkillInfoPb.SkillInfoPb != null)
			{
				SkillCdData skillCdData = FindSkillCdDataByRoleId(roleSkillInfoPb.RoleEntityConfigId);
				if (skillCdData == null)
				{
					skillCdData = new SkillCdData();
					OffRoleSkillCdMap[roleSkillInfoPb.RoleEntityConfigId] = skillCdData;
				}
				HandlePlayerSkillInfoPb(skillCdData, roleSkillInfoPb.SkillInfoPb);
			}
		}
	}

	private void HandlePlayerSkillInfoPb(SkillCdData skillCdData, SkillInfoPb skillInfoPb)
	{
		long curTimeMs = (long)Time.Instance.ServerTimeStamp;
		foreach (SkillCdInfo skillCdInfo2 in skillInfoPb.SkillCdInfoList)
		{
			SaveServerSkillCd(skillCdInfo2, curTimeMs, skillCdData.ServerSkillCd, (int)skillCdInfo2.SkillId);
			UpdateSkillCdBySeverCd(skillCdData, skillCdInfo2);
		}
		foreach (SkillCdGroupInfo skillCdGroupInfo in skillInfoPb.SkillCdGroupInfoList)
		{
			SkillCdInfo skillCdInfo = skillCdGroupInfo.SkillCdInfo;
			if (skillCdInfo != null)
			{
				SaveServerSkillCd(skillCdInfo, curTimeMs, skillCdData.ServerGroupSkillCd, skillCdGroupInfo.ShareGroupId);
				UpdateSkillCdBySeverCd(skillCdData, skillCdInfo, skillCdGroupInfo.ShareGroupId);
			}
		}
	}

	private bool UpdateSkillCdBySeverCd(SkillCdData skillCdData, SkillCdInfo skillCdInfo, int shareGroupId = 0)
	{
		int num = (int)skillCdInfo.SkillId;
		if (!skillCdData.SkillId2GroupIdMap.TryGetValue(num, out var value))
		{
			return false;
		}
		if (!skillCdData.GroupSkillCdInfoMap.TryGetValue(value, out GroupSkillCdInfo value2))
		{
			return false;
		}
		if (shareGroupId != 0)
		{
			HandleServerCd(skillCdData.ServerSkillCd, shareGroupId, value2, num);
		}
		else
		{
			HandleServerCd(skillCdData.ServerSkillCd, num, value2, num);
		}
		return true;
	}

	private void SaveServerSkillCd(SkillCdInfo skillCdInfo, long curTimeMs, Dictionary<int, List<long>> saveMap, int key)
	{
		List<long> list = new List<long>();
		foreach (long cdEndTime in skillCdInfo.CdEndTimeList)
		{
			if (cdEndTime > curTimeMs)
			{
				list.Add(cdEndTime);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		if (list.Count > 1)
		{
			list.Sort((long a, long b) => a.CompareTo(b));
		}
		saveMap[key] = list;
	}

	private SkillCdData? FindSkillCdDataByRoleId(long roleId)
	{
		if (OffRoleSkillCdMap.TryGetValue(roleId, out SkillCdData value))
		{
			return value;
		}
		foreach (var (id, skillCdData2) in EntitySkillCdMap)
		{
			EntityHandle handle = CharacterModel.Instance.GetHandle(id);
			if (handle == null || !handle.Valid)
			{
				continue;
			}
			WorldEntity entity = handle.Entity;
			if (skillCdData2 != null)
			{
				CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
				if (component.IsRole() && component.GetPbDataId() == roleId)
				{
					return skillCdData2;
				}
			}
		}
		return null;
	}
}
