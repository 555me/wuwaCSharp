namespace CSharpScript.Game.Module.VehicleStream.StateMachine.States;

public class DestroyState : VehicleStateBase
{
	public DestroyState(VehicleSmBlackBoard blackBoard)
		: base(EVehicleStateType.Destroy, blackBoard)
	{
	}

	protected override void OnEnter(EVehicleStateType lastState, string? reason = null)
	{
		VehicleStreamController.Instance.RequestNetworkEntityUpdateCurRoadPush(BlackBoard.CreatureDataId, BlackBoard.DestRoadId, BlackBoard.DestRoadIndex);
	}
}
