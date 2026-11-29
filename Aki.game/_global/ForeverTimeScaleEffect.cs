using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class ForeverTimeScaleEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected int Priority;

	protected float InitTimeScale;

	protected float BuffStackTimeScale;

	private List<int> TeamEntityIds = new List<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null)
		{
			if (extraEffectParameters_.Length > 1)
			{
				Priority = int.Parse(extraEffectParameters_[1]);
			}
			if (extraEffectParameters_.Length > 2)
			{
				InitTimeScale = float.Parse(extraEffectParameters_[2]);
			}
			if (extraEffectParameters_.Length > 3)
			{
				BuffStackTimeScale = float.Parse(extraEffectParameters_[3]);
			}
		}
	}

	public override void OnCreated()
	{
		UpdateTimeScale();
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent obj = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		if (obj != null && obj.IsTeamBuffComponent())
		{
			TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override void OnStackDecreased(int newCount, int oldCount, bool bPremature)
	{
		UpdateTimeScale();
	}

	public override void OnStackIncreased(int newCount, int oldCount, long? instigatorId)
	{
		UpdateTimeScale();
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent baseBuffComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		foreach (BaseFrozenComponent item in baseBuffComponent?.GetTargetComponents<BaseFrozenComponent>(EComponent.BaseFrozenComponent) ?? new List<BaseFrozenComponent>())
		{
			item.RemoveForeverTimeScale(ActiveHandleId);
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	private void UpdateTimeScale()
	{
		float timeDilation = InitTimeScale + BuffStackTimeScale * (float)(Buff?.StackCount ?? 1);
		Entity? exactOwnerEntity = ExactOwnerEntity;
		foreach (BaseFrozenComponent item in ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null)?.GetTargetComponents<BaseFrozenComponent>(EComponent.BaseFrozenComponent) ?? new List<BaseFrozenComponent>())
		{
			item.SetForeverTimeScale(ActiveHandleId, Priority, timeDilation);
		}
	}

	private void OnChangeTeam()
	{
		List<int> newOrRemoveTeamEntityIds = BaseBuffComponent.GetNewOrRemoveTeamEntityIds(TeamEntityIds);
		float timeDilation = ((newOrRemoveTeamEntityIds.Count > 0) ? (InitTimeScale + BuffStackTimeScale * (float)(Buff?.StackCount ?? 1)) : 0f);
		foreach (int item in newOrRemoveTeamEntityIds)
		{
			CharacterModel instance = CharacterModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? handle = instance.GetHandle(item);
				if (handle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = handle.Entity;
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseFrozenComponent>() : null);
				}
			}
			((BaseFrozenComponent)obj)?.SetForeverTimeScale(ActiveHandleId, Priority, timeDilation);
		}
		foreach (int newOrRemoveTeamEntityId in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(TeamEntityIds, newEntity: false))
		{
			CharacterModel instance2 = CharacterModel.Instance;
			object obj2;
			if (instance2 == null)
			{
				obj2 = null;
			}
			else
			{
				EntityHandle? handle2 = instance2.GetHandle(newOrRemoveTeamEntityId);
				if (handle2 == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity2 = handle2.Entity;
					obj2 = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<BaseFrozenComponent>() : null);
				}
			}
			((BaseFrozenComponent)obj2)?.RemoveForeverTimeScale(ActiveHandleId);
		}
		TeamEntityIds = BaseBuffComponent.GetCurrentEntityIds();
	}

	public override string GetDebugEffectString()
	{
		return $"设置时间膨胀 初始倍率{InitTimeScale} + buff层数{Buff?.StackCount} * 层数变更系数{BuffStackTimeScale}";
	}
}
