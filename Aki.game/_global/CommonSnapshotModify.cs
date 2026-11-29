using System.Collections.Generic;
using Aki.Protocol;

public class CommonSnapshotModify : ModifierCalculator
{
	public EAttributeType AttrId;

	public CommonSnapshotModify(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		float[] extraEffectGrowParameters = parameters.ExtraEffectGrowParameters1;
		float[] extraEffectGrowParameters2 = parameters.ExtraEffectGrowParameters2;
		int level = Level;
		TargetType = (ESnapTargetType)int.Parse(extraEffectParameters_[0]);
		AttrId = (EAttributeType)int.Parse(extraEffectParameters_[1]);
		CalculationPolicy = (ESnapCalculateType)int.Parse(extraEffectParameters_[2]);
		if (extraEffectParameters_.Length > 3 && !string.IsNullOrEmpty(extraEffectParameters_[3]))
		{
			string[] array = extraEffectParameters_[3].Split('#');
			RefAttrId = (EAttributeType)int.Parse(array[0]);
			AttributeThreshold = ((array.Length > 1) ? int.Parse(array[1]) : 0);
			ModifierMax = ((array.Length > 2) ? int.Parse(array[2]) : 0);
		}
		if (CalculationPolicy == ESnapCalculateType.AddPerTenThousand)
		{
			RefAttrId = AttrId;
		}
		RefTargetType = (ESnapAttributeSourceType)int.Parse(extraEffectParameters_[4]);
		RefValueType = (EAttributeRefType)int.Parse(extraEffectParameters_[5]);
		if (extraEffectParameters_.Length > 6)
		{
			string[] array2 = extraEffectParameters_[6].Split('#');
			StackParam = new long[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				StackParam[i] = long.Parse(array2[i]);
			}
		}
		else
		{
			StackParam = new long[1];
		}
		RefParam1 = AbilityUtils.GetLevelValue(extraEffectGrowParameters, level, 0f);
		RefParam2 = AbilityUtils.GetLevelValue(extraEffectGrowParameters2, level, 0f);
		NeedCheckCritical = false;
		for (int j = 0; j < RequireAndLimits.Requirements.Length; j++)
		{
			if (RequireAndLimits.Requirements[j].Type == EExtraEffectRequire.ShouldCritical)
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		EAttributeType attrId = AttrId;
		float num = (resultMap.TryGetValue(attrId, out var value) ? value : 0f);
		float num2 = CalculateValue(snapshots);
		resultMap[attrId] = num + num2;
	}
}
