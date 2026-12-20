using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.RacingBets;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RacingBetsDangoMoveCommand : RacingBetsCommandBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDangoMoveCommand _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Invalid comparison between Unknown and I4
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDangoMoveCommand racingBetsDangoMoveCommand = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b2;
				}
				int? num2 = RacingBetsModel.Instance.GetRacingBetsSeasonData()?.Id;
				if (num2.HasValue)
				{
					int pointTotal = RacingBetsConfig.Instance.GetPointTotal(num2.Value);
					int sortId = ((racingBetsDangoMoveCommand.MoveAction.EndPoint - 1) % pointTotal + pointTotal) % pointTotal + 1;
					int targetPointId = RacingBetsConfig.Instance.GetPointIdBySortId(num2.Value, sortId).Value;
					int? sourcePointId = (ChessModel.Instance?.GetChessItem(racingBetsDangoMoveCommand.MoveAction.DangoId))?.GetCurrentPoint()?.GetId();
					UniTask val2 = ChessController.Instance.MoveItemToPointAsync(racingBetsDangoMoveCommand.MoveAction.DangoId, targetPointId, (int)racingBetsDangoMoveCommand.MoveAction.Direction == 0);
					UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(TimerSystem.GameplayTimeInstance.Wait(500f, (Stat)null), (Action)(() =>
					{
						if (sourcePointId.HasValue)
						{
							RacingBetsModel.Instance?.RefreshPointDynamicEffect(sourcePointId.Value);
						}
						RacingBetsModel.Instance?.SetActivePointEffect(targetPointId, ERacingBetsEffectType.Dynamic, isActive: false);
					})));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_01b2;
				}
				Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "无法获取当前赛季ID", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01b2:
				val.GetResult();
				end_IL_000e:;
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

	private const int DANGO_MOVE_EFFECT_REFRESH_DELAY_MS = 500;

	private RacingBetsDangoActionMove MoveAction;

	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.DangoMove;

	public void Init(RacingBetsDangoActionMove moveAction)
	{
		MoveAction = moveAction;
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__5))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override string LogInfo()
	{
		return "RacingBetsDangoMoveCommand";
	}
}
