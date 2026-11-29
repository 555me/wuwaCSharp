public class CheckSkillIdFailCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; }

	protected override EComboTeachingFailCondition FailType { get; set; }

	public CheckSkillIdFailCondition(string paramsString, bool isSuccessNode, EComboTeachingFailCondition failType)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Event;
		FailType = failType;
	}

	public override bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		bool flag = FailType == EComboTeachingFailCondition.HoldSkillIdChecker;
		if (data.IsHoldAction != flag)
		{
			return false;
		}
		if (ParamsArray == null)
		{
			return false;
		}
		if (ComboTeachingModel.Instance.UseSkillId != 0L && !OriginString.Contains(ComboTeachingModel.Instance.UseSkillId.ToString()))
		{
			return true;
		}
		return false;
	}
}
