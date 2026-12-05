using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class WuWaGoPressureTriggerEntity(int pbDataId, Vector coordinate, Rotator rotator, IWuWaGoPressureTrigger config) : WuWaGoGameplayEntityBase((EWuWaGoEntityType)3, pbDataId, coordinate, rotator)
{
	public readonly IReadOnlyList<ActionInfo> EnterActionList = config.EnterActionList;

	public readonly IReadOnlyList<ActionInfo> ExitActionList = config.ExitActionList;

	public int CurrentOccupantId { get; private set; }

	public bool Dirty { get; private set; }

	public bool IsOccupied => CurrentOccupantId != 0;

	public override void Destroy()
	{
		CurrentOccupantId = 0;
		Dirty = false;
		base.Destroy();
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new PressureTriggerRollbackCapture(this);
	}

	public void RestoreOccupantStateForRollback(int occupantId, bool isDirty)
	{
		CurrentOccupantId = occupantId;
		Dirty = isDirty;
	}

	public void SyncPresentationForRollback()
	{
		SwitchSceneItemStateByGameplayEntityState(State, needTransition: false, jumpToEnd: true);
	}

	protected override void OnBeforeStandGridChanged(WuWaGoGrid? prevGrid, WuWaGoGrid? nextGrid)
	{
		prevGrid?.RemoveOccupiedUnitChangedListener(OnGridOccupiedUnitChanged);
	}

	protected override void OnAfterStandGridChanged(WuWaGoGrid? prevGrid, WuWaGoGrid? nextGrid)
	{
		if (nextGrid != null)
		{
			nextGrid.AddOccupiedUnitChangedListener(OnGridOccupiedUnitChanged);
			UpdateOccupant(nextGrid.OccupiedUnitId);
		}
	}

	private void OnGridOccupiedUnitChanged(WuWaGoGrid grid, int prevUnitId, int currentUnitId)
	{
		UpdateOccupant(currentUnitId);
	}

	private void UpdateOccupant(int unitId)
	{
		if (CurrentOccupantId != unitId)
		{
			MarkRollbackDirty();
			CurrentOccupantId = unitId;
			Dirty = true;
		}
	}

	public bool ConsumeDirtyFlag()
	{
		bool dirty = Dirty;
		if (dirty)
		{
			MarkRollbackDirty();
			Dirty = false;
		}
		return dirty;
	}

	public override void RestoreInitialStateForGameOver()
	{
		RestoreInitialStateWithStateChanged();
	}

	protected override void OnStateChanged(EGameplayEntityState newState)
	{
		SwitchSceneItemStateByGameplayEntityState(newState);
	}
}
