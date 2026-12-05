using AkiClient.Game.Aki.Data.QuickTimeAction;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class CfgLazyConditionForEntityEvent : CfgLazyConditionBase
{
	public ELazyConditionEventName EventName = ELazyConditionEventName.当前技能结束;

	public CfgLazyConditionForEntityEvent()
	{
		ConditionType = ELazyConditionType.事件变化;
	}

	public void InitForQta(SQtaCondition_Content ueCondition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		EventName = (ELazyConditionEventName)TEnumAsByte<EQtaCondition_EventName>.op_Implicit(ueCondition.EventName);
	}
}
