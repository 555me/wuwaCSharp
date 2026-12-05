using System.Collections.Generic;

public class CheckSkillEnterNextAttrCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.NextAttrStart;

	public CheckSkillEnterNextAttrCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		SuccessType = EComboTeachingSuccessCondition.NextAttrStart;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? paramex = null)
	{
		if (SuccessParamsArray == null)
		{
			return false;
		}
		foreach (List<string> item in SuccessParamsArray)
		{
			if (ComboTeachingModel.Instance.NextAttrSkillId == int.Parse(item[0]) && ComboTeachingModel.Instance.NextAttr && !ComboTeachingModel.Instance.PreNextAttr)
			{
				return true;
			}
		}
		return false;
	}
}
