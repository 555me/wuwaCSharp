using System;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.Elevator;

public interface IElevatorMoveStrategy
{
	void InitFromConfig(LiftComponent config, ElevatorContext ctx, float initLocationX, float initLocationY, float initLocationZ);

	void OnInit();

	void OnStart(Action tryStartAutoRun);

	void OnClear();

	void OnEnterMovePhase();

	void OnMovePaused();

	void TickMove(float deltaSeconds);

	void CheckAndFinishMove(Action onMoveArrived);

	void PrepareMoveToFloor(Action onReady);

	bool OnBeforeEnterMoving();

	int GetFloorCount();

	float GetMoveDuration();
}
