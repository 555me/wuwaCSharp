using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

internal sealed class DiceGameChangeDiceFaceAction : DiceGameActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameChangeDiceFaceAction _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameChangeDiceFaceAction diceGameChangeDiceFaceAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					RepeatedField<DiceGameMatchChangeDiceFaceInfo> faceInfo = diceGameChangeDiceFaceAction.Action.ChangeDiceFace.FaceInfo;
					List<DiceGameDiceFaceTarget> list = new List<DiceGameDiceFaceTarget>(faceInfo.Count);
					IEnumerator<DiceGameMatchChangeDiceFaceInfo> enumerator = faceInfo.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DiceGameMatchChangeDiceFaceInfo current = enumerator.Current;
							diceGameChangeDiceFaceAction.Model.GetEntity(current.DiceUnitIncId).GetComponent<DiceGameDiceDataComponent>().SetFace(current.FaceIndex);
							list.Add(new DiceGameDiceFaceTarget(current.DiceUnitIncId, current.FaceIndex));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (diceGameChangeDiceFaceAction.Board == null || !diceGameChangeDiceFaceAction.Board.IsNativeAvailable())
					{
						goto IL_0147;
					}
					UniTask val = diceGameChangeDiceFaceAction.Board.PlayFaceChangeAsync(list, cancellationToken, DiceGameDiceFx.SphereBurstRed);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__1>(ref val2, ref this);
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
				diceGameChangeDiceFaceAction.Board.SyncSortPoints(diceGameChangeDiceFaceAction.Model);
				goto IL_0147;
				IL_0147:
				diceGameChangeDiceFaceAction.GetBattleView()?.RefreshDicePresentation();
				DiceGameBattlePopups.RefreshRulesPopup();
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

	internal DiceGameChangeDiceFaceAction(DiceGameMatchActionMsg action)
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
