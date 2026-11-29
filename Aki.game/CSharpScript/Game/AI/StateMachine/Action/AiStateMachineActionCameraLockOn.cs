using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionCameraLockOn : AiStateMachineAction
{
	public bool Enable;

	public AiStateMachineActionCameraLockOn(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		Enable = action.ActionCameraLockOn.Enable;
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
		CameraLockOnConfig cameraLockOnConfig = Node?.ActorComponent?.CameraLockOnConfig;
		if (cameraLockOnConfig != null)
		{
			cameraLockOnConfig.IsEnabled = Enable;
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
