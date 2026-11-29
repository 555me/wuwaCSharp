using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CfgInputActiveCondition
{
	public EInputActiveConditionType ConditionType { get; set; }

	public ESkillBehaviorComparisonLogic ComparisonLogic { get; set; }

	public float Value { get; set; }

	public float RangeL { get; set; }

	public float RangeR { get; set; }

	public EAttributeType AttributeId1
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public EAttributeType AttributeId2
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int AttributeRate { get; set; }

	public IList<int> TagToCheck { get; set; }

	public bool AnyTag { get; set; }

	public bool Reverse { get; set; }

	public CfgInputActiveCondition(SInputActiveCondition ueCondition)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		ConditionType = TEnumAsByte<EInputActiveConditionType>.op_Implicit(ueCondition.ConditionType);
		ComparisonLogic = TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(ueCondition.ComparisonLogic);
		Value = ueCondition.Value;
		RangeL = ueCondition.RangeL;
		RangeR = ueCondition.RangeR;
		AttributeId1 = (EAttributeType)ueCondition.AttributeId1;
		AttributeId2 = (EAttributeType)ueCondition.AttributeId2;
		AttributeRate = ueCondition.AttributeRate;
		TagToCheck = GameplayTagUtils.ConvertFromUeContainer(ueCondition.TagToCheck);
		AnyTag = ueCondition.AnyTag;
		Reverse = ueCondition.Reverse;
	}
}
