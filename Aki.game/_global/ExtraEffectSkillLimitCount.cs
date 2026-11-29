using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class ExtraEffectSkillLimitCount(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private string[]? SkillInfoIds;

	private int[]? SkillLimitCounts;

	private ETargetType TargetType;

	private List<int> TeamEntityIds = new List<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		SkillInfoIds = ((extraEffectParameters_.Length != 0) ? extraEffectParameters_[0].Split('#') : Array.Empty<string>());
		if (extraEffectParameters_.Length > 1)
		{
			string[] array = extraEffectParameters_[1].Split('#');
			SkillLimitCounts = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				SkillLimitCounts[i] = int.Parse(array[i]);
			}
		}
		else
		{
			SkillLimitCounts = Array.Empty<int>();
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
		BaseBuffComponent baseBuffComponent = GetEffectTarget().CheckGetComponent<BaseBuffComponent>();
		foreach (CharacterSkillCdComponent item in baseBuffComponent?.GetTargetComponents<CharacterSkillCdComponent>(EComponent.CharacterSkillCdComponent) ?? new List<CharacterSkillCdComponent>())
		{
			int num = SkillInfoIds?.Length ?? 0;
			int num2 = SkillLimitCounts?.Length ?? 0;
			int num3 = ((num < num2) ? num : num2);
			for (int i = 0; i < num3; i++)
			{
				int skillId = int.Parse(SkillInfoIds[i]);
				item.IsSkillInCd(skillId);
				item.SetLimitCount(skillId, SkillLimitCounts[i]);
			}
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		BaseBuffComponent baseBuffComponent = GetEffectTarget().CheckGetComponent<BaseBuffComponent>();
		foreach (CharacterSkillCdComponent item in baseBuffComponent?.GetTargetComponents<CharacterSkillCdComponent>(EComponent.CharacterSkillCdComponent) ?? new List<CharacterSkillCdComponent>())
		{
			if (SkillInfoIds != null)
			{
				string[] skillInfoIds = SkillInfoIds;
				for (int i = 0; i < skillInfoIds.Length; i++)
				{
					int skillId = int.Parse(skillInfoIds[i]);
					item.IsSkillInCd(skillId);
					item.SetLimitCount(skillId);
				}
			}
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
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
			int num = SkillInfoIds?.Length ?? 0;
			int num2 = SkillLimitCounts?.Length ?? 0;
			int num3 = ((num < num2) ? num : num2);
			for (int i = 0; i < num3; i++)
			{
				int skillId = int.Parse(SkillInfoIds[i]);
				characterSkillCdComponent?.IsSkillInCd(skillId);
				characterSkillCdComponent?.SetLimitCount(skillId, SkillLimitCounts[i]);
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
			if (SkillInfoIds != null)
			{
				string[] skillInfoIds = SkillInfoIds;
				for (int j = 0; j < skillInfoIds.Length; j++)
				{
					int skillId2 = int.Parse(skillInfoIds[j]);
					characterSkillCdComponent2?.IsSkillInCd(skillId2);
					characterSkillCdComponent2?.SetLimitCount(skillId2);
				}
			}
		}
		TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
	}
}
