using System;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.Elevator;

public abstract class ElevatorMoveStrategyBase : IElevatorMoveStrategy
{
	protected ElevatorContext Ctx;

	public abstract void InitFromConfig(LiftComponent config, ElevatorContext ctx, float initLocationX, float initLocationY, float initLocationZ);

	public abstract void OnInit();

	public abstract void OnStart(Action tryStartAutoRun);

	public abstract void TickMove(float deltaSeconds);

	public abstract void CheckAndFinishMove(Action onMoveArrived);

	public abstract int GetFloorCount();

	public abstract float GetMoveDuration();

	public virtual void OnEnterMovePhase()
	{
	}

	public virtual void OnMovePaused()
	{
	}

	public virtual void PrepareMoveToFloor(Action onReady)
	{
		onReady();
	}

	public virtual bool OnBeforeEnterMoving()
	{
		return true;
	}

	public virtual void OnClear()
	{
	}
}
