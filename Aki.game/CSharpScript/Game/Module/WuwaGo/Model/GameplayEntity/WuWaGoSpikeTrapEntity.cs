using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class WuWaGoSpikeTrapEntity : WuWaGoGameplayEntityBase
{
	private int StepCount;

	private int OccupantId;

	private int PrevOccupantId;

	private bool IsDirty;

	public bool IsCompleted => State == EGameplayEntityState.Completed;

	public int CurrentStepCount => StepCount;

	public WuWaGoSpikeTrapEntity(int pbDataId, Vector coordinate, Rotator rotator, IWuWaGoSpikeTrap config)
		: base((EWuWaGoEntityType)5, pbDataId, coordinate, rotator)
	{
	}

	public override void Destroy()
	{
		StepCount = 0;
		OccupantId = 0;
		PrevOccupantId = 0;
		IsDirty = false;
		base.Destroy();
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new SpikeTrapRollbackCapture(this);
	}

	public int PeekOccupantId()
	{
		return OccupantId;
	}

	public int PeekPrevOccupantId()
	{
		return PrevOccupantId;
	}

	public bool PeekIsDirty()
	{
		return IsDirty;
	}

	public void RestoreOccupantTrackingForRollback(int stepCount, int occupantId, int prevOccupantId, bool isDirty)
	{
		StepCount = stepCount;
		OccupantId = occupantId;
		PrevOccupantId = prevOccupantId;
		IsDirty = isDirty;
		SyncPresentationForRollback();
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
		nextGrid?.AddOccupiedUnitChangedListener(OnGridOccupiedUnitChanged);
	}

	private void OnGridOccupiedUnitChanged(WuWaGoGrid grid, int prevUnitId, int currentUnitId)
	{
		UpdateOccupant(currentUnitId);
	}

	private void UpdateOccupant(int unitId)
	{
		if (OccupantId != unitId)
		{
			MarkRollbackDirty();
			PrevOccupantId = OccupantId;
			OccupantId = unitId;
			IsDirty = true;
		}
	}

	public void ResetOccupantTrackingBaseline(int unitId)
	{
		OccupantId = unitId;
		PrevOccupantId = unitId;
		IsDirty = false;
	}

	public int? ConsumeEnterOccupantId()
	{
		if (!IsDirty)
		{
			return null;
		}
		MarkRollbackDirty();
		IsDirty = false;
		bool flag = PrevOccupantId != 0;
		bool flag2 = OccupantId != 0;
		if (!flag & flag2)
		{
			return OccupantId;
		}
		return null;
	}

	public bool OnStepped()
	{
		if (State == EGameplayEntityState.Completed)
		{
			return true;
		}
		MarkRollbackDirty();
		StepCount++;
		if (StepCount == 1)
		{
			SetState(EGameplayEntityState.Activated);
			return false;
		}
		SetState(EGameplayEntityState.Completed);
		return true;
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
