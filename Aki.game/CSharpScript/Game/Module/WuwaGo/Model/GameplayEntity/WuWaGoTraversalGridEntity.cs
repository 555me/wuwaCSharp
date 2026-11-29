using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class WuWaGoTraversalGridEntity : WuWaGoGameplayEntityBase
{
	private IReadOnlyList<IWuWaGoHintStepBase>? HintStepsInner;

	public IReadOnlyList<IWuWaGoHintStepBase>? HintSteps => HintStepsInner;

	public WuWaGoTraversalGridEntity(EWuWaGoEntityType entityType, int pbDataId, Vector coordinate, Rotator rotator)
		: base(entityType, pbDataId, coordinate, rotator)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public void SetHintSteps(IReadOnlyList<IWuWaGoHintStepBase>? steps)
	{
		HintStepsInner = steps;
	}

	public override void Unlock()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		EGameplayEntityState state = (((int)EntityType != 9) ? EGameplayEntityState.Normal : EGameplayEntityState.Activated);
		SetState(state);
	}

	public override void RestoreInitialStateForGameOver()
	{
		SetState(EGameplayEntityState.Locked);
	}

	protected override void OnStateChanged(EGameplayEntityState newState)
	{
		SwitchSceneItemStateByGameplayEntityState(newState);
	}
}
