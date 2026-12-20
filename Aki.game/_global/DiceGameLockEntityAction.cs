using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal sealed class DiceGameLockEntityAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameLockEntityAction _003C_003E4__this;

		private List<DiceGameBadgeDataComponent>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameLockEntityAction diceGameLockEntityAction = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					DiceGameLockUnitAction lockUnit = diceGameLockEntityAction.Action.LockUnit;
					List<DiceGameBadgeDataComponent> list = new List<DiceGameBadgeDataComponent>(lockUnit.IncIdList.Count);
					IEnumerator<int> enumerator = lockUnit.IncIdList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							DiceGameBadgeDataComponent diceGameBadgeDataComponent = diceGameLockEntityAction.Model.GetEntity(current)?.GetComponent<DiceGameBadgeDataComponent>();
							if (diceGameBadgeDataComponent == null)
							{
								Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LockUnit] badge data missing MatchId={diceGameLockEntityAction.Model.MatchId} Entity={current}", default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								diceGameBadgeDataComponent.SetLocked(locked: true);
								list.Add(diceGameBadgeDataComponent);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003C_003E7__wrap1 = list.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_020b;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0204;
					IL_0204:
					val.GetResult();
					goto IL_020b;
					IL_020b:
					while (_003C_003E7__wrap1.MoveNext())
					{
						DiceGameBadgeDataComponent current2 = _003C_003E7__wrap1.Current;
						DiceGameEntityViewComponent diceGameEntityViewComponent = current2.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
						if (diceGameEntityViewComponent == null)
						{
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][LockUnit] badge view missing MatchId={diceGameLockEntityAction.Model.MatchId} Entity={current2.IncId}", default(ReadOnlySpan<(string, object)>));
							continue;
						}
						UniTask val2 = diceGameEntityViewComponent.PlayLockAnimAsync(cancellationToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val, ref this);
							return;
						}
						goto IL_0204;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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

	internal DiceGameLockEntityAction(DiceGameMatchActionMsg action)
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
