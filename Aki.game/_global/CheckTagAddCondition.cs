using System.Collections.Generic;

public class CheckTagAddCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.AddTag;

	public CheckTagAddCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		SuccessType = EComboTeachingSuccessCondition.AddTag;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? paramex = null)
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
			int tagIdByName = GameplayTagUtils.GetTagIdByName(item[0]);
			if (playerComponent.HasTag(tagIdByName))
			{
				return true;
			}
		}
		return false;
	}
}
