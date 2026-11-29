using System;
using Aki.Protocol;

public class ExtraEffectDamageAugment : BuffEffect
{
	private EAttributeType AttrId;

	private float RefParam1;

	private float RefParam2;

	private EAttributeRefType RefValueType;

	public ExtraEffectDamageAugment(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		float[] extraEffectGrowParameters = parameters.ExtraEffectGrowParameters1;
		float[] extraEffectGrowParameters2 = parameters.ExtraEffectGrowParameters2;
		int level = Level;
		AttrId = (EAttributeType)int.Parse(extraEffectParameters_[0]);
		RefValueType = (EAttributeRefType)int.Parse(extraEffectParameters_[1]);
		RefParam1 = AbilityUtils.GetLevelValue(extraEffectGrowParameters, level, 0f);
		RefParam2 = AbilityUtils.GetLevelValue(extraEffectGrowParameters2, level, 0f);
	}

	public override object? OnExecute(params object[] parameters)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		EAttributeType attrId = AttrId;
		EntityHandle? instigatorEntity = InstigatorEntity;
		object obj;
		if (instigatorEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = instigatorEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseAttributeComponent>() : null);
		}
		BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)obj;
		float refParam = RefParam1;
		float refParam2 = RefParam2;
		float num = refParam * 0.0001f;
		float num2 = 0f;
		switch (RefValueType)
		{
		case EAttributeRefType.BaseValue:
			num2 = baseAttributeComponent.GetBaseValue(attrId);
			break;
		case EAttributeRefType.CurrentValue:
			num2 = baseAttributeComponent.GetCurrentValue(attrId);
			break;
		}
		return Math.Max(num2 * num + refParam2, 0f);
	}

	public static float ApplyEffects(RequirementPayload requirements, SnapshotPayload snapshots)
	{
		CharacterBuffComponent? ownerBuffComponent = snapshots.Attacker.OwnerBuffComponent;
		CharacterBuffComponent ownerBuffComponent2 = snapshots.Target.OwnerBuffComponent;
		float num = 0f;
		foreach (ExtraEffectDamageAugment item in ownerBuffComponent.BuffEffectManager.FilterById<ExtraEffectDamageAugment>(EExtraEffectId.DamageAugment))
		{
			if (item.Check(requirements, ownerBuffComponent2))
			{
				num += (float)(item.Execute() ?? ((object)0f));
			}
		}
		return num;
	}
}
