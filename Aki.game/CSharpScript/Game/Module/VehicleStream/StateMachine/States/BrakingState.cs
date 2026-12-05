using UnrealEngine;

namespace CSharpScript.Game.Module.VehicleStream.StateMachine.States;

public class BrakingState : VehicleStateBase
{
	private double LastPlayHornAudioTime;

	public BrakingState(VehicleSmBlackBoard blackBoard)
		: base(EVehicleStateType.Braking, blackBoard)
	{
	}

	protected override void OnEnter(EVehicleStateType lastState, string? reason = null)
	{
	}

	protected override void OnUpdate(float delta)
	{
		EVehicleStateType eVehicleStateType = CheckGetNextState();
		if (eVehicleStateType != EVehicleStateType.None)
		{
			BlackBoard.SwitchState(eVehicleStateType);
		}
	}

	protected override EVehicleStateType CheckGetNextState()
	{
		string text = CheckObstruction(BlackBoard.CurrentRootDistance, "VehicleStream.braking");
		if (text != EObstructionCheckResult.None.ToEnumString())
		{
			BlackBoard.BlockTarget = ObstructionCheckInfo.HitEntityType;
			if ((text == EObstructionCheckResult.TraceBlock.ToEnumString() || text == EObstructionCheckResult.CheckPlayerBlock.ToEnumString()) && BlackBoard.HornAudio != null && TimeUtil.Instance.GetServerTimeStamp() - LastPlayHornAudioTime >= 10000.0)
			{
				BlackBoard.OpenAudio(BlackBoard.HornAudio, bLoopAudio: false);
				LastPlayHornAudioTime = TimeUtil.Instance.GetServerTimeStamp();
			}
			return EVehicleStateType.None;
		}
		BlackBoard.BlockTarget = null;
		UKuroRoadway nextRoadway = BlackBoard.NextRoadway;
		if (nextRoadway != null && nextRoadway is UKuroRoadwayIntersection)
		{
			if (!BlackBoard.CheckArrivedSplineEndPoint())
			{
				return EVehicleStateType.Running;
			}
			if (VehicleStreamModel.Instance.CheckIntersectionRoadwayOccupied(nextRoadway.Id))
			{
				return EVehicleStateType.None;
			}
		}
		return EVehicleStateType.Running;
	}
}
