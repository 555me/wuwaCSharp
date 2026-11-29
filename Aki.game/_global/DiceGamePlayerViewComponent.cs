using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGamePlayerViewComponent : DiceGameEntityViewComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearTransientAnimAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePlayerViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePlayerViewComponent diceGamePlayerViewComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d6;
					}
					val2 = ((DiceGameEntityViewComponent)diceGamePlayerViewComponent).ClearTransientAnimAsync(cancellationToken);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearTransientAnimAsync_003Ed__21>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = diceGamePlayerViewComponent.ClearHealthPreviewAnimAsync(cancellationToken);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearTransientAnimAsync_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_00d6;
				IL_00d6:
				val.GetResult();
				if (diceGamePlayerViewComponent.IsViewValid())
				{
					diceGamePlayerViewComponent.Panel.ResetFormalEffects();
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
	private struct _003CPlayAttackAnimAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiceGamePlayerViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePlayerViewComponent diceGamePlayerViewComponent = _003C_003E4__this;
			bool result;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGamePlayerViewComponent.CheckViewValid(cancellationToken);
						DiceGameBattleInfoPanel? panel = diceGamePlayerViewComponent.Panel;
						_003Cversion_003E5__2 = diceGamePlayerViewComponent.ViewBindingVersion;
						panel.ClearDamageNumber();
						UniTask val = panel.PlayExplicitAnimAsync("Attack");
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAttackAnimAsync_003Ed__14>(ref val2, ref this);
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
					diceGamePlayerViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
					result = true;
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] attack animation failed Entity={diceGamePlayerViewComponent.OwnerEntity.GetComponent<DiceGamePlayerDataComponent>()?.IncId} Motion=Hit Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayBountyPointChangeAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePlayerViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003CbindingVersion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePlayerViewComponent diceGamePlayerViewComponent = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGamePlayerViewComponent.CheckViewValid(cancellationToken);
						_003CbindingVersion_003E5__2 = diceGamePlayerViewComponent.ViewBindingVersion;
						UniTask val = diceGamePlayerViewComponent.Panel.PlayBountyPointChangeAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBountyPointChangeAsync_003Ed__10>(ref val2, ref this);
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
					diceGamePlayerViewComponent.CheckAnimCurrent(_003CbindingVersion_003E5__2, cancellationToken);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][SetBountyPoint] UI presentation failed Entity={diceGamePlayerViewComponent.OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId} BindingVersion={diceGamePlayerViewComponent.ViewBindingVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayEmoteAnimAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePlayerViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public int emojiId;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePlayerViewComponent diceGamePlayerViewComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGamePlayerViewComponent.CheckViewValid(cancellationToken);
					_003Cversion_003E5__2 = diceGamePlayerViewComponent.ViewBindingVersion;
					UniTask val = diceGamePlayerViewComponent.Panel.PlayEmoteAnimAsync(emojiId, cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEmoteAnimAsync_003Ed__22>(ref val2, ref this);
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
				diceGamePlayerViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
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
	private struct _003CPlayExplicitAnimAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePlayerViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public string motion;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePlayerViewComponent diceGamePlayerViewComponent = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGamePlayerViewComponent.CheckViewValid(cancellationToken);
						DiceGameBattleInfoPanel? panel = diceGamePlayerViewComponent.Panel;
						_003Cversion_003E5__2 = diceGamePlayerViewComponent.ViewBindingVersion;
						UniTask val = panel.PlayExplicitAnimAsync(motion);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayExplicitAnimAsync_003Ed__11>(ref val2, ref this);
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
					diceGamePlayerViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity animation failed Operation={"Player/PlayExplicitAnimAsync"} View={diceGamePlayerViewComponent.GetType().Name} Entity={diceGamePlayerViewComponent.OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId} BindingVersion={diceGamePlayerViewComponent.ViewBindingVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayHealthDamageAnimAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePlayerViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public bool hpBarBroken;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePlayerViewComponent diceGamePlayerViewComponent = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGamePlayerViewComponent.CheckViewValid(cancellationToken);
						DiceGameBattleInfoPanel? panel = diceGamePlayerViewComponent.Panel;
						_003Cversion_003E5__2 = diceGamePlayerViewComponent.ViewBindingVersion;
						panel.ClearHealthPreview();
						UniTask val = panel.PlayDamageAnimAsync(hpBarBroken, cancellationToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHealthDamageAnimAsync_003Ed__15>(ref val2, ref this);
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
					diceGamePlayerViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] health damage animation failed Entity={diceGamePlayerViewComponent.OwnerEntity.GetComponent<DiceGamePlayerDataComponent>()?.IncId} Error={value}", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CPlayRecoverAnimAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGamePlayerViewComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		public int recover;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGamePlayerViewComponent diceGamePlayerViewComponent = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGamePlayerViewComponent.CheckViewValid(cancellationToken);
						DiceGameBattleInfoPanel? panel = diceGamePlayerViewComponent.Panel;
						_003Cversion_003E5__2 = diceGamePlayerViewComponent.ViewBindingVersion;
						UniTask val = panel.PlayRecoverAnimAsync(recover, cancellationToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRecoverAnimAsync_003Ed__19>(ref val2, ref this);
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
					diceGamePlayerViewComponent.CheckAnimCurrent(_003Cversion_003E5__2, cancellationToken);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity animation failed Operation={"Player/PlayRecoverAnimAsync"} View={diceGamePlayerViewComponent.GetType().Name} Entity={diceGamePlayerViewComponent.OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId} BindingVersion={diceGamePlayerViewComponent.ViewBindingVersion} Error={value}", default(ReadOnlySpan<(string, object)>));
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

	private DiceGameBattleInfoPanel? Panel;

	public override Type[] Dependencies => new Type[1] { typeof(DiceGamePlayerDataComponent) };

	internal void Bind(DiceGameBattleInfoPanel panel)
	{
		if (Panel != panel)
		{
			InvalidateViewBinding();
			Panel = panel;
			panel.BindPlayerData(OwnerEntity.CheckGetComponent<DiceGamePlayerDataComponent>());
		}
	}

	internal void UnbindFrom(DiceGameBattleInfoPanel? panel)
	{
		if (Panel == panel)
		{
			Unbind();
		}
	}

	internal bool IsBoundTo(DiceGameBattleInfoPanel panel)
	{
		return Panel == panel;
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
		Panel?.UnbindPlayerData(OwnerEntity.CheckGetComponent<DiceGamePlayerDataComponent>());
		Panel = null;
	}

	protected override FVector2D GetAnimPerformPositionInternal()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem portraitEffectItem = Panel.GetPortraitEffectItem();
		if (portraitEffectItem == null || !((UnrealObject)portraitEffectItem).IsValid())
		{
			throw new InvalidOperationException("Player animation anchor is unavailable.");
		}
		return DiceGameUtil.ConvertItemToCanvasPosition(portraitEffectItem, UiLayer.Instance.UiRootItem);
	}

	internal override void RefreshData()
	{
		if (Panel == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] Player data refresh panel missing Entity={OwnerEntity.GetComponent<DiceGameEntityDataComponent>()?.IncId}", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Panel.Refresh();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayBountyPointChangeAsync_003Ed__10))]
	internal UniTask PlayBountyPointChangeAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBountyPointChangeAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBountyPointChangeAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayExplicitAnimAsync_003Ed__11))]
	internal UniTask PlayExplicitAnimAsync(string motion, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayExplicitAnimAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.motion = motion;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayExplicitAnimAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal UniTask PlayRoundStartAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlayExplicitAnimAsync("Sle", cancellationToken);
	}

	internal UniTask PlayRoundEndAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlayExplicitAnimAsync("Unsle", cancellationToken);
	}

	[AsyncStateMachine(typeof(_003CPlayAttackAnimAsync_003Ed__14))]
	internal UniTask<bool> PlayAttackAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAttackAnimAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAttackAnimAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHealthDamageAnimAsync_003Ed__15))]
	internal UniTask PlayHealthDamageAnimAsync(bool hpBarBroken, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHealthDamageAnimAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.hpBarBroken = hpBarBroken;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHealthDamageAnimAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void SetDamageNumber(int damage)
	{
		CheckViewValid(CancellationToken.None);
		Panel.SetDamageNumber(damage);
	}

	internal override UniTask PlayActivateAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlayExplicitAnimAsync("CoreActivate", cancellationToken);
	}

	internal UniTask PlayHitAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PlayExplicitAnimAsync("Hit", cancellationToken);
	}

	[AsyncStateMachine(typeof(_003CPlayRecoverAnimAsync_003Ed__19))]
	internal UniTask PlayRecoverAnimAsync(int recover, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRecoverAnimAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.recover = recover;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRecoverAnimAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal UniTask ClearHealthPreviewAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		OwnerEntity?.GetComponent<DiceGamePlayerDataComponent>()?.ClearHealthPreview();
		if (IsViewValid())
		{
			Panel.ClearHealthPreview(restoreDisplayedHealth: true);
		}
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003CClearTransientAnimAsync_003Ed__21))]
	internal override UniTask ClearTransientAnimAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearTransientAnimAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearTransientAnimAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayEmoteAnimAsync_003Ed__22))]
	internal UniTask PlayEmoteAnimAsync(int emojiId, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEmoteAnimAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.emojiId = emojiId;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEmoteAnimAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
