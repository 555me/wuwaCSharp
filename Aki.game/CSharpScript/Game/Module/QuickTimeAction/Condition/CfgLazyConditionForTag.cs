using System.Collections.Generic;
using AkiClient.Game.Aki.Data.QuickTimeAction;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class CfgLazyConditionForTag : CfgLazyConditionBase
{
	public IEnumerable<int>? TagToCheck;

	public bool AnyTag;

	public bool Reverse;

	public CfgLazyConditionForTag()
	{
		ConditionType = ELazyConditionType.标签检测;
	}

	public void InitForQta(SQtaCondition_Content ueCondition)
	{
		TagToCheck = GameplayTagUtils.ConvertFromUeContainer(ueCondition.Tags);
		AnyTag = ueCondition.AnyTag;
		Reverse = ueCondition.Reverse;
	}
}
