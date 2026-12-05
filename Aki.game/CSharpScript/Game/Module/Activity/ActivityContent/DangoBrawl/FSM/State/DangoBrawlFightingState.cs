using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM.State;

public class DangoBrawlFightingState : ActivityGameplayTurnStateBase<EDangoBrawlFsmState>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EDangoBrawlFsmState? prev;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				}
				if (prev == EDangoBrawlFsmState.ShopState || prev == EDangoBrawlFsmState.LoadingBattle)
				{
					val = ActivityDangoBrawlController.Instance.RequestStartFight().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterAsync_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_007e;
				}
				goto end_IL_0007;
				IL_007e:
				val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected bool ReportReady;

	public override void Enter(EDangoBrawlFsmState? prev)
	{
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (prev != EDangoBrawlFsmState.ShopState && prev != EDangoBrawlFsmState.LoadingBattle)
		{
			battleManager?.InitTimerSystem();
			ReportReady = battleManager?.CheckDangoReady() ?? false;
			if (ReportReady)
			{
				DangoBrawlModel.Instance.ApplyPlayRate();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__2))]
	public override UniTask EnterAsync(EDangoBrawlFsmState? prev)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.prev = prev;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetReportReady()
	{
		if (!ReportReady)
		{
			DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
			ReportReady = battleManager?.CheckDangoReady() ?? false;
			if (ReportReady)
			{
				battleManager?.InitTimerSystem();
				DangoBrawlModel.Instance.ApplyPlayRate();
			}
		}
	}

	public override void Tick(float delta)
	{
		if (IsTickValid())
		{
			DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager();
			battleManager.FightingClock.Tick(delta);
			battleManager?.BattleReportPlayer?.Tick(delta);
		}
	}

	public override void Exit(EDangoBrawlFsmState? next)
	{
		ReportReady = false;
	}

	protected bool IsTickValid()
	{
		return DangoBrawlModel.Instance.GetBattleManager()?.CheckDangoReady() ?? false;
	}
}
