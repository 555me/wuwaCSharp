using AkiClient.Game.Aki.Render.RuntimeBP.Battle;

namespace CSharpScript.Game.Render;

public class PostProcessTriggerStateBase : StateBase<PostProcessTrigger, EPostProcessTriggerState>
{
	public PostProcessTriggerStateBase(PostProcessTrigger owner, EPostProcessTriggerState state, StateMachine<PostProcessTrigger, EPostProcessTriggerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EPostProcessTriggerState? lastState)
	{
	}

	protected override void OnUpdate(float delta)
	{
	}

	protected override void OnExit(EPostProcessTriggerState nextState)
	{
	}

	public double GetTargetDefaultValue()
	{
		EWuYinQuState? wuYinQuBattleState = base.Owner.GetWuYinQuBattleState();
		string wuYinQuBattleKey = base.Owner.GetWuYinQuBattleKey();
		if (wuYinQuBattleState == EWuYinQuState.StateIdle || wuYinQuBattleState == EWuYinQuState.Nothing)
		{
			return (!RenderModuleController.Instance.GetIdleClearAtmosphere(base.Owner.GetWuYinQuBattleKey())) ? 1 : 0;
		}
		if (wuYinQuBattleState == EWuYinQuState.StateFighting1 || wuYinQuBattleState == EWuYinQuState.StateFighting2 || wuYinQuBattleState == EWuYinQuState.StateFighting3)
		{
			if (wuYinQuBattleState == RenderModuleController.Instance.GetCurrentKeyState(wuYinQuBattleKey))
			{
				return 1.0;
			}
			return 0.0;
		}
		return 0.0;
	}
}
