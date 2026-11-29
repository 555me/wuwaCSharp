using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class WuWaGoMovableFloorEntity(int pbDataId, Vector coordinate, Rotator rotator, IWuWaGoMovableFloor config) : WuWaGoGameplayEntityBase((EWuWaGoEntityType)1, pbDataId, coordinate, rotator)
{
	public readonly IReadOnlyList<IWuWaGoMovableGridStatePos> MoveData = config.MoveData;

	private readonly List<Vector> MoveCoordinates = new List<Vector>();

	private int InitialStateIndex;

	public int StateIndex { get; private set; }

	public bool NeedMove { get; private set; }

	public int TargetIndex { get; private set; }

	public void InitializeMoveCoordinates(Transform originTransform)
	{
		InitMoveCoordinates(originTransform);
	}

	public override void Unlock()
	{
		base.Unlock();
		InitialStateIndex = ResolveStateIndex(State);
		StateIndex = InitialStateIndex;
		TargetIndex = StateIndex;
		NeedMove = false;
	}

	public override void Destroy()
	{
		ResetToInitialState();
		base.Destroy();
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new MovableFloorRollbackCapture(this);
	}

	public void RestoreMoveStateForRollback(int stateIndex)
	{
		StateIndex = stateIndex;
		TargetIndex = stateIndex;
		NeedMove = false;
	}

	public void RequestMove(EGameplayEntityState targetState)
	{
		int num = -1;
		for (int i = 0; i < MoveData.Count; i++)
		{
			if (EGameplayEntityStateExtensions.TryFromString(MoveData[i].EntityState, out var value) && value == targetState)
			{
				num = i;
				break;
			}
		}
		if (num >= 0 && num != StateIndex)
		{
			MarkRollbackDirty();
			TargetIndex = num;
			NeedMove = true;
		}
	}

	public void FinishMove()
	{
		if (StateIndex != TargetIndex || NeedMove)
		{
			MarkRollbackDirty();
			StateIndex = TargetIndex;
			NeedMove = false;
		}
	}

	public void CancelPendingMove()
	{
		if (TargetIndex != StateIndex || NeedMove)
		{
			MarkRollbackDirty();
			TargetIndex = StateIndex;
			NeedMove = false;
			SetStateSilently(GetStateByIndex(StateIndex));
		}
	}

	public IWuWaGoMovableGridStatePos? GetTargetPositionConfig()
	{
		if (TargetIndex < 0 || TargetIndex >= MoveData.Count)
		{
			return null;
		}
		return MoveData[TargetIndex];
	}

	public Vector? GetTargetCoordinate()
	{
		if (TargetIndex < 0 || TargetIndex >= MoveCoordinates.Count)
		{
			return null;
		}
		return MoveCoordinates[TargetIndex];
	}

	public IWuWaGoMovableGridStatePos? GetCurrentPositionConfig()
	{
		if (StateIndex < 0 || StateIndex >= MoveData.Count)
		{
			return null;
		}
		return MoveData[StateIndex];
	}

	public Vector? GetCurrentCoordinate()
	{
		if (StateIndex < 0 || StateIndex >= MoveCoordinates.Count)
		{
			return null;
		}
		return MoveCoordinates[StateIndex];
	}

	public Vector? GetInitialCoordinate()
	{
		if (InitialStateIndex < 0 || InitialStateIndex >= MoveCoordinates.Count)
		{
			return null;
		}
		return MoveCoordinates[InitialStateIndex];
	}

	public void ResetToInitialState()
	{
		StateIndex = InitialStateIndex;
		TargetIndex = InitialStateIndex;
		NeedMove = false;
		Vector initialCoordinate = GetInitialCoordinate();
		if (initialCoordinate != null)
		{
			SetCoordinate(initialCoordinate);
		}
	}

	protected override void OnStateChanged(EGameplayEntityState newState)
	{
		if (newState != EGameplayEntityState.Locked && newState != EGameplayEntityState.Completed)
		{
			RequestMove(newState);
		}
	}

	private EGameplayEntityState GetStateByIndex(int index)
	{
		if (index < 0 || index >= MoveData.Count)
		{
			return State;
		}
		if (!EGameplayEntityStateExtensions.TryFromString(MoveData[index].EntityState, out var value))
		{
			return State;
		}
		return value;
	}

	private int ResolveStateIndex(EGameplayEntityState state)
	{
		if (state == EGameplayEntityState.Locked || state == EGameplayEntityState.Completed)
		{
			return 0;
		}
		int num = -1;
		for (int i = 0; i < MoveData.Count; i++)
		{
			if (EGameplayEntityStateExtensions.TryFromString(MoveData[i].EntityState, out var value) && value == state)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private void InitMoveCoordinates(Transform originTransform)
	{
		MoveCoordinates.Clear();
		for (int i = 0; i < MoveData.Count; i++)
		{
			IWuWaGoMovableGridStatePos val = MoveData[i];
			Vector val2 = Vector.Create((double)val.GridPos.X.GetValueOrDefault(), (double)val.GridPos.Y.GetValueOrDefault(), (double)val.GridPos.Z.GetValueOrDefault());
			Vector val3 = Vector.Create();
			if (!WuWaGoUtil.ConvertWorldPositionToGridCoordinate(originTransform, val2, val3).HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("pbDataId", EntityPbDataId);
				buffer[1] = ("stateIndex", i);
				buffer[2] = ("worldPosition", ((object)val2).ToString());
				instance.Error((ELogModule)351, (ELogAuthor)19, "移动板状态坐标不合法，无法推断Shape", (ReadOnlySpan<(string, object)>)buffer);
			}
			MoveCoordinates.Add(val3);
		}
	}
}
