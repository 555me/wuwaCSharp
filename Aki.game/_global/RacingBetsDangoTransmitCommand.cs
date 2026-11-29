using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.RacingBets;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RacingBetsDangoTransmitCommand : RacingBetsCommandBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDangoTransmitCommand _003C_003E4__this;

		private List<int> _003CsourcePointIds_003E5__2;

		private List<int> _003CtargetPointIds_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDangoTransmitCommand racingBetsDangoTransmitCommand = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02b2;
				}
				int? num2 = RacingBetsModel.Instance.GetRacingBetsSeasonData()?.Id;
				if (num2.HasValue)
				{
					int pointTotal = RacingBetsConfig.Instance.GetPointTotal(num2.Value);
					List<IChessTransmitData> list = new List<IChessTransmitData>();
					_003CsourcePointIds_003E5__2 = new List<int>();
					_003CtargetPointIds_003E5__3 = new List<int>();
					IEnumerator<RacingBetsTransmitData> enumerator = racingBetsDangoTransmitCommand.TransmitAction.Data.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RacingBetsTransmitData current = enumerator.Current;
							int dangoId = current.DangoId;
							int sortId = ((current.Point - 1) % pointTotal + pointTotal) % pointTotal + 1;
							int value = RacingBetsConfig.Instance.GetPointIdBySortId(num2.Value, sortId).Value;
							int high = current.High;
							int? num3 = (ChessModel.Instance?.GetChessItem(dangoId))?.GetCurrentPoint()?.GetId();
							if (num3.HasValue)
							{
								_003CsourcePointIds_003E5__2.Add(num3.Value);
							}
							_003CtargetPointIds_003E5__3.Add(value);
							list.Add(new ChessTransmitData
							{
								ItemId = dangoId,
								TargetPointId = value,
								High = high
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					ChessController.Instance.BatchTeleportItemsToPointSorted(list);
					if (racingBetsDangoTransmitCommand.TransmitAction.TriggerDangoId != 0)
					{
						UniTask val2 = ChessController.Instance.ChessItemPerformAsync(racingBetsDangoTransmitCommand.TransmitAction.TriggerDangoId, 5);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__4>(ref val, ref this);
							return;
						}
						goto IL_022c;
					}
					goto IL_0233;
				}
				Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "无法获取当前赛季ID", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_022c:
				val.GetResult();
				goto IL_0233;
				IL_02b2:
				val.GetResult();
				goto end_IL_000e;
				IL_0233:
				List<int> list2 = new List<int>(_003CsourcePointIds_003E5__2);
				list2.AddRange(_003CtargetPointIds_003E5__3);
				RacingBetsModel.Instance?.RefreshPointsDynamicEffects(list2);
				val = UniTask.CompletedTask.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_02b2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsourcePointIds_003E5__2 = null;
				_003CtargetPointIds_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsourcePointIds_003E5__2 = null;
			_003CtargetPointIds_003E5__3 = null;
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

	private RacingBetsDangoActionTransmit TransmitAction;

	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.DangoTransmit;

	public void Init(RacingBetsDangoActionTransmit transmitAction)
	{
		TransmitAction = transmitAction;
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__4))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override string LogInfo()
	{
		return "RacingBetsDangoTransmitCommand";
	}
}
