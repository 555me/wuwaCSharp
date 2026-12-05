using Aki.Config;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInteracting : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int? currentInteractEntityId = InteractionModel.Instance.CurrentInteractEntityId;
		bool flag = ((!currentInteractEntityId.HasValue || currentInteractEntityId.GetValueOrDefault() == 0) ? true : false);
		return !flag || InteractionModel.Instance.InteractingEntity.HasValue || (TsInteractionUtils.IsInteractHintViewOpened() && InputDistributeModel.Instance.IsActionInPress("通用交互"));
	}
}
