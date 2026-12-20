using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballSettleResultView : UiViewBase, IPinballSettleResultViewContext
{
	private enum EPinballSettleResultComponent
	{
		SpineRole,
		SpineRoleShadow,
		BtnShop,
		BtnRole,
		FormationToggleItem,
		PnlDialog,
		StarLayout,
		StarLayoutItem,
		DamageLayout,
		DamageLayoutItem,
		PnlReward,
		PnlProgressRward,
		PnlTips,
		PnlUnlockTips,
		BtnLeft,
		BtnRight,
		TitleSuccess,
		TitleFail,
		FormationToggle,
		TitleSuccessText,
		BtnShopRedDot,
		BtnRoleRedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitButtons_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					pinballSettleResultView.BtnLeft = new ButtonItem();
					list.Add(pinballSettleResultView.BtnLeft.CreateThenShowByActorAsync(((UActorComponent)pinballSettleResultView.GetItem(14)).GetOwner()));
					pinballSettleResultView.BtnRight = new ButtonItem();
					list.Add(pinballSettleResultView.BtnRight.CreateThenShowByActorAsync(((UActorComponent)pinballSettleResultView.GetItem(15)).GetOwner()));
					UniTask val = UniTask.WhenAll(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitButtons_003Ed__17>(ref val2, ref this);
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
				pinballSettleResultView.BtnLeft.SetRedDotVisible(bVisible: false);
				pinballSettleResultView.BtnRight.SetRedDotVisible(bVisible: false);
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
	private struct _003CInitDialogView_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				IPinballSettleResultStrategy? strategy = pinballSettleResultView.Strategy;
				if (strategy != null && strategy.GetIsNeedDialogView())
				{
					UUIItem? item = pinballSettleResultView.GetItem(5);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					pinballSettleResultView.DialogView = new PinballSettleDialogView();
					UniTask val2 = pinballSettleResultView.DialogView.CreateByActorAsync(((UActorComponent)pinballSettleResultView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDialogView_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				}
				UUIItem? item2 = pinballSettleResultView.GetItem(5);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00c8:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitFailTipsView_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				IPinballSettleResultStrategy? strategy = pinballSettleResultView.Strategy;
				if (strategy != null && strategy.GetIsNeedFailTipsView())
				{
					UUIItem? item = pinballSettleResultView.GetItem(12);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					pinballSettleResultView.FailTipsView = new PinballSettleFailTipsView();
					UniTask val2 = pinballSettleResultView.FailTipsView.CreateByActorAsync(((UActorComponent)pinballSettleResultView.GetItem(12)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFailTipsView_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				UUIItem? item2 = pinballSettleResultView.GetItem(12);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00cb:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitProgressRewardView_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				IPinballSettleResultStrategy? strategy = pinballSettleResultView.Strategy;
				if (strategy != null && strategy.GetIsNeedProgressRewardView())
				{
					UUIItem? item = pinballSettleResultView.GetItem(11);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					pinballSettleResultView.ProgressRewardView = new PinballSettleProgressRewardView();
					UniTask val2 = pinballSettleResultView.ProgressRewardView.CreateByActorAsync(((UActorComponent)pinballSettleResultView.GetItem(11)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitProgressRewardView_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				UUIItem? item2 = pinballSettleResultView.GetItem(11);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00cb:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRewardView_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				IPinballSettleResultStrategy? strategy = pinballSettleResultView.Strategy;
				if (strategy != null && strategy.GetIsNeedRewardView())
				{
					UUIItem? item = pinballSettleResultView.GetItem(10);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					pinballSettleResultView.RewardView = new PinballSettleRewardView();
					UniTask val2 = pinballSettleResultView.RewardView.CreateByActorAsync(((UActorComponent)pinballSettleResultView.GetItem(10)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRewardView_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				UUIItem? item2 = pinballSettleResultView.GetItem(10);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00cb:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitUnlockTipsView_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cb;
				}
				IPinballSettleResultStrategy? strategy = pinballSettleResultView.Strategy;
				if (strategy != null && strategy.GetIsNeedUnlockTipsView())
				{
					UUIItem? item = pinballSettleResultView.GetItem(13);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					pinballSettleResultView.UnlockTipsView = new PinballSettleUnlockTipsView();
					UniTask val2 = pinballSettleResultView.UnlockTipsView.CreateByActorAsync(((UActorComponent)pinballSettleResultView.GetItem(13)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitUnlockTipsView_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00cb;
				}
				UUIItem? item2 = pinballSettleResultView.GetItem(13);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00cb:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[7]
					{
						pinballSettleResultView.InitButtons(),
						pinballSettleResultView.InitDialogView(),
						pinballSettleResultView.InitRewardView(),
						pinballSettleResultView.InitProgressRewardView(),
						pinballSettleResultView.InitFailTipsView(),
						pinballSettleResultView.InitUnlockTipsView(),
						pinballSettleResultView.RefreshRole()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRole_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleResultView _003C_003E4__this;

		private Nullable _003Cconfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleResultView pinballSettleResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				}
				_003Cconfig_003E5__2 = PinballConfig.Instance.GetPinballRoleConfigById(pinballSettleResultView.OpenParam.MostValuablePlayerRoleId);
				PinballRoleConfig value;
				UniTask val2;
				if (_003Cconfig_003E5__2.HasValue)
				{
					value = _003Cconfig_003E5__2.Value;
					string spineAtlasPath = value.SpineAtlasPath;
					value = _003Cconfig_003E5__2.Value;
					val2 = pinballSettleResultView.SetSpineAssetByPath(spineAtlasPath, value.SpineSkeletonDataPath, pinballSettleResultView.GetSpine(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRole_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "星弹奇游角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)pinballSettleResultView.OpenParam.MostValuablePlayerRoleId)));
				goto end_IL_000e;
				IL_0195:
				val.GetResult();
				USpineSkeletonAnimationComponent? spine = pinballSettleResultView.GetSpine(0);
				if (spine != null)
				{
					spine.SetAnimation(0, "Idle_Fight", true);
				}
				USpineSkeletonAnimationComponent? spine2 = pinballSettleResultView.GetSpine(1);
				if (spine2 != null)
				{
					spine2.SetAnimation(0, "Idle_Fight", true);
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				value = _003Cconfig_003E5__2.Value;
				string spineAtlasPath2 = value.SpineAtlasPath;
				value = _003Cconfig_003E5__2.Value;
				val2 = pinballSettleResultView.SetSpineAssetByPath(spineAtlasPath2, value.SpineSkeletonDataPath, pinballSettleResultView.GetSpine(1));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRole_003Ed__29>(ref val, ref this);
					return;
				}
				goto IL_0195;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cconfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cconfig_003E5__2 = null;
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

	protected GenericLayout<PinballStarItemView, bool>? StarLayout;

	protected GenericLayout<DamageLayoutItemView, IDamageLayoutItemData>? DamageLayout;

	protected ButtonItem? BtnLeft;

	protected ButtonItem? BtnRight;

	protected PinballSettleDialogView? DialogView;

	protected PinballSettleRewardView? RewardView;

	protected PinballSettleProgressRewardView? ProgressRewardView;

	protected PinballSettleFailTipsView? FailTipsView;

	protected PinballSettleUnlockTipsView? UnlockTipsView;

	protected IPinballSettleResultStrategy? Strategy;

	public new IPinballSettleResultViewParam? OpenParam => base.OpenParam as IPinballSettleResultViewParam;

	public PinballSettleResultView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtnShop));
		num++;
		span2[num] = (3, new Action(OnClickBtnRole));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		switch (OpenParam.LevelType)
		{
		case EPinballLevelShowType.Normal:
			Strategy = new PinballSettleResultNormalStrategy();
			break;
		case EPinballLevelShowType.Cow:
			Strategy = new PinballSettleResultBonusStrategy();
			break;
		case EPinballLevelShowType.Daily:
			Strategy = new PinballSettleResultDailyStrategy();
			break;
		case EPinballLevelShowType.Tower:
			Strategy = new PinballSettleResultTowerStrategy();
			break;
		}
		Strategy.Context = this;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitButtons_003Ed__17))]
	private UniTask InitButtons()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitButtons_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitButtons_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRewardView_003Ed__18))]
	private UniTask InitRewardView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRewardView_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRewardView_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitProgressRewardView_003Ed__19))]
	private UniTask InitProgressRewardView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitProgressRewardView_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitProgressRewardView_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDialogView_003Ed__20))]
	private UniTask InitDialogView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDialogView_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDialogView_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitFailTipsView_003Ed__21))]
	private UniTask InitFailTipsView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFailTipsView_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFailTipsView_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitUnlockTipsView_003Ed__22))]
	private UniTask InitUnlockTipsView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitUnlockTipsView_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitUnlockTipsView_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UiViewSequence.StartSequenceName = (OpenParam.IsWin ? "Victory_In" : "Failure_In");
		UiViewSequence.ShowSequenceName = (OpenParam.IsWin ? "Victory_ShowView" : "Failure_ShowView");
		BindRedDot();
		InitStarLayout();
		RefreshViewState();
		AudioSystem.Instance.PostEvent("stop_dungeon_huodong_danzhu_battle");
		AudioSystem.Instance.PostEvent("stop_dungeon_huodong_danzhu_boss");
	}

	protected override void OnDestroy()
	{
		UnBindRedDot();
	}

	protected void RefreshTitle()
	{
		if (Strategy is PinballSettleResultStrategyBase { HasCustomRefreshTitle: not false })
		{
			Strategy.RefreshTitle();
			return;
		}
		if (OpenParam.IsWin)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(19), "Pinball_BattleSettlement_Success");
		}
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(OpenParam.IsWin);
		}
		UUIItem? item2 = GetItem(17);
		if (item2 != null)
		{
			item2.SetUIActive(!OpenParam.IsWin);
		}
	}

	private void InitStarLayout()
	{
		StarLayout = new GenericLayout<PinballStarItemView, bool>((UUILayoutBase)(object)GetHorizontalLayout(6), () => new PinballStarItemView());
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected void RefreshStarLayout()
	{
		Strategy?.RefreshStarLayout();
	}

	protected void RefreshDamageLayout()
	{
		DamageLayout = new GenericLayout<DamageLayoutItemView, IDamageLayoutItemData>((UUILayoutBase)(object)GetVerticalLayout(8), () => new DamageLayoutItemView());
		List<IDamageLayoutItemData> list = new List<IDamageLayoutItemData>();
		foreach (var (roleId, damage) in OpenParam.Roles)
		{
			list.Add(new DamageLayoutItemData
			{
				RoleId = roleId,
				Damage = damage,
				IsWin = OpenParam.IsWin
			});
		}
		list.Sort((IDamageLayoutItemData a, IDamageLayoutItemData b) => b.Damage.CompareTo(a.Damage));
		DamageLayout.RefreshByData(list);
	}

	[AsyncStateMachine(typeof(_003CRefreshRole_003Ed__29))]
	protected UniTask RefreshRole()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRole_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRole_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshViewState()
	{
		RefreshTitle();
		RefreshStarLayout();
		RefreshDamageLayout();
		RefreshButtons();
		RefreshRewards();
		RefreshProgressRewards();
		RefreshFailTips();
		RefreshUnlockTips();
		RefreshDialog();
		RefreshFormationToggle();
	}

	private void RefreshFormationToggle()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam.IsWin)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(OpenParam.LevelId);
		int num;
		if (pinballLevelConfigById.HasValue)
		{
			PinballLevelConfig value = pinballLevelConfigById.Value;
			num = ((value.TrailRoleLength > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(18);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	protected void RefreshButtons()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Strategy?.RefreshButtons();
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(ShouldShowFunctionBtn(EFunctionType.PinballShop));
			}
		}
		UUIButtonComponent? button2 = GetButton(3);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(ShouldShowFunctionBtn(EFunctionType.PinballRole));
			}
		}
	}

	private bool ShouldShowFunctionBtn(EFunctionType functionType)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (!FunctionModel.Instance.IsOpen(functionType))
		{
			return false;
		}
		Nullable functionCondition = FunctionConfig.Instance.GetFunctionCondition((int)functionType);
		if (!functionCondition.HasValue)
		{
			return false;
		}
		ConditionConfig instance = ConditionConfig.Instance;
		FunctionCondition value = functionCondition.Value;
		Nullable conditionGroupConfig = instance.GetConditionGroupConfig(value.OpenConditionId);
		if (conditionGroupConfig.HasValue)
		{
			ConditionGroup value2 = conditionGroupConfig.Value;
			if (value2.GroupIdLength != 0)
			{
				value2 = conditionGroupConfig.Value;
				if (value2.GroupIdLength <= 1)
				{
					value2 = conditionGroupConfig.Value;
					int num = value2.GroupId(0);
					Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(num);
					if (!conditionConfig.HasValue)
					{
						Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "弹射物语功能解锁条件配置不存在", new ReadOnlySpan<(string, object)>(("conditionId", (object)num)));
						return false;
					}
					Condition value3 = conditionConfig.Value;
					value3.LimitParams().TryGetValue("SubInsId", out var value4);
					int num2 = ((value4 != null) ? int.Parse(value4) : 0);
					if (num2 <= 0)
					{
						Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "弹射物语功能解锁条件配置解锁关卡ID不存在", new ReadOnlySpan<(string, object)>(("conditionId", (object)num)));
						return true;
					}
					if (OpenParam.LevelId == num2)
					{
						return !OpenParam.IsFirstPass;
					}
					return true;
				}
			}
		}
		Log instance2 = Log.Instance;
		value = functionCondition.Value;
		(string, object) reference = ("ConditionGroupId", value.OpenConditionId);
		instance2.Error((ELogModule)335, (ELogAuthor)88, "检查弹射物语功能解锁条件组配置", new ReadOnlySpan<(string, object)>(in reference));
		return false;
	}

	protected void RefreshRewards()
	{
		Strategy?.RefreshRewards();
	}

	protected void RefreshProgressRewards()
	{
		Strategy?.RefreshProgressRewards();
	}

	protected void RefreshFailTips()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		IPinballSettleResultStrategy? strategy = Strategy;
		if (strategy == null || !strategy.GetIsNeedFailTipsView())
		{
			return;
		}
		if (Strategy is PinballSettleResultStrategyBase { HasCustomRefreshFailTips: not false })
		{
			Strategy.RefreshFailTips();
			return;
		}
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(OpenParam.LevelId);
		if (!pinballLevelConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "星弹奇游关卡配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)OpenParam.LevelId)));
			return;
		}
		PinballSettleFailTipsView? failTipsView = FailTipsView;
		if (failTipsView != null)
		{
			PinballLevelConfig value = pinballLevelConfigById.Value;
			failTipsView.ShowTxt(value.FailTipsTxt);
		}
		FailTipsView?.SetUiActive(visibility: true);
	}

	protected void RefreshDialog()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		IPinballSettleResultStrategy? strategy = Strategy;
		if (strategy == null || !strategy.GetIsNeedDialogView())
		{
			return;
		}
		if (Strategy is PinballSettleResultStrategyBase { HasCustomRefreshDialog: not false })
		{
			Strategy.RefreshDialog();
			return;
		}
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(OpenParam.MostValuablePlayerRoleId);
		if (!pinballRoleConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "星弹奇游角色配置不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)OpenParam.MostValuablePlayerRoleId)));
			return;
		}
		List<string> list = new List<string>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			PinballRoleConfig value = pinballRoleConfigById.Value;
			if (num2 >= value.FailBubbleTxtsLength)
			{
				break;
			}
			value = pinballRoleConfigById.Value;
			string text = value.FailBubbleTxts(num);
			if (text != null)
			{
				list.Add(text);
			}
			num++;
		}
		string randomItem = MathUtils.Instance.GetRandomItem<string>((IReadOnlyList<string>)list);
		if (randomItem == null)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "星弹奇游角色配置失败气泡文本不存在", new ReadOnlySpan<(string, object)>(("RoleId", (object)OpenParam.MostValuablePlayerRoleId)));
			return;
		}
		DialogView?.ShowTxt(randomItem);
		DialogView?.SetUiActive(visibility: true);
	}

	protected void RefreshUnlockTips()
	{
		Strategy?.RefreshUnlockTips();
	}

	private void BindRedDot()
	{
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotPinballRoleFunction, GetItem(21));
	}

	private void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPinballRoleFunction, GetItem(21));
	}

	private void OnClickBtnShop()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballShopView);
	}

	private void OnClickBtnRole()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballRoleView);
	}

	public void BindRestartButton()
	{
		BtnLeft?.SetLocalTextNew("Pinball_BattleSettlement_Button01");
		BtnLeft?.SetFunction((int _) =>
		{
			OnClickBtnRestart();
		});
	}

	public void BindNextButton()
	{
		BtnRight?.SetLocalTextNew("Pinball_BattleSettlement_Button02");
		BtnRight?.SetFunction((int _) =>
		{
			OnClickBtnNext();
		});
	}

	public void BindBackButton()
	{
		BtnRight?.SetLocalTextNew("Pinball_BattleSettlement_Button03");
		BtnRight?.SetFunction((int _) =>
		{
			OnClickBtnBack();
		});
	}

	private void OnClickBtnRestart()
	{
		Strategy?.OnClickBtnRestart(() =>
		{
			CloseMe();
		});
	}

	private void OnClickBtnNext()
	{
		Strategy?.OnClickBtnNext(() =>
		{
			CloseMe();
		});
	}

	private void OnClickBtnBack()
	{
		Strategy?.OnClickBtnBack(() =>
		{
			CloseMe();
		});
	}

	public void ShowStarLayout(bool[] starInfo)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		StarLayout?.RefreshByData(starInfo);
	}

	public bool GetNeedAdjustFormation()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		UUIExtendToggle? extendToggle = GetExtendToggle(18);
		if (extendToggle == null)
		{
			return false;
		}
		return (int)extendToggle.GetToggleState() == 1;
	}

	public void ShowRewards(List<TItem> rewardList)
	{
		RewardView?.SetUiActive(visibility: true);
		RewardView?.ShowRewardList(rewardList);
	}

	public void ShowRewardsGot()
	{
		RewardView?.SetUiActive(visibility: true);
		RewardView?.ShowRewardGot();
	}

	public void ShowProgressRewardList(int score, int[] scoreLevel, int[] scoreLevelDropId)
	{
		ProgressRewardView?.SetUiActive(visibility: true);
		ProgressRewardView?.ShowProgressRewardList(score, scoreLevel, scoreLevelDropId);
	}

	public void ShowSuccessTips(string successTitle)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(19), successTitle);
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(17);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public IPinballSettleResultViewParam GetOpenParam()
	{
		return OpenParam;
	}
}
