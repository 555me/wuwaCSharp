using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM.State;

public class DangoBrawlGameExitState : ActivityGameplayTurnStateBase<EDangoBrawlFsmState>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__0_0;

		internal void _003CEnter_003Eb__0_0(float _)
		{
			DangoBrawlModel.Instance.DestroyBattleManager();
		}
	}

	public override void Enter(EDangoBrawlFsmState? prev)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__0_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				DangoBrawlModel.Instance.DestroyBattleManager();
			};
			_003C_003Ec._003C_003E9__0_0 = val2;
			val = val2;
		}
		gameplayTimeInstance.Next(val, (Stat)null, (string)null);
	}

	public override void Exit(EDangoBrawlFsmState? next)
	{
	}
}
