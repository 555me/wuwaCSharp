using System;
using System.Collections.Generic;
using Aki.Protocol;

public class ExtraEffectDamageAccumulation : BuffEffect, IStaticVariableResetter
{
	public enum ETriggerType
	{
		Accumulated,
		Expired,
		Premature,
		Reduced
	}

	private float Accumulation;

	private static Dictionary<int, float>? _accumulationMap;

	private EAccumulationType AccumulationType;

	private EPassiveEffectGoalType GoalType;

	private long[] Ids = Array.Empty<long>();

	private int Triggers;

	private float Lower;

	private Nullable AttributeId;

	private static Dictionary<int, float> AccumulationMap => _accumulationMap;

	static ExtraEffectDamageAccumulation()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ExtraEffectDamageAccumulation(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		AccumulationType = (EAccumulationType)int.Parse(extraEffectParameters_[0]);
		GoalType = (EPassiveEffectGoalType)int.Parse(extraEffectParameters_[1]);
		string[] array = extraEffectParameters_[2].Split('#');
		Ids = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Ids[i] = long.Parse(array[i]);
		}
		string[] array2 = ((extraEffectParameters_.Length > 3) ? (extraEffectParameters_[3] ?? "") : "").Split('#');
		for (int j = 0; j < array2.Length; j++)
		{
			if (!string.IsNullOrEmpty(array2[j]))
			{
				Triggers |= 1 << int.Parse(array2[j]);
			}
		}
		string[] array3 = ((extraEffectParameters_.Length > 4) ? (extraEffectParameters_[4] ?? "") : "").Split('#');
		switch (array3.Length)
		{
		case 1:
			if (!string.IsNullOrEmpty(array3[0]))
			{
				Lower = float.Parse(array3[0]);
			}
			break;
		case 2:
			if (!string.IsNullOrEmpty(array3[0]))
			{
				AttributeId = (EAttributeType)int.Parse(array3[0]);
			}
			if (!string.IsNullOrEmpty(array3[1]))
			{
				Lower = float.Parse(array3[1]);
			}
			break;
		}
	}

	public override void OnCreated()
	{
		PreTriggerEffect(ETriggerType.Accumulated);
	}

	public override void OnRemoved(bool bPremature)
	{
		if (bPremature)
		{
			PreTriggerEffect(ETriggerType.Premature);
		}
		else
		{
			PreTriggerEffect(ETriggerType.Expired);
		}
	}

	public override void OnStackDecreased(int newCount, int oldCount, bool bPremature)
	{
		if (newCount < oldCount)
		{
			PreTriggerEffect(ETriggerType.Reduced);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (parameters.Length < 2 || !(parameters[0] is EAccumulationType eAccumulationType) || !(parameters[1] is DamageResult damageResult))
		{
			return null;
		}
		if (eAccumulationType != AccumulationType)
		{
			return null;
		}
		if (damageResult.Damage >= 0f)
		{
			return null;
		}
		Accumulation += 0f - damageResult.Damage;
		PreTriggerEffect(ETriggerType.Accumulated);
		return null;
	}

	public static void ApplyEffects(DamageResult damageResult, RequirementPayload requirements, BaseDamageComponent attacker, BaseDamageComponent victim)
	{
		BaseBuffComponent[] array = new BaseBuffComponent[2] { victim.OwnerBuffComponent, attacker.OwnerBuffComponent };
		for (int i = 0; i < array.Length; i++)
		{
			BaseBuffComponent baseBuffComponent = array[i];
			if (baseBuffComponent == null)
			{
				continue;
			}
			if (baseBuffComponent.IsRoleBuffComponent() && baseBuffComponent is RoleBuffComponent roleBuffComponent && roleBuffComponent.HasBuffAuthority())
			{
				PlayerBuffComponent formationBuffComp = roleBuffComponent.GetFormationBuffComp();
				BaseBuffComponent baseBuffComponent2 = array[1 - i];
				if (formationBuffComp?.BuffEffectManager != null && baseBuffComponent2 != null)
				{
					foreach (ExtraEffectDamageAccumulation item in formationBuffComp.BuffEffectManager.FilterById<ExtraEffectDamageAccumulation>(EExtraEffectId.DamageAccumulation))
					{
						if (item.Check(requirements, baseBuffComponent2))
						{
							item.Execute((EAccumulationType)i, damageResult);
						}
					}
				}
			}
			BaseBuffComponent baseBuffComponent3 = array[1 - i];
			if (baseBuffComponent.BuffEffectManager == null || baseBuffComponent3 == null)
			{
				continue;
			}
			foreach (ExtraEffectDamageAccumulation item2 in baseBuffComponent.BuffEffectManager.FilterById<ExtraEffectDamageAccumulation>(EExtraEffectId.DamageAccumulation))
			{
				if (item2.Check(requirements, baseBuffComponent3))
				{
					item2.Execute((EAccumulationType)i, damageResult);
				}
			}
		}
	}

	public static float GetAccumulation(int bulletEntityId)
	{
		float valueOrDefault = AccumulationMap.GetValueOrDefault(bulletEntityId, 0f);
		AccumulationMap.Remove(bulletEntityId);
		return valueOrDefault;
	}

	private bool CheckTriggeredType(ETriggerType triggerType)
	{
		return (Triggers & (1 << (int)triggerType)) != 0;
	}

	private void PreTriggerEffect(ETriggerType triggerType)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckTriggeredType(triggerType))
		{
			return;
		}
		if (triggerType == ETriggerType.Accumulated)
		{
			float num2;
			if (AttributeId.HasValue)
			{
				float num = Lower * 0.0001f;
				num2 = (OwnerEntity.GetComponent<BaseAttributeComponent>()?.GetBaseValue(AttributeId.Value) ?? 0f) * num;
			}
			else
			{
				num2 = Lower;
			}
			if (num2 < Accumulation)
			{
				TriggerEffect();
			}
		}
		else
		{
			TriggerEffect();
		}
	}

	private void TriggerEffect()
	{
		switch (GoalType)
		{
		case EPassiveEffectGoalType.Bullet:
			ExecuteAddBullets();
			break;
		case EPassiveEffectGoalType.Buff:
			ExecuteAddBuffs();
			break;
		}
		Accumulation = 0f;
	}

	private void ExecuteAddBuffs()
	{
		IActiveBuff buffByHandle = OwnerBuffComponent.GetBuffByHandle(ActiveHandleId);
		if (buffByHandle != null && buffByHandle.IsValid())
		{
			Entity? entity = OwnerBuffComponent.GetEntity();
			BaseBuffComponent baseBuffComponent = ((entity != null) ? entity.CheckGetComponent<BaseBuffComponent>() : null);
			for (int i = 0; i < Ids.Length; i++)
			{
				baseBuffComponent?.AddIterativeBuff(Ids[i], buffByHandle, null, isIterable: true, $"因为其它buff额外效果而移除（前置buff Id={BuffId}, handle={ActiveHandleId}）");
			}
		}
	}

	private void ExecuteAddBullets()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable initialTransform = OwnerEntity.GetComponent<CharacterActorComponent>()?.ActorTransform;
		WorldEntity worldEntity = InstigatorEntity?.Entity;
		if (!initialTransform.HasValue || worldEntity == null)
		{
			return;
		}
		long? messageId = Buff.MessageId;
		for (int i = 0; i < Ids.Length; i++)
		{
			for (int j = 0; j < 1; j++)
			{
				BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)worldEntity, Ids[i].ToString(), initialTransform, new BulletController.BulletCreateParams(), messageId);
				if (bulletEntity != null)
				{
					AccumulationMap[((ObjectBase)bulletEntity).Id] = Accumulation;
				}
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_accumulationMap = new Dictionary<int, float>();
	}

	public static void ResetStaticDefaultValue()
	{
		_accumulationMap = null;
	}
}
