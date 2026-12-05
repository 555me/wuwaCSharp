using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ConvertShieldAttribute(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private int? BuffHolderType;

	private int ShieldId;

	private EAttributeType AttributeId;

	private float CompareFactor;

	private float ConvertThreshold;

	private float ConvertLimit;

	private float ConvertMagnitude;

	private float ConvertRatio;

	private readonly Dictionary<Entity, int> EntityModifierMap = new Dictionary<Entity, int>();

	private readonly Dictionary<Entity, Action<float>> EntityShieldListenerMap = new Dictionary<Entity, Action<float>>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null)
		{
			BuffHolderType = ((extraEffectParameters_.Length != 0) ? int.Parse(extraEffectParameters_[0]) : 0);
			ShieldId = ((extraEffectParameters_.Length > 1) ? int.Parse(extraEffectParameters_[1]) : 0);
			AttributeId = (EAttributeType)((extraEffectParameters_.Length > 2) ? int.Parse(extraEffectParameters_[2]) : 0);
			CompareFactor = ((extraEffectParameters_.Length > 3) ? float.Parse(extraEffectParameters_[3]) : 0f);
			ConvertThreshold = ((extraEffectParameters_.Length > 4) ? float.Parse(extraEffectParameters_[4]) : 0f);
			ConvertLimit = ((extraEffectParameters_.Length > 5) ? float.Parse(extraEffectParameters_[5]) : 0f);
			ConvertMagnitude = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
			ConvertRatio = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnCreated()
	{
		BaseBuffComponent baseBuffComponent = ExactOwnerEntity.CheckGetComponent<BaseBuffComponent>();
		foreach (CharacterShieldComponent item in baseBuffComponent?.GetTargetComponents<CharacterShieldComponent>(EComponent.CharacterShieldComponent) ?? new List<CharacterShieldComponent>())
		{
			AddShieldListenerForEntity(((EntityComponent)item).Entity);
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	private void AddShieldListenerForEntity(Entity entity)
	{
		Action<float> action = (float shield) =>
		{
			OnShieldChanged(entity, shield);
		};
		EventSystem.Instance.AddWithTarget(entity, EEventName.CharShieldChange, action);
		EntityShieldListenerMap[entity] = action;
		AddShieldAttributeModifier(entity);
	}

	private void OnShieldChanged(Entity entity, float shield)
	{
		RemoveShieldAttributeModifier(entity);
		AddShieldAttributeModifier(entity);
	}

	private void AddShieldAttributeModifier(Entity inEntity)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		Entity val = (Entity)(object)((BuffHolderType == 0) ? ((WorldEntity?)(object)inEntity) : InstigatorEntity?.Entity);
		if (val == null)
		{
			return;
		}
		CharacterShieldComponent characterShieldComponent = val.CheckGetComponent<CharacterShieldComponent>();
		BaseAttributeComponent baseAttributeComponent = inEntity.CheckGetComponent<BaseAttributeComponent>();
		float num = characterShieldComponent?.GetShieldValue(ShieldId) ?? 0f;
		bool flag = num >= ConvertThreshold;
		float num2 = num;
		if (ConvertLimit > 0f)
		{
			num2 = Math.Min(num2, ConvertLimit);
		}
		if (CompareFactor > 0f)
		{
			float num3 = baseAttributeComponent?.GetCurrentValue((EAttributeType)(int)CompareFactor) ?? 0f;
			flag = num >= num3 * ConvertThreshold * 0.0001f;
			if (ConvertLimit > 0f)
			{
				num2 = Math.Min(num, num3 * ConvertLimit * 0.0001f);
			}
		}
		float num4 = num2 * ConvertRatio * 0.0001f + ConvertMagnitude;
		if (flag && num4 != 0f)
		{
			int value = baseAttributeComponent?.AddModifier(AttributeId, new CharacterAttributeTypes.AttributeModifier
			{
				Type = ECalculationPolicyType.AddValue,
				Value1 = num4
			}) ?? 0;
			EntityModifierMap[inEntity] = value;
		}
	}

	private void RemoveShieldAttributeModifier(Entity inEntity)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (EntityModifierMap.TryGetValue(inEntity, out var value) && value != 0)
		{
			inEntity.CheckGetComponent<BaseAttributeComponent>()?.RemoveModifier(AttributeId, value);
			EntityModifierMap.Remove(inEntity);
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		BaseBuffComponent baseBuffComponent = ExactOwnerEntity.CheckGetComponent<BaseBuffComponent>();
		foreach (CharacterShieldComponent item in baseBuffComponent?.GetTargetComponents<CharacterShieldComponent>(EComponent.CharacterShieldComponent) ?? new List<CharacterShieldComponent>())
		{
			Entity entity = ((EntityComponent)item).Entity;
			if (EntityShieldListenerMap.TryGetValue(entity, out Action<float> value))
			{
				EventSystem.Instance.RemoveWithTarget(entity, EEventName.CharShieldChange, value);
			}
			RemoveShieldAttributeModifier(entity);
			EntityShieldListenerMap.Remove(entity);
		}
		if (EntityShieldListenerMap.Count > 0)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, (baseBuffComponent != null) ? ((EntityComponent)baseBuffComponent).Entity : null, "额外效果ConvertShieldAttribute有遗留的监听未释放", default(ReadOnlySpan<(string, object)>));
			foreach (KeyValuePair<Entity, Action<float>> item2 in EntityShieldListenerMap)
			{
				EventSystem.Instance.RemoveWithTarget(item2.Key, EEventName.CharShieldChange, item2.Value);
			}
		}
		EntityShieldListenerMap.Clear();
		EntityModifierMap.Clear();
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	private void OnChangeTeam()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<Entity, Action<float>> item in EntityShieldListenerMap)
		{
			list.Add(((ObjectBase)item.Key).Id);
		}
		foreach (int newOrRemoveTeamEntityId in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(list))
		{
			WorldEntity worldEntity = CharacterModel.Instance?.GetHandle(newOrRemoveTeamEntityId)?.Entity;
			if (worldEntity != null)
			{
				AddShieldListenerForEntity((Entity)(object)worldEntity);
			}
		}
		foreach (int newOrRemoveTeamEntityId2 in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(list, newEntity: false))
		{
			WorldEntity worldEntity2 = CharacterModel.Instance?.GetHandle(newOrRemoveTeamEntityId2)?.Entity;
			if (worldEntity2 != null)
			{
				if (EntityShieldListenerMap.TryGetValue((Entity)(object)worldEntity2, out Action<float> value))
				{
					EventSystem.Instance.RemoveWithTarget(worldEntity2, EEventName.CharShieldChange, value);
				}
				RemoveShieldAttributeModifier((Entity)(object)worldEntity2);
				EntityShieldListenerMap.Remove((Entity)(object)worldEntity2);
			}
		}
	}
}
