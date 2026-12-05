using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateBoneCollision(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state) : AiStateMachineState(stateMachineNode, state)
{
	public string BoneName = "";

	public bool IsBlockPawn;

	public bool IsBulletDetect;

	public bool IsBlockCamera;

	public bool IsBlockPawnOnExit;

	public bool IsBulletDetectOnExit;

	public bool IsBlockCameraOnExit;

	public bool IsActiveOcclusionDither;

	public bool IsActiveOcclusionDitherOnExit;

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		BoneName = state.BindBoneCollision.BoneName;
		IsBlockPawn = state.BindBoneCollision.IsBlockPawn;
		IsBulletDetect = state.BindBoneCollision.IsBulletDetect;
		IsBlockCamera = state.BindBoneCollision.IsBlockCamera;
		IsBlockPawnOnExit = state.BindBoneCollision.IsBlockPawnOnExit;
		IsBulletDetectOnExit = state.BindBoneCollision.IsBulletDetectOnExit;
		IsBlockCameraOnExit = state.BindBoneCollision.IsBlockCameraOnExit;
		IsActiveOcclusionDither = state.BindBoneCollision.IsActiveOcclusionDither;
		IsActiveOcclusionDitherOnExit = state.BindBoneCollision.IsActiveOcclusionDitherOnExit;
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		Node.ActorComponent.SetPartCollisionSwitch(BoneName, IsBlockPawn, IsBulletDetect, IsBlockCamera, IsActiveOcclusionDither);
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		Node.ActorComponent.SetPartCollisionSwitch(BoneName, IsBlockPawnOnExit, IsBulletDetectOnExit, IsBlockCameraOnExit, IsActiveOcclusionDitherOnExit);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
