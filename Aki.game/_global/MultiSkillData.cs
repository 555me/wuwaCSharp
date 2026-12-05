using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class MultiSkillData
{
	public Dictionary<long, MultiSkillInfo> MultiSkillInfoMap = new Dictionary<long, MultiSkillInfo>();

	public List<MultiSkillInfo> MultiSkillInfos = new List<MultiSkillInfo>();

	public int EntityId;

	public int VisionEntityId;

	public void Init(int entityId, int visionEntityId = 0)
	{
		EntityId = entityId;
		VisionEntityId = visionEntityId;
	}

	public bool IsMultiSkill(SSkillInfo skillInfo)
	{
		return skillInfo.CooldownConfig.SectionCount > 1;
	}

	public bool CanStartMultiSkill(Skill skill)
	{
		int skillId = skill.SkillId;
		MultiSkillInfo valueOrDefault = MultiSkillInfoMap.GetValueOrDefault(skillId);
		SSkillCooldownInfo cooldownConfig = skill.SkillInfo.CooldownConfig;
		if (valueOrDefault == null)
		{
			if (cooldownConfig.SectionCount - cooldownConfig.SectionRemaining != 1)
			{
				return false;
			}
			return true;
		}
		if (!valueOrDefault.NextSkillId.HasValue || valueOrDefault.NextSkillId == 0)
		{
			if (valueOrDefault.FirstSkillId != skillId)
			{
				return false;
			}
			return true;
		}
		if (valueOrDefault.NextSkillId != skillId)
		{
			return false;
		}
		if (valueOrDefault.RemainingStartTime > 0.0)
		{
			return false;
		}
		return true;
	}

	public bool StartMultiSkill(Skill skill, bool bCheck = true)
	{
		if (bCheck && !CanStartMultiSkill(skill))
		{
			return false;
		}
		int skillId = skill.SkillId;
		SSkillCooldownInfo cooldownConfig = skill.SkillInfo.CooldownConfig;
		if (!MultiSkillInfoMap.TryGetValue(skillId, out MultiSkillInfo value))
		{
			value = new MultiSkillInfo();
			value.FirstSkillId = skillId;
			MultiSkillInfoMap[skillId] = value;
			MultiSkillInfos.Add(value);
		}
		value.CurSkillId = skillId;
		value.NextSkillId = (int)cooldownConfig.NextSkillId;
		value.IsReset = cooldownConfig.IsReset;
		value.IsResetOnChangeRole = cooldownConfig.IsResetOnChangeRole;
		if (value.NextSkillId == 0)
		{
			DispatchMultiSkillIdChangedEvent(value);
			return true;
		}
		value.StartTime = cooldownConfig.StartTime;
		value.MultiSkillStartStamp = Time.Instance.FlowTime + (double)(cooldownConfig.StartTime * (float)TimeUtil.Instance.InverseMillisecond);
		value.StopTime = cooldownConfig.StopTime;
		value.MultiSkillStopStamp = Time.Instance.FlowTime + (double)(cooldownConfig.StopTime * (float)TimeUtil.Instance.InverseMillisecond);
		MultiSkillInfoMap[value.NextSkillId.Value] = value;
		StartNextSkillTimer(value);
		DispatchMultiSkillIdChangedEvent(value);
		return true;
	}

	private void RemoveTimers(MultiSkillInfo info)
	{
		if (info.MultiSkillStartTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(info.MultiSkillStartTimer);
			info.MultiSkillStartTimer = null;
		}
		if (info.MultiSkillStopTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(info.MultiSkillStopTimer);
			info.MultiSkillStopTimer = null;
		}
	}

	public void InitMultiSkillInfo(Dictionary<int, Skill> skills)
	{
		foreach (KeyValuePair<int, Skill> skill in skills)
		{
			int key = skill.Key;
			SSkillInfo skillInfo = skill.Value.SkillInfo;
			if ((UnrealScriptStructProxy)(object)skillInfo == (UnrealScriptStructProxy)null || skillInfo.CooldownConfig.SectionCount == 0)
			{
				continue;
			}
			SSkillCooldownInfo cooldownConfig = skillInfo.CooldownConfig;
			if (cooldownConfig.SectionCount - cooldownConfig.SectionRemaining != 1)
			{
				continue;
			}
			MultiSkillInfo multiSkillInfo = new MultiSkillInfo();
			multiSkillInfo.FirstSkillId = key;
			MultiSkillInfoMap[key] = multiSkillInfo;
			MultiSkillInfos.Add(multiSkillInfo);
			int num = (int)cooldownConfig.NextSkillId;
			int num2 = cooldownConfig.SectionCount - 1;
			while (num2 > 0)
			{
				num2--;
				if (!skills.TryGetValue(num, out Skill value))
				{
					break;
				}
				MultiSkillInfoMap[num] = multiSkillInfo;
				num = (int)(value?.SkillInfo?.CooldownConfig.NextSkillId).GetValueOrDefault();
				if (num == 0)
				{
					break;
				}
			}
		}
	}

	private void StartNextSkillTimer(MultiSkillInfo info)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		RemoveTimers(info);
		if (info.StartTime > 0f)
		{
			info.MultiSkillStartTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
			{
				info.MultiSkillStartStamp = 0.0;
				DispatchMultiSkillEnableEvent(info);
				info.MultiSkillStartTimer = null;
			}), info.StartTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
		if (info.StopTime > 0f)
		{
			info.MultiSkillStopTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
			{
				info.MultiSkillStopStamp = 0.0;
				info.NextSkillId = 0;
				DispatchMultiSkillIdChangedEvent(info);
				info.MultiSkillStopTimer = null;
			}), info.StopTime * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
		}
	}

	private void AheadFinishMultiSkill(MultiSkillInfo info, string reason)
	{
		info.NextSkillId = 0;
		info.MultiSkillStartStamp = 0.0;
		info.MultiSkillStopStamp = 0.0;
		DispatchMultiSkillIdChangedEvent(info);
		RemoveTimers(info);
	}

	public void ResetMultiSkills(int skillId, bool ignoreIsReset = false)
	{
		if (MultiSkillInfoMap.TryGetValue(skillId, out MultiSkillInfo value) && (value.IsReset || ignoreIsReset) && value.NextSkillId.HasValue && value.CurSkillId == skillId)
		{
			AheadFinishMultiSkill(value, "多段技能被打断");
		}
	}

	public void ResetOnChangeRole()
	{
		foreach (MultiSkillInfo multiSkillInfo in MultiSkillInfos)
		{
			if (multiSkillInfo.IsResetOnChangeRole)
			{
				AheadFinishMultiSkill(multiSkillInfo, "换人时清理所有多段技能");
			}
		}
	}

	public void ClearAllSkill()
	{
		foreach (MultiSkillInfo multiSkillInfo in MultiSkillInfos)
		{
			if (multiSkillInfo.NextSkillId != 0)
			{
				AheadFinishMultiSkill(multiSkillInfo, "清理所有多段技能");
			}
		}
	}

	public long GetNextMultiSkillId(int skillId)
	{
		if (!MultiSkillInfoMap.TryGetValue(skillId, out MultiSkillInfo value))
		{
			return skillId;
		}
		if (!value.NextSkillId.HasValue || value.NextSkillId.Value == 0)
		{
			return value.FirstSkillId;
		}
		return value.NextSkillId.Value;
	}

	public MultiSkillInfo? GetMultiSkillInfo(int skillId)
	{
		return MultiSkillInfoMap.GetValueOrDefault(skillId);
	}

	private void DispatchMultiSkillIdChangedEvent(MultiSkillInfo info)
	{
		EventSystem.Instance.Emit(EEventName.OnMultiSkillIdChanged, EntityId, info, VisionEntityId);
	}

	private void DispatchMultiSkillEnableEvent(MultiSkillInfo info)
	{
		EventSystem.Instance.Emit(EEventName.OnMultiSkillEnable, EntityId, info, VisionEntityId);
	}
}
