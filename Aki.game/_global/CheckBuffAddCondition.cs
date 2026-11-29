using System.Collections.Generic;

public class CheckBuffAddCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.AddBuff;

	public CheckBuffAddCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		SuccessType = EComboTeachingSuccessCondition.AddBuff;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? paramex = null)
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
			if (playerComponent.GetBuffTotalStackById(long.Parse(item[0])) > 0)
			{
				return true;
			}
		}
		return false;
	}
}
