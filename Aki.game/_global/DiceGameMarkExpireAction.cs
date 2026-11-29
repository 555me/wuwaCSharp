using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameMarkExpireAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameMarkExpireAction _003C_003E4__this;

		private DiceGameEntityViewComponent _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMarkExpireAction diceGameMarkExpireAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022e;
				}
				cancellationToken.ThrowIfCancellationRequested();
				DiceGameMatchMarkExpireAction markExpire = diceGameMarkExpireAction.Action.MarkExpire;
				DiceGameBadgeDataComponent diceGameBadgeDataComponent = diceGameMarkExpireAction.Model.GetEntity(markExpire.UnitIncId)?.GetComponent<DiceGameBadgeDataComponent>();
				if (diceGameBadgeDataComponent == null)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][MarkExpire] badge data missing MatchId={diceGameMarkExpireAction.Model.MatchId} Entity={markExpire.UnitIncId}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					diceGameBadgeDataComponent.SetMarkActive(markExpire.Type, active: false);
					_003Cview_003E5__2 = diceGameBadgeDataComponent.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
					if (_003Cview_003E5__2 != null)
					{
						if ((int)markExpire.Type == 0)
						{
							if (_003Cview_003E5__2 is DiceGameCoreBadgeViewComponent diceGameCoreBadgeViewComponent)
							{
								UniTask val2 = diceGameCoreBadgeViewComponent.PlayExplicitAnimAsync("AngryUse", cancellationToken);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
									return;
								}
								goto IL_022e;
							}
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][MarkExpire] anger core view missing MatchId={diceGameMarkExpireAction.Model.MatchId} Entity={diceGameBadgeDataComponent.IncId}", default(ReadOnlySpan<(string, object)>));
						}
						goto IL_0235;
					}
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][MarkExpire] badge view missing MatchId={diceGameMarkExpireAction.Model.MatchId} Entity={diceGameBadgeDataComponent.IncId}", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0235:
				_003Cview_003E5__2.RefreshData();
				goto end_IL_000e;
				IL_022e:
				val.GetResult();
				goto IL_0235;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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

	internal DiceGameMarkExpireAction(DiceGameMatchActionMsg action)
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
