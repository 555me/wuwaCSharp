using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class ModifyBuffDurationOrPeriod(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected long[] InvolvedBuffIds = Array.Empty<long>();

	protected float DurationRate;

	protected float PeriodRate;

	private List<int> TeamEntityIds = new List<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		DurationRate = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
		PeriodRate = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			string[] array = extraEffectParameters_[0].Split('#');
			InvolvedBuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				InvolvedBuffIds[i] = long.Parse(array[i].Trim());
			}
		}
	}

	public override void OnCreated()
	{
		BaseBuffComponent baseBuffComponent = ExactOwnerEntity.CheckGetComponent<BaseBuffComponent>();
		foreach (BaseBuffComponent item in baseBuffComponent?.GetTargetComponents<BaseBuffComponent>(EComponent.BaseBuffComponent) ?? new List<BaseBuffComponent>())
		{
			if (item != null && (DurationRate != 0f || PeriodRate != 0f))
			{
				long[] involvedBuffIds = InvolvedBuffIds;
				foreach (long targetBuffId in involvedBuffIds)
				{
					item.AddBuffTimeModifier(targetBuffId, ActiveHandleId, PeriodRate, DurationRate, asInstigator: false);
				}
			}
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		BaseBuffComponent baseBuffComponent = ExactOwnerEntity.CheckGetComponent<BaseBuffComponent>();
		foreach (BaseBuffComponent item in baseBuffComponent?.GetTargetComponents<BaseBuffComponent>(EComponent.BaseBuffComponent) ?? new List<BaseBuffComponent>())
		{
			if (item != null)
			{
				long[] involvedBuffIds = InvolvedBuffIds;
				foreach (long targetBuffId in involvedBuffIds)
				{
					item.RemoveBuffTimeModifier(targetBuffId, ActiveHandleId, asInstigator: false);
				}
			}
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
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
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseBuffComponent>() : null);
				}
			}
			BaseBuffComponent baseBuffComponent = (BaseBuffComponent)obj;
			if (baseBuffComponent != null && (DurationRate != 0f || PeriodRate != 0f))
			{
				long[] involvedBuffIds = InvolvedBuffIds;
				foreach (long targetBuffId in involvedBuffIds)
				{
					baseBuffComponent.AddBuffTimeModifier(targetBuffId, ActiveHandleId, PeriodRate, DurationRate, asInstigator: false);
				}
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
					obj2 = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<BaseBuffComponent>() : null);
				}
			}
			BaseBuffComponent baseBuffComponent2 = (BaseBuffComponent)obj2;
			if (baseBuffComponent2 != null)
			{
				long[] involvedBuffIds = InvolvedBuffIds;
				foreach (long targetBuffId2 in involvedBuffIds)
				{
					baseBuffComponent2.RemoveBuffTimeModifier(targetBuffId2, ActiveHandleId, asInstigator: false);
				}
			}
		}
		TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
	}

	public override string GetDebugEffectString()
	{
		BaseBuffComponent baseBuffComponent = ExactOwnerEntity.CheckGetComponent<BaseBuffComponent>();
		return string.Concat(string.Concat(((baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent()) ? "编队buff" : "非编队buff") + "修改buff" + string.Join(",", InvolvedBuffIds), $" 持续时间{((DurationRate >= 0f) ? "+" : "")}{(double)DurationRate * 0.01:F1}%"), $" 周期{((DurationRate >= 0f) ? "+" : "")}{(double)PeriodRate * 0.01:F1}%");
	}
}
