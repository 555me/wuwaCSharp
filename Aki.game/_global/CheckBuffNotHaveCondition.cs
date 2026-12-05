using System.Collections.Generic;

public class CheckBuffNotHaveCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.NotHaveBuff;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.NotHaveBuff;

	public CheckBuffNotHaveCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		FailType = EComboTeachingFailCondition.NotHaveBuff;
		SuccessType = EComboTeachingSuccessCondition.NotHaveBuff;
	}

	protected override bool CheckFail(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		if (ParamsArray == null)
		{
			return false;
		}
		CharacterBuffComponent? playerComponent = BaseCheckCondition.GetPlayerComponent<CharacterBuffComponent>();
		return playerComponent == null || playerComponent.GetBuffTotalStackById(long.Parse(ParamsArray[0])) <= 0;
	}

	protected override bool CheckSuccess(IComboTeachingInfo data, IBaseCheckConditionInfo? paramex = null)
	{
		if (SuccessParamsArray == null)
		{
			return false;
		}
		CharacterBuffComponent playerComponent = BaseCheckCondition.GetPlayerComponent<CharacterBuffComponent>();
		if (playerComponent == null)
		{
			return false;
		}
		foreach (List<string> item in SuccessParamsArray)
		{
			if (playerComponent.GetBuffTotalStackById(long.Parse(item[0])) == 0)
			{
				return true;
			}
		}
		return false;
	}
}
