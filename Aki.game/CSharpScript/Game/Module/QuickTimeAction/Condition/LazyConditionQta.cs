using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class LazyConditionQta : LazyConditionBase
{
	public LazyConditionQta(TLazyConditionResultCallback callback)
		: base(callback)
	{
	}

	public void SetQtaCondition(SQtaCondition ueCondition, SQta qtaConfig, int payloadId, bool immediatelyCheck = true)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		CfgLazyConditionGroup cfgLazyConditionGroup = new CfgLazyConditionGroup();
		cfgLazyConditionGroup.ConditionFormula = ueCondition.Formula;
		cfgLazyConditionGroup.PayloadId = payloadId;
		for (int i = 0; i < ueCondition.Contents.Num(); i++)
		{
			SQtaCondition_Content sQtaCondition_Content = ueCondition.Contents.Get(i);
			if (!((UnrealScriptStructProxy)(object)sQtaCondition_Content != (UnrealScriptStructProxy)null))
			{
				continue;
			}
			if (sQtaCondition_Content.ConditionType == TEnumAsByte<EQtaConditionType>.op_Implicit(EQtaConditionType.检查输入))
			{
				for (int j = 0; j < qtaConfig.BaseConfig.InputConfig.Num(); j++)
				{
					SCommonQteButton sCommonQteButton = qtaConfig.BaseConfig.InputConfig.Get(j);
					CfgLazyConditionForInput cfgLazyConditionForInput = new CfgLazyConditionForInput();
					cfgLazyConditionForInput.InitForQta(QtaActionNames.Get(TEnumAsByte<ECommonQteInputAction>.op_Implicit(sCommonQteButton.Action)), sQtaCondition_Content);
					cfgLazyConditionGroup.ConditionGroup.Add(cfgLazyConditionForInput);
				}
			}
			else if (sQtaCondition_Content.ConditionType == TEnumAsByte<EQtaConditionType>.op_Implicit(EQtaConditionType.检查Tag))
			{
				CfgLazyConditionForTag cfgLazyConditionForTag = new CfgLazyConditionForTag();
				cfgLazyConditionForTag.InitForQta(sQtaCondition_Content);
				cfgLazyConditionGroup.ConditionGroup.Add(cfgLazyConditionForTag);
			}
			else if (sQtaCondition_Content.ConditionType == TEnumAsByte<EQtaConditionType>.op_Implicit(EQtaConditionType.事件变化))
			{
				CfgLazyConditionForEntityEvent cfgLazyConditionForEntityEvent = new CfgLazyConditionForEntityEvent();
				cfgLazyConditionForEntityEvent.InitForQta(sQtaCondition_Content);
				cfgLazyConditionGroup.ConditionGroup.Add(cfgLazyConditionForEntityEvent);
			}
		}
		SetCondition(cfgLazyConditionGroup, immediatelyCheck);
	}
}
