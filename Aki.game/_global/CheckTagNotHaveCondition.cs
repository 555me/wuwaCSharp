using System.Collections.Generic;

public class CheckTagNotHaveCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.NotHaveTag;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.NotHaveTag;

	public CheckTagNotHaveCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		FailType = EComboTeachingFailCondition.NotHaveTag;
		SuccessType = EComboTeachingSuccessCondition.NotHaveTag;
	}

	protected override bool CheckFail(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		if (ParamsArray == null)
		{
			return false;
		}
		return !(BaseCheckCondition.GetPlayerComponent<BaseTagComponent>()?.HasTag(GameplayTagUtils.GetTagIdByName(ParamsArray[0])) ?? false);
	}

	protected override bool CheckSuccess(IComboTeachingInfo data, IBaseCheckConditionInfo? paramex = null)
	{
		if (SuccessParamsArray == null)
		{
			return false;
		}
		BaseTagComponent playerComponent = BaseCheckCondition.GetPlayerComponent<BaseTagComponent>();
		if (playerComponent == null)
		{
			return false;
		}
		foreach (List<string> item in SuccessParamsArray)
		{
			if (!playerComponent.HasTag(GameplayTagUtils.GetTagIdByName(item[0])))
			{
				return true;
			}
		}
		return false;
	}
}
