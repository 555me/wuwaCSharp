using System.Collections.Generic;

public class CheckSkillIdSuccessCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; } = EComboTeachingCheckType.Update;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; }

	public CheckSkillIdSuccessCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Update;
		SuccessType = EComboTeachingSuccessCondition.SkillIdChecker;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? paramex = null)
	{
		if (SuccessParamsArray == null)
		{
			return false;
		}
		foreach (List<string> item in SuccessParamsArray)
		{
			if (ComboTeachingModel.Instance.UseSkillId == int.Parse(item[0]) && ComboTeachingModel.Instance.UseSkillTime >= float.Parse(item[1]) * 1000f && !ComboTeachingModel.Instance.IsEmit)
			{
				return true;
			}
		}
		return false;
	}
}
