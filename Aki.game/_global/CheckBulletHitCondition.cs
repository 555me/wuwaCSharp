using System.Collections.Generic;

public class CheckBulletHitCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; }

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.BulletHit;

	public CheckBulletHitCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Event;
		SuccessType = EComboTeachingSuccessCondition.BulletHit;
	}

	public override bool Check(IComboTeachingInfo node, IBaseCheckConditionInfo? extra = null)
	{
		ICheckSkillHitCondition checkSkillHitCondition = extra as ICheckSkillHitCondition;
		if (SuccessParamsArray == null || checkSkillHitCondition == null)
		{
			return false;
		}
		foreach (List<string> item in SuccessParamsArray)
		{
			if (checkSkillHitCondition.BulletId == long.Parse(item[0]))
			{
				return true;
			}
		}
		return false;
	}
}
