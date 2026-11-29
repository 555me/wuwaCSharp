using System;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class WuWaGoBowTrapEntity(int pbDataId, Vector coordinate, Rotator rotator, IWuWaGoBowTrap config) : WuWaGoGameplayEntityBase((EWuWaGoEntityType)6, pbDataId, coordinate, rotator)
{
	private int LastShootRound = -1;

	public IWuWaGoBowTrap Config { get; } = config;

	public Vector Direction { get; } = CalcShootDirection(rotator);

	private static Vector CalcShootDirection(Rotator rotator)
	{
		Vector val = Vector.Create();
		rotator.Quaternion((Quat)null).RotateVector(Vector.RightVectorProxy, val);
		val.Set(Math.Round(val.X), Math.Round(val.Y), Math.Round(val.Z));
		return val;
	}

	public bool CanShootInRound(int round)
	{
		if (State == EGameplayEntityState.Activated)
		{
			return LastShootRound != round;
		}
		return false;
	}

	public void MarkShotInRound(int round)
	{
		if (LastShootRound != round)
		{
			MarkRollbackDirty();
			LastShootRound = round;
		}
	}

	public int PeekLastShootRound()
	{
		return LastShootRound;
	}

	public override void Destroy()
	{
		LastShootRound = -1;
		base.Destroy();
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new BowTrapRollbackCapture(this);
	}

	public override void RestoreInitialStateForGameOver()
	{
		LastShootRound = -1;
		RestoreInitialStateWithStateChanged();
	}

	protected override void OnStateChanged(EGameplayEntityState newState)
	{
		SwitchSceneItemStateByGameplayEntityState(newState);
	}
}
