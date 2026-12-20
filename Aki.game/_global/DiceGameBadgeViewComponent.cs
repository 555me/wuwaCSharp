using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameBadgeViewComponent : DiceGameEntityViewComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayActivateAnimAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBadgeViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeViewComponent diceGameBadgeViewComponent = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGameBadgeViewComponent.CheckViewValid(cancellationToken);
						DiceGameBadgeDataComponent diceGameBadgeDataComponent = diceGameBadgeViewComponent.OwnerEntity.CheckGetComponent<DiceGameBadgeDataComponent>();
						DiceGameBattleBadgeItem? panel = diceGameBadgeViewComponent.Panel;
						if (panel.GetEntityIncId() != diceGameBadgeDataComponent.IncId)
						{
							throw new InvalidOperationException("Badge panel belongs to another entity.");
						}
						_003Cversion_003E5__2 = diceGameBadgeViewComponent.ViewBindingVersion;
						UniTask val = panel.PlayActivateAnimAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayActivateAnimAsync_003Ed__9>(ref val2, ref this);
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
					diceGameBadgeViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity animation failed Operation={"Badge/PlayActivateAnimAsync"} View={diceGameBadgeViewComponent.GetType().Name} Entity={diceGameBadgeViewComponent.OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId} BindingVersion={diceGameBadgeViewComponent.ViewBindingVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
				}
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
	private struct _003CPlayLockAnimAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBadgeViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003CbindingVersion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBadgeViewComponent diceGameBadgeViewComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameBadgeViewComponent.CheckViewValid(cancellationToken);
					_003CbindingVersion_003E5__2 = diceGameBadgeViewComponent.ViewBindingVersion;
					UniTask val = diceGameBadgeViewComponent.Panel.PlayLockAnimAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayLockAnimAsync_003Ed__10>(ref val2, ref this);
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
				diceGameBadgeViewComponent.CheckAnimCurrent(_003CbindingVersion_003E5__2, cancellationToken);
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

	private DiceGameBattleBadgeItem? Panel;

	public override Type[] Dependencies => new Type[1] { typeof(DiceGameBadgeDataComponent) };

	internal void Bind(DiceGameBattleBadgeItem panel)
	{
		if (Panel != panel)
		{
			InvalidateViewBinding();
			Panel = panel;
		}
	}

	internal override bool IsViewValid()
	{
		if (Panel != null)
		{
			return !Panel.IsDestroyOrDestroying;
		}
		return false;
	}

	internal override void Unbind()
	{
		InvalidateViewBinding();
		Panel = null;
	}

	internal void UnbindFrom(DiceGameBattleBadgeItem panel)
	{
		if (Panel == panel)
		{
			Unbind();
		}
	}

	protected override FVector2D GetAnimPerformPositionInternal()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = Panel.GetRootItem();
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			throw new InvalidOperationException("Badge animation anchor is unavailable.");
		}
		return DiceGameUtil.ConvertItemToCanvasPosition(rootItem, UiLayer.Instance.UiRootItem);
	}

	internal override void RefreshData()
	{
		if (Panel == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] Badge view missing Entity={OwnerEntity.GetComponent<DiceGameBadgeDataComponent>()?.IncId}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Panel.RefreshData();
			DiceGameBattlePopups.RefreshEntityPopup();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayActivateAnimAsync_003Ed__9))]
	internal override UniTask PlayActivateAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayActivateAnimAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayActivateAnimAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayLockAnimAsync_003Ed__10))]
	internal override UniTask PlayLockAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLockAnimAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLockAnimAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
