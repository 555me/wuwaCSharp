using AkiClient.Game.Aki.Data.QuickTimeAction;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class CfgLazyConditionForInput : CfgLazyConditionBase
{
	public string ActionName = string.Empty;

	public ELazyConditionKeyMatchType KeyMatchType = ELazyConditionKeyMatchType.没按键;

	public bool Reverse;

	public CfgLazyConditionForInput()
	{
		ConditionType = ELazyConditionType.输入检测;
	}

	public void InitForQta(string actionName, SQtaCondition_Content ueCondition)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ActionName = actionName;
		KeyMatchType = (ELazyConditionKeyMatchType)TEnumAsByte<EQtaCondition_CheckInputType>.op_Implicit(ueCondition.InputMatchType);
		Reverse = ueCondition.Reverse;
	}
}
