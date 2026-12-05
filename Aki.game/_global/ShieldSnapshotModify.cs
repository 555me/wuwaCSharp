using System;
using System.Collections.Generic;
using Aki.Protocol;

public class ShieldSnapshotModify : SnapModifyBuffEffect
{
	public int? BuffHolderType;

	public int ShieldId;

	public EAttributeType AttributeId;

	public int CompareFactor;

	public float ConvertThreshold;

	public float ConvertLimit;

	public float ConvertMagnitude;

	public float ConvertRatio;

	public ShieldSnapshotModify(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		float[] extraEffectGrowParameters = parameters.ExtraEffectGrowParameters1;
		float[] extraEffectGrowParameters2 = parameters.ExtraEffectGrowParameters2;
		TargetType = (ESnapTargetType)int.Parse(extraEffectParameters_[0]);
		BuffHolderType = int.Parse(extraEffectParameters_[1]);
		ShieldId = int.Parse(extraEffectParameters_[2]);
		AttributeId = (EAttributeType)int.Parse(extraEffectParameters_[3]);
		CompareFactor = int.Parse(extraEffectParameters_[4]);
		ConvertThreshold = float.Parse(extraEffectParameters_[5]);
		ConvertLimit = float.Parse(extraEffectParameters_[6]);
		ConvertMagnitude = AbilityUtils.GetLevelValue(extraEffectGrowParameters, Level, 0f);
		ConvertRatio = AbilityUtils.GetLevelValue(extraEffectGrowParameters2, Level, 0f);
		NeedCheckCritical = false;
		for (int i = 0; i < RequireAndLimits.Requirements.Length; i++)
		{
			if (RequireAndLimits.Requirements[i].Type == EExtraEffectRequire.ShouldCritical)
			{
				NeedCheckCritical = true;
				break;
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (parameters.Length < 2)
		{
			return false;
		}
		OnExecuteSnap((Dictionary<EAttributeType, float>)parameters[0], (SnapshotPayload)parameters[1]);
		return true;
	}

	protected override void OnExecuteSnap(Dictionary<EAttributeType, float> resultMap, SnapshotPayload snapshots)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		float num = (resultMap.TryGetValue(AttributeId, out var value) ? value : 0f);
		Entity val = (Entity)(object)((BuffHolderType == 0) ? ((WorldEntity?)(object)OwnerEntity) : InstigatorEntity?.Entity);
		if (val == null)
		{
			return;
		}
		float num2 = val.GetComponent<CharacterShieldComponent>()?.GetShieldValue(ShieldId) ?? 0f;
		bool flag = num2 >= ConvertThreshold;
		float num3 = num2;
		if (ConvertLimit > 0f)
		{
			num3 = Math.Min(num3, ConvertLimit);
		}
		if (CompareFactor > 0)
		{
			ESnapAttributeSourceType targetType = ((BuffHolderType == 0) ? ESnapAttributeSourceType.BuffHolder : ESnapAttributeSourceType.BuffMaker);
			float attrValue = GetAttrValue(snapshots, (EAttributeType)CompareFactor, EAttributeRefType.CurrentValue, targetType);
			flag = num2 >= attrValue * ConvertThreshold * 0.0001f;
			if (ConvertLimit > 0f)
			{
				num3 = Math.Min(num2, attrValue * ConvertLimit * 0.0001f);
			}
		}
		if (flag)
		{
			float num4 = num3 * ConvertRatio * 0.0001f + ConvertMagnitude;
			resultMap[AttributeId] = num + num4;
		}
	}
}
