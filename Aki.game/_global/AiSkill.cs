using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class AiSkill
{
	private readonly AiController AiController;

	public Nullable BaseSkill;

	public readonly Dictionary<int, AiSkillInfos> SkillInfos = new Dictionary<int, AiSkillInfos>();

	public readonly Dictionary<int, AiSkillPrecondition> SkillPreconditionMap = new Dictionary<int, AiSkillPrecondition>();

	public readonly Dictionary<int, FGameplayTag> PreconditionTagMap = new Dictionary<int, FGameplayTag>();

	private readonly Dictionary<int, float> ChangedSkillWeights = new Dictionary<int, float>();

	public readonly HashSet<int> ActiveSkillGroup = new HashSet<int>();

	public AiSkill(AiController aiController)
	{
		AiController = aiController;
	}

	public void ActivateSkillGroup(int skillGroupIndex, bool activate)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (skillGroupIndex < 0)
		{
			return;
		}
		AiBaseSkill value = BaseSkill.Value;
		if (skillGroupIndex < value.RandomSkillsLength)
		{
			if (activate)
			{
				ActiveSkillGroup.Add(skillGroupIndex);
			}
			else
			{
				ActiveSkillGroup.Remove(skillGroupIndex);
			}
		}
	}

	public void AddSkillCd(int skillInfoId, float cdAdd)
	{
		AiController.AddCoolDownTime(skillInfoId, cdAdd);
	}

	public bool CanActivate(int skillInfoId)
	{
		return AiController.GetCoolDownReady(skillInfoId);
	}

	public void SetSkillCdFromNow(int? skillInfoId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (skillInfoId.HasValue && SkillInfos.TryGetValue(skillInfoId.Value, out var value))
		{
			AiController aiController = AiController;
			int value2 = skillInfoId.Value;
			MathUtils instance = MathUtils.Instance;
			FloatRange value3 = value.SkillCdRange.Value;
			double num = value3.Min;
			value3 = value.SkillCdRange.Value;
			aiController.AddCoolDownTime(value2, instance.GetRandomRange(num, (double)value3.Max));
		}
	}

	public float GetSkillWeight(int skillInfoId)
	{
		if (ChangedSkillWeights.TryGetValue(skillInfoId, out var value))
		{
			return value;
		}
		if (!SkillInfos.TryGetValue(skillInfoId, out var value2))
		{
			return 0f;
		}
		return value2.SkillWeight;
	}

	public void ChangeSkillWeight(int skillInfoId, float weight)
	{
		if (weight > 0f)
		{
			ChangedSkillWeights[skillInfoId] = weight;
		}
		else
		{
			ChangedSkillWeights.Remove(skillInfoId);
		}
	}

	public void InitTagMap()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		PreconditionTagMap.Clear();
		foreach (KeyValuePair<int, AiSkillPrecondition> item in SkillPreconditionMap)
		{
			AiSkillPrecondition value = item.Value;
			if (!string.IsNullOrEmpty(value.NeedTag))
			{
				value = item.Value;
				Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName(value.NeedTag);
				if (gameplayTagByName.HasValue)
				{
					PreconditionTagMap[item.Key] = gameplayTagByName.Value;
				}
			}
		}
	}

	public string GetCdDebugString()
	{
		string text = "";
		double num = (GameModeModel.Instance.IsMulti ? TimeUtil.Instance.GetServerTimeStamp() : Time.Instance.WorldTime);
		foreach (KeyValuePair<int, (double, bool)> aiCoolDown in AiController.AiCoolDownList)
		{
			int key = aiCoolDown.Key;
			double item = aiCoolDown.Value.Item1;
			text = text + "\n\t\t\t" + key + " : " + MathF.Max(0f, (float)(item - num));
		}
		return text;
	}
}
