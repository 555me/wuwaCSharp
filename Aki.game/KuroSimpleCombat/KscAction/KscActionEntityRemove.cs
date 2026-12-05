using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace KuroSimpleCombat.KscAction;

public class KscActionEntityRemove : KscActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunContent_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionEntityRemove _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionEntityRemove kscActionEntityRemove = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int? logicProxy = kscActionEntityRemove.KscCtrl.CurSubModel.GetLogicProxy(kscActionEntityRemove.EntityId);
					if (logicProxy.HasValue)
					{
						if (kscActionEntityRemove.RemoveReason.HasValue)
						{
							kscActionEntityRemove.KscCtrl.RemoveEntityImpl(logicProxy.Value, kscActionEntityRemove.RemoveReason.Value);
						}
						else
						{
							kscActionEntityRemove.KscCtrl.RemoveEntityImplByReasonType(logicProxy.Value, kscActionEntityRemove.RemoveReasonType);
						}
					}
					kscActionEntityRemove.SetResult();
					UniTaskCompletionSource? promiseInternal = kscActionEntityRemove.PromiseInternal;
					UniTask val = ((promiseInternal != null) ? promiseInternal.Task : UniTask.CompletedTask);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunContent_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	public Nullable RemoveReason;

	public EKscEntityRemoveReasonType RemoveReasonType = EKscEntityRemoveReasonType.None;

	public KscActionEntityRemove(long entityId, Nullable removeReason, EKscEntityRemoveReasonType removeReasonType = EKscEntityRemoveReasonType.None)
		: base(entityId)
	{
		RemoveReason = removeReason;
		RemoveReasonType = removeReasonType;
	}

	[AsyncStateMachine(typeof(_003CRunContent_003Ed__3))]
	protected override UniTask RunContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunContent_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunContent_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
