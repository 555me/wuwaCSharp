using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Battle;

public class WorldPassiveSkillCdData
{
	public readonly Dictionary<int, PassiveSkillCdData> EntitySkillCdMap = new Dictionary<int, PassiveSkillCdData>();

	public readonly PassiveSkillCdData AllShareSkillCdData = new PassiveSkillCdData();

	public readonly Dictionary<int, PassiveSkillCdData> OffRoleSkillCdMap = new Dictionary<int, PassiveSkillCdData>();

	public void Clear()
	{
		EntitySkillCdMap.Clear();
		AllShareSkillCdData.Clear();
		OffRoleSkillCdMap.Clear();
	}

	public PassiveSkillCdInfo InitPassiveSkillCd(Entity entity, in PassiveSkill passiveSkill)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		PassiveSkill val = passiveSkill;
		float num = val.CdThreshold;
		if (num < 0f)
		{
			num = ConfigCommonParamById.GetFloatConfig("PassiveSkillCdThreshold").GetValueOrDefault();
		}
		val = passiveSkill;
		long id = val.Id;
		val = passiveSkill;
		float cDTime = val.CDTime;
		val = passiveSkill;
		bool isShareAllCdSkill = val.IsShareAllCdSkill;
		float? threshold = num;
		val = passiveSkill;
		return InitSkillCdCommon(entity, id, cDTime, isShareAllCdSkill, threshold, val.MaxCount);
	}

	public PassiveSkillCdInfo InitSkillCdCommon(Entity entity, long skillId, float skillCd, bool isShareAllCdSkill, float? threshold = null, int maxUseCount = 1)
	{
		int id = ((ObjectBase)entity).Id;
		PassiveSkillCdData value;
		if (isShareAllCdSkill)
		{
			value = AllShareSkillCdData;
		}
		else if (!EntitySkillCdMap.TryGetValue(id, out value))
		{
			CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
			if (component.IsRole())
			{
				int pbDataId = component.GetPbDataId();
				value = ((!OffRoleSkillCdMap.Remove(pbDataId, out PassiveSkillCdData value2)) ? new PassiveSkillCdData() : value2);
			}
			else
			{
				value = new PassiveSkillCdData();
			}
			EntitySkillCdMap[id] = value;
		}
		if (!value.SkillCdInfoMap.TryGetValue(skillId, out PassiveSkillCdInfo value3))
		{
			value3 = new PassiveSkillCdInfo
			{
				SkillId = skillId,
				SkillCd = skillCd,
				IsShareAllCdSkill = isShareAllCdSkill,
				MaxUseCount = maxUseCount,
				CurMaxCd = 0f
			};
			if (threshold.HasValue)
			{
				value3.Threshold = threshold.Value;
			}
			if (value.ServerSkillCd.Remove(skillId, out var value4))
			{
				double serverTimeStamp = Time.Instance.ServerTimeStamp;
				if ((double)value4 > serverTimeStamp)
				{
					value3.SkillCdFinishStampMap[id] = Time.Instance.FlowTime + ((double)value4 - serverTimeStamp);
				}
			}
			value.SkillCdInfoMap[skillId] = value3;
		}
		value3.EntityIds.Add(((ObjectBase)entity).Id);
		return value3;
	}

	public void RemoveEntity(Entity entity)
	{
		int id = ((ObjectBase)entity).Id;
		if (EntitySkillCdMap.Remove(id, out PassiveSkillCdData value))
		{
			CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
			if (component.IsRole())
			{
				int pbDataId = component.GetPbDataId();
				foreach (PassiveSkillCdInfo value2 in value.SkillCdInfoMap.Values)
				{
					value2.EntityIds.Clear();
				}
				OffRoleSkillCdMap[pbDataId] = value;
			}
		}
		foreach (PassiveSkillCdInfo value3 in AllShareSkillCdData.SkillCdInfoMap.Values)
		{
			value3.EntityIds.Remove(id);
		}
	}

	public void HandlePassiveSkillNotify(PassiveSkillNotify notify)
	{
		double serverTimeStamp = Time.Instance.ServerTimeStamp;
		foreach (RolePassiveSkillInfo rolePassiveSkillInfo in notify.RolePassiveSkillInfoList)
		{
			var (num, passiveSkillCdData) = FindSkillCdDataByRoleId(rolePassiveSkillInfo.RoleId);
			if (passiveSkillCdData == null)
			{
				passiveSkillCdData = new PassiveSkillCdData();
				OffRoleSkillCdMap[rolePassiveSkillInfo.RoleId] = passiveSkillCdData;
			}
			foreach (PassiveSkillInfo passiveSkillInfo in rolePassiveSkillInfo.PassiveSkillInfoList)
			{
				long skillCdEndTime = passiveSkillInfo.SkillCdEndTime;
				if (!((double)skillCdEndTime <= serverTimeStamp))
				{
					long skillId = passiveSkillInfo.SkillId;
					PassiveSkillCdInfo valueOrDefault = passiveSkillCdData.SkillCdInfoMap.GetValueOrDefault(skillId);
					if (valueOrDefault != null && num.HasValue)
					{
						valueOrDefault.SkillCdFinishStampMap.Remove(num.Value);
						valueOrDefault.SkillCdFinishStampMap[num.Value] = Time.Instance.FlowTime + ((double)skillCdEndTime - serverTimeStamp);
						valueOrDefault.UsedCountMap?.Remove(num.Value);
					}
					else
					{
						passiveSkillCdData.ServerSkillCd[skillId] = skillCdEndTime;
					}
				}
			}
		}
	}

	private (int? entityId, PassiveSkillCdData? skillCdData) FindSkillCdDataByRoleId(int roleId)
	{
		if (OffRoleSkillCdMap.TryGetValue(roleId, out PassiveSkillCdData value))
		{
			return (entityId: null, skillCdData: value);
		}
		foreach (var (num2, item) in EntitySkillCdMap)
		{
			EntityHandle handle = CharacterModel.Instance.GetHandle(num2);
			if (handle != null && handle.Valid)
			{
				CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
				if (component.IsRole() && component.GetPbDataId() == roleId)
				{
					return (entityId: num2, skillCdData: item);
				}
			}
		}
		return (entityId: null, skillCdData: null);
	}
}
