using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ModifyToughReduce(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected float ModifyRate;

	protected Dictionary<int, int> EntityModifierMap = new Dictionary<int, int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			ModifyRate = float.Parse(extraEffectParameters_[0]);
		}
	}

	public override void OnCreated()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent baseBuffComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		foreach (BaseAttributeComponent item in baseBuffComponent?.GetTargetComponents<BaseAttributeComponent>(EComponent.BaseAttributeComponent) ?? new List<BaseAttributeComponent>())
		{
			if (item != null)
			{
				Entity entity = ((EntityComponent)item).Entity;
				int value = item.AddModifier((EAttributeType)88, new CharacterAttributeTypes.AttributeModifier
				{
					Type = ECalculationPolicyType.AdvancedMultiplyMagnitude1,
					Value1 = ModifyRate
				});
				EntityModifierMap[((ObjectBase)entity).Id] = value;
			}
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		foreach (KeyValuePair<int, int> item in EntityModifierMap)
		{
			CharacterModel instance = CharacterModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? handle = instance.GetHandle(item.Key);
				if (handle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = handle.Entity;
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseAttributeComponent>() : null);
				}
			}
			((BaseAttributeComponent)obj)?.RemoveModifier((EAttributeType)88, item.Value);
		}
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent obj2 = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		if (obj2 != null && obj2.IsTeamBuffComponent())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
		EntityModifierMap.Clear();
	}

	private void OnChangeTeam()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in EntityModifierMap)
		{
			list.Add(item.Key);
		}
		foreach (int newOrRemoveTeamEntityId in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(list))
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
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseAttributeComponent>() : null);
				}
			}
			BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)obj;
			if (baseAttributeComponent != null)
			{
				int value = baseAttributeComponent.AddModifier((EAttributeType)88, new CharacterAttributeTypes.AttributeModifier
				{
					Type = ECalculationPolicyType.AdvancedMultiplyMagnitude1,
					Value1 = ModifyRate
				});
				EntityModifierMap[newOrRemoveTeamEntityId] = value;
			}
		}
		foreach (int newOrRemoveTeamEntityId2 in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(list, newEntity: false))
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
					obj2 = ((entity2 != null) ? ((Entity)entity2).CheckGetComponent<BaseAttributeComponent>() : null);
				}
			}
			BaseAttributeComponent baseAttributeComponent2 = (BaseAttributeComponent)obj2;
			if (baseAttributeComponent2 != null && EntityModifierMap.TryGetValue(newOrRemoveTeamEntityId2, out var value2))
			{
				baseAttributeComponent2.RemoveModifier((EAttributeType)88, value2);
			}
			EntityModifierMap.Remove(newOrRemoveTeamEntityId2);
		}
	}

	public override string GetDebugEffectString()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent baseBuffComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		return $"{((baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent()) ? "编队buff" : "非编队buff")},修改韧性扣减率{ModifyRate * 100f:F1}%";
	}
}
