using System;

public class CheckKeyInputCondition : BaseCheckCondition
{
	public override EComboTeachingCheckType Type { get; set; }

	protected override EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.PressKey;

	protected override EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.PressKey;

	public CheckKeyInputCondition(string paramsString, bool isSuccessNode)
		: base(paramsString, isSuccessNode)
	{
		Type = EComboTeachingCheckType.Event;
		FailType = EComboTeachingFailCondition.PressKey;
		SuccessType = EComboTeachingSuccessCondition.PressKey;
	}

	protected override bool CheckFail(IComboTeachingInfo node, IBaseCheckConditionInfo? extra = null)
	{
		ICheckKeyCondition checkKeyCondition = extra as ICheckKeyCondition;
		if (ParamsArray == null || checkKeyCondition == null || checkKeyCondition.ActionType == EComboKeyType.Hold)
		{
			return false;
		}
		if (!ComboTeachingDefine.inputActionMap.TryGetValue(checkKeyCondition.ActionKey, out string value))
		{
			Log.Instance.Error((ELogModule)201, (ELogAuthor)78, "未找到按键条件", new ReadOnlySpan<(string, object)>(("ActionKey", (object)checkKeyCondition.ActionKey)));
			return false;
		}
		return ParamsArray[0] == value;
	}

	protected override bool CheckSuccess(IComboTeachingInfo node, IBaseCheckConditionInfo? extra = null)
	{
		if (!(extra is ICheckKeyCondition { ActionType: not EComboKeyType.Hold } checkKeyCondition))
		{
			return false;
		}
		if (SuccessParamsArray == null)
		{
			if (checkKeyCondition.ActionType != EComboKeyType.Press)
			{
				return false;
			}
		}
		else if (checkKeyCondition.ActionType != (EComboKeyType)int.Parse(SuccessParamsArray[0][0]))
		{
			return false;
		}
		if (!ComboTeachingDefine.inputActionMap.TryGetValue(checkKeyCondition.ActionKey, out string value))
		{
			Log.Instance.Error((ELogModule)201, (ELogAuthor)78, "未找到按键条件", new ReadOnlySpan<(string, object)>(("ActionKey", (object)checkKeyCondition.ActionKey)));
			return false;
		}
		return value == node.ActionInfo;
	}
}
