using System;
using Aki.Protocol;

public abstract class ModifierCalculator(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : SnapModifyBuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public ESnapCalculateType CalculationPolicy;

	public EAttributeType RefAttrId;

	public EAttributeRefType RefValueType;

	public long[] StackParam = new long[0];

	public ESnapAttributeSourceType RefTargetType = ESnapAttributeSourceType.Attacker;

	public float AttributeThreshold;

	public float ModifierMax;

	public float RefParam1;

	public float RefParam2;

	private float GetAttrValueWithThreshold(SnapshotPayload snapshots, EAttributeType attrId, EAttributeRefType attributeType, ESnapAttributeSourceType targetType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (AttributeThreshold > 0f)
		{
			return Math.Max(GetAttrValue(snapshots, attrId, attributeType, targetType) - AttributeThreshold, 0f);
		}
		return GetAttrValue(snapshots, attrId, attributeType, targetType);
	}

	protected float CalculateValue(SnapshotPayload snapshots)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		float num = RefParam1;
		if (StackParam.Length != 0 && StackParam[0] == 1)
		{
			num *= (float)(Buff?.StackCount ?? 1);
		}
		else if (StackParam.Length != 0 && StackParam[0] == 2)
		{
			num *= (float)(((StackParam[1] == 0L) ? snapshots.Attacker : snapshots.Target)?.OwnerBuffComponent?.GetBuffTotalStackById(StackParam[2]) ?? 1);
		}
		float refParam = RefParam2;
		float num2 = 0f;
		switch (CalculationPolicy)
		{
		case ESnapCalculateType.Add:
			num2 = num;
			break;
		case ESnapCalculateType.AddPerTenThousand:
		{
			float num4 = num * 0.0001f;
			num2 = GetAttrValueWithThreshold(snapshots, RefAttrId, RefValueType, RefTargetType) * num4;
			break;
		}
		case ESnapCalculateType.AddAttributeMultiPerTenThousand:
		{
			float num3 = num * 0.0001f;
			num2 = GetAttrValueWithThreshold(snapshots, RefAttrId, RefValueType, RefTargetType) * num3 + refParam;
			break;
		}
		}
		if (ModifierMax > 0f && num2 > ModifierMax)
		{
			num2 = ModifierMax;
		}
		return num2;
	}
}
