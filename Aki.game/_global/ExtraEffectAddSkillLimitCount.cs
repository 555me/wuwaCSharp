using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class ExtraEffectAddSkillLimitCount(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public enum ETargetType
	{
		Owner,
		Instigator
	}

	private string[]? SkillInfoIds;

	private int[]? SkillLimitCounts;

	private ETargetType TargetType;

	private List<int> TeamEntityIds = new List<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		SkillInfoIds = extraEffectParameters_[0].Split('#');
		string[] array = extraEffectParameters_[1].Split('#');
		SkillLimitCounts = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			SkillLimitCounts[i] = int.Parse(array[i]);
		}
		switch ((ETargetType)((extraEffectParameters_.Length > 2) ? int.Parse(extraEffectParameters_[2]) : 0))
		{
		case ETargetType.Owner:
			TargetType = ETargetType.Owner;
			break;
		default:
			TargetType = ETargetType.Instigator;
			break;
		}
	}

	public override void OnCreated()
	{
		BaseBuffComponent component = GetEffectTarget().GetComponent<BaseBuffComponent>();
		foreach (CharacterSkillCdComponent item in component?.GetTargetComponents<CharacterSkillCdComponent>(EComponent.CharacterSkillCdComponent) ?? new List<CharacterSkillCdComponent>())
		{
			int num = SkillInfoIds.Length;
			if (SkillLimitCounts.Length < num)
			{
				num = SkillLimitCounts.Length;
			}
			for (int i = 0; i < num; i++)
			{
				int skillId = int.Parse(SkillInfoIds[i]);
				item.AddLimitCount(skillId, SkillLimitCounts[i]);
			}
		}
		if (component != null && component.IsTeamBuffComponent())
		{
			TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		BaseBuffComponent component = GetEffectTarget().GetComponent<BaseBuffComponent>();
		foreach (CharacterSkillCdComponent item in component?.GetTargetComponents<CharacterSkillCdComponent>(EComponent.CharacterSkillCdComponent) ?? new List<CharacterSkillCdComponent>())
		{
			int num = SkillInfoIds.Length;
			if (SkillLimitCounts.Length < num)
			{
				num = SkillLimitCounts.Length;
			}
			for (int i = 0; i < num; i++)
			{
				int skillId = int.Parse(SkillInfoIds[i]);
				item.AddLimitCount(skillId, -SkillLimitCounts[i]);
			}
		}
		if (component != null && component.IsTeamBuffComponent())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	private Entity GetEffectTarget()
	{
		return TargetType switch
		{
			ETargetType.Owner => ExactOwnerEntity, 
			_ => (Entity)(object)InstigatorEntity.Entity, 
		};
	}

	private void OnChangeTeam()
	{
		foreach (int newOrRemoveTeamEntityId in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(TeamEntityIds))
		{
			CharacterModel instance = CharacterModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? handle = instance.GetHandle(newOrRemoveTeamEntityId);
				if (handle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = handle.Entity;
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<CharacterSkillCdComponent>() : null);
				}
			}
			CharacterSkillCdComponent characterSkillCdComponent = (CharacterSkillCdComponent)obj;
			int num = SkillInfoIds.Length;
			if (SkillLimitCounts.Length < num)
			{
				num = SkillLimitCounts.Length;
			}
			for (int i = 0; i < num; i++)
			{
				int skillId = int.Parse(SkillInfoIds[i]);
				characterSkillCdComponent?.AddLimitCount(skillId, SkillLimitCounts[i]);
			}
		}
		foreach (int newOrRemoveTeamEntityId2 in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(TeamEntityIds, newEntity: false))
		{
			CharacterModel instance2 = CharacterModel.Instance;
			object obj2;
			if (instance2 == null)
			{
				obj2 = null;
			}
			else
			{
				EntityHandle? handle2 = instance2.GetHandle(newOrRemoveTeamEntityId2);
				if (handle2 == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity2 = handle2.Entity;
					obj2 = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<CharacterSkillCdComponent>() : null);
				}
			}
			CharacterSkillCdComponent characterSkillCdComponent2 = (CharacterSkillCdComponent)obj2;
			int num2 = SkillInfoIds.Length;
			if (SkillLimitCounts.Length < num2)
			{
				num2 = SkillLimitCounts.Length;
			}
			for (int j = 0; j < num2; j++)
			{
				int skillId2 = int.Parse(SkillInfoIds[j]);
				characterSkillCdComponent2?.AddLimitCount(skillId2, -SkillLimitCounts[j]);
			}
		}
		TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
	}
}
