using System;

public class CheckKeyHoldingCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; }

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.HoldKey;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.HoldKey;

	public CheckKeyHoldingCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Event;
		FailType = EComboTeachingFailCondition.HoldKey;
		SuccessType = EComboTeachingSuccessCondition.HoldKey;
	}

	protected override bool CheckFail(IComboTeachingInfo node, IBaseCheckConditionInfo? extra = null)
	{
		ICheckKeyCondition checkKeyCondition = extra as ICheckKeyCondition;
		if (ParamsArray == null || checkKeyCondition == null)
		{
			return false;
		}
		if (!ComboTeachingDefine.inputActionMap.TryGetValue(checkKeyCondition.ActionKey, out string value))
		{
			Log.Instance.Error((ELogModule)198, (ELogAuthor)78, "未找到按键条件", new ReadOnlySpan<(string, object)>(("ActionKey", (object)checkKeyCondition.ActionKey)));
			return false;
		}
		if (int.Parse(ParamsArray[1]) != 2)
		{
			return false;
		}
		if (ParamsArray[0] == value)
		{
			return float.Parse(ParamsArray[2]) <= checkKeyCondition.HoldTime.GetValueOrDefault();
		}
		return false;
	}

	protected override bool CheckSuccess(IComboTeachingInfo node, IBaseCheckConditionInfo? extra = null)
	{
		if (!(extra is ICheckKeyCondition checkKeyCondition))
		{
			return false;
		}
		if (!ComboTeachingDefine.inputActionMap.TryGetValue(checkKeyCondition.ActionKey, out string value))
		{
			Log.Instance.Error((ELogModule)198, (ELogAuthor)78, "未找到按键条件", new ReadOnlySpan<(string, object)>(("ActionKey", (object)checkKeyCondition.ActionKey)));
			return false;
		}
		if (value == node.ActionInfo)
		{
			return node.HoldTotalTime <= checkKeyCondition.HoldTime.GetValueOrDefault();
		}
		return false;
	}
}
