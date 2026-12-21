using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameDiceViewComponent : DiceGameEntityViewComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearTransientAnimAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceViewComponent diceGameDiceViewComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((DiceGameEntityViewComponent)diceGameDiceViewComponent).ClearTransientAnimAsync(cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearTransientAnimAsync_003Ed__17>(ref val2, ref this);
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
				diceGameDiceViewComponent.OwnerEntity?.GetComponent<DiceGameDiceEffectComponent>()?.Clear();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayActionLoopAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameDiceViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public DiceGameDiceFx effect;

		public DiceGameDiceShowClearType clearType;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceViewComponent diceGameDiceViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						diceGameDiceViewComponent.CheckViewValid(cancellationToken);
						val = diceGameDiceViewComponent.OwnerEntity.CheckGetComponent<DiceGameDiceEffectComponent>().PlayActionLoopAsync(effect, clearType, cancellationToken).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayActionLoopAsync_003Ed__16>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity animation failed Operation={"Dice/" + effect} View={diceGameDiceViewComponent.GetType().Name} Entity={diceGameDiceViewComponent.OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId} BindingVersion={diceGameDiceViewComponent.ViewBindingVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayFaceChangeAnimAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public int faceIndex;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceViewComponent diceGameDiceViewComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameDiceViewComponent.CheckViewValid(cancellationToken);
					_003Cversion_003E5__2 = diceGameDiceViewComponent.ViewBindingVersion;
					DiceGameDiceDataComponent diceGameDiceDataComponent = diceGameDiceViewComponent.OwnerEntity.CheckGetComponent<DiceGameDiceDataComponent>();
					UniTask val = diceGameDiceViewComponent.Board.PlayFaceChangeAsync(new DiceGameDiceFaceTarget[1]
					{
						new DiceGameDiceFaceTarget(diceGameDiceDataComponent.IncId, faceIndex)
					}, cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFaceChangeAnimAsync_003Ed__14>(ref val2, ref this);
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
				diceGameDiceViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayScoreEffectPreviewAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGameDiceViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public DiceGameDiceFx effect;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceViewComponent diceGameDiceViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					diceGameDiceViewComponent.CheckViewValid(cancellationToken);
					val = diceGameDiceViewComponent.OwnerEntity.CheckGetComponent<DiceGameDiceEffectComponent>().SetPreviewLoopAsync(effect, cancellationToken).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayScoreEffectPreviewAsync_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private DiceGameBoardPresentation? Board;

	private DiceGameAttackTipPanel? AttackTip;

	public override Type[] Dependencies => new Type[1] { typeof(DiceGameDiceDataComponent) };

	internal void Bind(DiceGameBoardPresentation board)
	{
		if (Board != board)
		{
			Board?.ReturnSelectionHalo(OwnerEntity.CheckGetComponent<DiceGameDiceDataComponent>().IncId);
			InvalidateViewBinding();
			AttackTip?.Unbind();
			Board = board;
		}
	}

	internal override bool IsViewValid()
	{
		if (Board != null && !Board.IsCancelled() && Board.FlowEnabled)
		{
			return Board.IsNativeAvailable();
		}
		return false;
	}

	internal override void Unbind()
	{
		Board?.ReturnSelectionHalo(OwnerEntity.CheckGetComponent<DiceGameDiceDataComponent>().IncId);
		InvalidateViewBinding();
		AttackTip?.Unbind();
		Board = null;
	}

	protected override FVector2D GetAnimPerformPositionInternal()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		DiceGameDiceDataComponent diceGameDiceDataComponent = OwnerEntity.CheckGetComponent<DiceGameDiceDataComponent>();
		bool dieScreenPosition = Board.GetDieScreenPosition(diceGameDiceDataComponent.IncId, out var position);
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (!dieScreenPosition || uiRootItem == null || !((UnrealObject)uiRootItem).IsValid())
		{
			throw new InvalidOperationException("Dice screen position is unavailable.");
		}
		return DiceGameUtil.ConvertScreenToCanvasPosition(position, uiRootItem);
	}

	internal USkeletalMeshComponent? GetMesh()
	{
		if (Board == null)
		{
			return null;
		}
		DiceGameDiceDataComponent diceGameDiceDataComponent = OwnerEntity.CheckGetComponent<DiceGameDiceDataComponent>();
		if (diceGameDiceDataComponent == null)
		{
			return null;
		}
		USkeletalMeshComponent diceMesh = Board.GetDiceMesh(diceGameDiceDataComponent.IncId);
		if (diceMesh == null || !((UnrealObject)diceMesh).IsValid())
		{
			return null;
		}
		return diceMesh;
	}

	internal DiceGameAttackTipPanel? GetAttackTip()
	{
		return AttackTip;
	}

	internal void BindAttackTip(DiceGameAttackTipPanel attackTip)
	{
		if (AttackTip != attackTip)
		{
			AttackTip?.Unbind();
			AttackTip = attackTip;
		}
	}

	internal void UnbindAttackTip(DiceGameAttackTipPanel attackTip)
	{
		if (AttackTip == attackTip)
		{
			AttackTip = null;
		}
	}

	internal void RefreshAttackTip(bool selected)
	{
		AttackTip?.Refresh(selected);
	}

	internal override void RefreshData()
	{
		DiceGameMatchController.Instance.BattleMainView?.RefreshDicePresentation();
	}

	[AsyncStateMachine(typeof(_003CPlayFaceChangeAnimAsync_003Ed__14))]
	internal UniTask PlayFaceChangeAnimAsync(int faceIndex, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFaceChangeAnimAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.faceIndex = faceIndex;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFaceChangeAnimAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayScoreEffectPreviewAsync_003Ed__15))]
	internal UniTask<bool> PlayScoreEffectPreviewAsync(DiceGameDiceFx effect, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayScoreEffectPreviewAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.effect = effect;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayScoreEffectPreviewAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayActionLoopAsync_003Ed__16))]
	internal UniTask<bool> PlayActionLoopAsync(DiceGameDiceFx effect, DiceGameDiceShowClearType clearType, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayActionLoopAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.effect = effect;
		obj.clearType = clearType;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayActionLoopAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClearTransientAnimAsync_003Ed__17))]
	internal override UniTask ClearTransientAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearTransientAnimAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearTransientAnimAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
