using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameBadgeTrialTaskUpdateAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameBadgeTrialTaskUpdateAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeTrialTaskUpdateAction diceGameBadgeTrialTaskUpdateAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0207;
				}
				cancellationToken.ThrowIfCancellationRequested();
				DiceGameMatchBadgeTrialTaskUpdateAction taskUpdate = diceGameBadgeTrialTaskUpdateAction.Action.TaskUpdate;
				DiceGameEntityDataComponent producerData = diceGameBadgeTrialTaskUpdateAction.GetProducerData();
				DiceGamePlayerDataComponent diceGamePlayerDataComponent = ((!(producerData is DiceGamePlayerDataComponent diceGamePlayerDataComponent2)) ? producerData?.OwnerPlayer : diceGamePlayerDataComponent2);
				DiceGameBadgeDataComponent diceGameBadgeDataComponent = ((!(producerData is DiceGameBadgeDataComponent diceGameBadgeDataComponent2)) ? diceGamePlayerDataComponent?.CoreBadge : diceGameBadgeDataComponent2);
				if (diceGameBadgeDataComponent == null)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][TrialTask] badge data missing MatchId={diceGameBadgeTrialTaskUpdateAction.Model.MatchId} Producer={diceGameBadgeTrialTaskUpdateAction.Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					diceGameBadgeDataComponent.SetTask(taskUpdate.TaskInfo);
					DiceGameEntityViewComponent diceGameEntityViewComponent = diceGameBadgeDataComponent.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
					if (diceGameEntityViewComponent == null)
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][TrialTask] badge view missing MatchId={diceGameBadgeTrialTaskUpdateAction.Model.MatchId} Entity={diceGameBadgeDataComponent.IncId}", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						diceGameEntityViewComponent.RefreshData();
					}
					if (diceGamePlayerDataComponent != null && !diceGamePlayerDataComponent.IsNpc() && diceGameBadgeDataComponent == diceGamePlayerDataComponent.CoreBadge)
					{
						DiceGameBattleMainView battleView = diceGameBadgeTrialTaskUpdateAction.GetBattleView();
						if (battleView != null)
						{
							UniTask val2 = battleView.RefreshTrialTaskAsync(taskUpdate.TaskInfo, cancellationToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
								return;
							}
							goto IL_0207;
						}
					}
				}
				goto end_IL_000e;
				IL_0207:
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

	internal DiceGameBadgeTrialTaskUpdateAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__1))]
	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
