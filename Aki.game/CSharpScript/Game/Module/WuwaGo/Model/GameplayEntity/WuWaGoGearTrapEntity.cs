using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class WuWaGoGearTrapEntity : WuWaGoGameplayEntityBase
{
	private readonly List<int> TrackGridEntityIds;

	private readonly Rotator InitialRotator = Rotator.Create();

	private int? PendingAttackTargetUnitId;

	public IReadOnlyList<int> TrackEntityIds => TrackGridEntityIds;

	public Vector MoveDirection { get; } = Vector.Create();

	public Vector Position { get; } = Vector.Create();

	public Vector InitialCoordinate { get; } = Vector.Create();

	public WuWaGoGearTrapEntity(int pbDataId, Vector coordinate, Rotator rotator, IWuWaGoGear config)
		: base((EWuWaGoEntityType)4, pbDataId, coordinate, rotator)
	{
		TrackGridEntityIds = new List<int>(config.GridEntityIds);
		InitialCoordinate.DeepCopy(coordinate);
		InitialRotator.DeepCopy(rotator);
		Position.DeepCopy(coordinate);
	}

	public override void Destroy()
	{
		PendingAttackTargetUnitId = null;
		ResetToInitialPosition();
		base.Destroy();
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new GearTrapRollbackCapture(this);
	}

	public void SetMoveDirection(Vector direction)
	{
		MarkRollbackDirty();
		MoveDirection.DeepCopy(direction);
	}

	public void UpdateRotator(Rotator rotator)
	{
		SetRotator(rotator);
	}

	public void ReverseMoveDirection()
	{
		MarkRollbackDirty();
		MoveDirection.Set(0.0 - MoveDirection.X, 0.0 - MoveDirection.Y, 0.0 - MoveDirection.Z);
	}

	public bool HasMoveDirection()
	{
		return !MoveDirection.IsNearlyZero(9.999999747378752E-05);
	}

	public void LogStay()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("coordinate", Position);
		buffer[1] = ("direction", MoveDirection);
		instance.Info((ELogModule)351, (ELogAuthor)19, "齿轮轨道中断，保持原地", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void LogMove()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("coordinate", Position);
		buffer[1] = ("direction", MoveDirection);
		instance.Info((ELogModule)351, (ELogAuthor)19, "齿轮移动", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void UpdatePosition(Vector newCoordinate)
	{
		MarkRollbackDirty();
		Position.DeepCopy(newCoordinate);
		SetCoordinate(newCoordinate);
	}

	public int? ConsumePendingAttackTargetUnitId()
	{
		int? pendingAttackTargetUnitId = PendingAttackTargetUnitId;
		MarkRollbackDirty();
		PendingAttackTargetUnitId = null;
		return pendingAttackTargetUnitId;
	}

	public int? PeekPendingAttackTargetUnitId()
	{
		return PendingAttackTargetUnitId;
	}

	public void SetPendingAttackTargetUnitIdForRollback(int? id)
	{
		PendingAttackTargetUnitId = id;
	}

	public void ResetToInitialPosition()
	{
		UpdatePosition(InitialCoordinate);
		SetRotator(InitialRotator);
		MoveDirection.Set(0.0, 0.0, 0.0);
	}

	public override void RestoreInitialStateForGameOver()
	{
		RestoreInitialStateWithStateChanged();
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
			QueueOccupantAttack(nextGrid.OccupiedUnitId);
		}
	}

	protected override void OnStateChanged(EGameplayEntityState newState)
	{
		SwitchSceneItemStateByGameplayEntityState(newState);
	}

	private void OnGridOccupiedUnitChanged(WuWaGoGrid grid, int prevUnitId, int currentUnitId)
	{
		QueueOccupantAttack(currentUnitId);
	}

	private void QueueOccupantAttack(int unitId)
	{
		int? num = ((unitId == 0) ? ((int?)null) : new int?(unitId));
		if (PendingAttackTargetUnitId != num)
		{
			MarkRollbackDirty();
			PendingAttackTargetUnitId = num;
		}
	}
}
