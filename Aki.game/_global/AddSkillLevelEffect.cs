using System;
using System.Collections.Generic;
using Aki.Config;

public class AddSkillLevelEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public Dictionary<int, int> AddLevelMap = new Dictionary<int, int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		AddLevelMap.Clear();
		if (extraEffectParameters_ == null)
		{
			return;
		}
		string[] array = extraEffectParameters_;
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			if (array2.Length >= 2)
			{
				int key = int.Parse(array2[0]);
				int value = int.Parse(array2[1]);
				AddLevelMap[key] = value;
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (parameters.Length == 0)
		{
			return 0;
		}
		int key = (int)parameters[0];
		return AddLevelMap.GetValueOrDefault(key, 0);
	}

	public static int ApplyEffects(Entity ownerEntity, Skill skill, int skillLevel)
	{
		BaseBuffComponent component = ownerEntity.GetComponent<BaseBuffComponent>();
		if (component == null)
		{
			return skillLevel;
		}
		ExtraEffectManager buffEffectManager = component.BuffEffectManager;
		if (buffEffectManager == null)
		{
			return skillLevel;
		}
		int num = skillLevel;
		int skillType = skill.SkillType;
		foreach (AddSkillLevelEffect item in buffEffectManager.FilterById<AddSkillLevelEffect>(EExtraEffectId.AddSkillLevel))
		{
			if (item.Check(new Partial_RequirementPayload(), component))
			{
				num += (int)(item.Execute(skillType) ?? ((object)0));
			}
		}
		if (component.IsRoleBuffComponent() && component is RoleBuffComponent roleBuffComponent && roleBuffComponent.HasBuffAuthority())
		{
			PlayerBuffComponent formationBuffComp = roleBuffComponent.GetFormationBuffComp();
			if (formationBuffComp?.BuffEffectManager != null)
			{
				foreach (AddSkillLevelEffect item2 in formationBuffComp.BuffEffectManager.FilterById<AddSkillLevelEffect>(EExtraEffectId.AddSkillLevel))
				{
					num += (int)(item2.Execute(skillType) ?? ((object)0));
				}
			}
		}
		int val = ConfigCommonParamById.GetIntConfig("MaxSkillCalcLvl") ?? int.MaxValue;
		return Math.Min(num, val);
	}

	public override string GetDebugEffectString()
	{
		string text = "";
		foreach (KeyValuePair<int, int> item in AddLevelMap)
		{
			text += $"技能类型:{item.Key}增加技能等级{item.Value}\n";
		}
		return text;
	}
}
