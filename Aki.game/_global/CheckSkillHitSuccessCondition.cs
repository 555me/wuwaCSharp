using System.Collections.Generic;

public class CheckSkillHitSuccessCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; }

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.SkillIdHit;

	public CheckSkillHitSuccessCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Event;
		SuccessType = EComboTeachingSuccessCondition.SkillIdHit;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? extra = null)
	{
		ICheckSkillHitCondition checkSkillHitCondition = extra as ICheckSkillHitCondition;
		if (SuccessParamsArray == null || checkSkillHitCondition == null)
		{
			return false;
		}
		foreach (List<string> item in SuccessParamsArray)
		{
			if (checkSkillHitCondition.HitSkillId == int.Parse(item[0]))
			{
				return true;
			}
		}
		return false;
	}
}
