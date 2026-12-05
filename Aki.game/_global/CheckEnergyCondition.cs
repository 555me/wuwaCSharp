using System.Collections.Generic;

public class CheckEnergyCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.EnergyCheck;

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.EnergyCheck;

	public CheckEnergyCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		SuccessType = EComboTeachingSuccessCondition.EnergyCheck;
		FailType = EComboTeachingFailCondition.EnergyCheck;
	}

	protected override bool CheckSuccess(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		if (SuccessParamsArray == null)
		{
			return false;
		}
		List<string> list = SuccessParamsArray[0];
		BaseAttributeComponent playerComponent = BaseCheckCondition.GetPlayerComponent<BaseAttributeComponent>();
		if (playerComponent == null)
		{
			return false;
		}
		float currentValue = playerComponent.GetCurrentValue(CharacterAttributeTypes.energyAttrIds[int.Parse(list[0])]);
		if (currentValue >= float.Parse(list[1]))
		{
			return currentValue <= float.Parse(list[2]);
		}
		return false;
	}

	protected override bool CheckFail(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		if (ParamsArray == null)
		{
			return false;
		}
		BaseAttributeComponent playerComponent = BaseCheckCondition.GetPlayerComponent<BaseAttributeComponent>();
		if (playerComponent == null)
		{
			return false;
		}
		float currentValue = playerComponent.GetCurrentValue(CharacterAttributeTypes.energyAttrIds[int.Parse(ParamsArray[0])]);
		if (currentValue >= float.Parse(ParamsArray[1]))
		{
			return currentValue <= float.Parse(ParamsArray[2]);
		}
		return false;
	}
}
