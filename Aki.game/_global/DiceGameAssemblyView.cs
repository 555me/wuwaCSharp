using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameAssemblyView : UiViewBase
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int LoadoutLoop = 1;

		public const int LoadoutItem = 2;

		public const int TxtName = 3;

		public const int BtnCoreItem = 4;

		public const int PnlBadgeVert = 5;

		public const int BadgeItem = 6;

		public const int BtnDelete = 7;

		public const int BtnConfirm = 8;

		public const int BtnConfirm2 = 9;

		public const int BtnRename = 11;

		public const int PnlDetail = 12;

		public const int TxtInfo = 13;

		public const int TxtDetailNum = 14;

		public const int DetailLoop = 15;

		public const int DetailItem = 16;

		public const int PnlItemList = 17;

		public const int PnlTabHor = 18;

		public const int TabItem = 19;

		public const int ItemLoop = 20;

		public const int ItemBase = 21;

		public const int SortFilter = 22;

		public const int PnlTips = 23;

		public const int BtnTipsClose = 24;

		public const int DiceTips = 25;

		public const int PnlName = 26;

		public const int TxtBoardNum = 27;

		public const int TxtDetailTitle = 28;

		public const int Content1 = 29;

		public const int Content2 = 30;

		public const int Content3 = 31;

		public const int RaycastButton = 32;

		public const int CoreRedDot = 33;
	}

	private enum EDetailItemGroup
	{
		Core,
		Badge,
		Dice
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass143_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass143_0 _003C_003E4__this;

			private Awaiter<int?> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass143_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<int?> val;
					if (num != 0)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.DiceGameBadgeSelectView, obj.param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed>(ref val, ref this);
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

		public DiceGameAssemblyView _003C_003E4__this;

		public DiceGameLoadoutDraft draft;

		public DiceGameBadgeSelectParam param;

		internal bool _003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0()
		{
			if (_003C_003E4__this.Visible && !_003C_003E4__this.IsDestroyOrDestroying)
			{
				return _003C_003E4__this.Draft == draft;
			}
			return false;
		}

		internal void _003COpenCoreBadgeSelectAsync_003Eb__1(int badgeId)
		{
			if (_003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0())
			{
				_003C_003E4__this.ApplyCoreBadgeSelection(badgeId);
			}
		}

		internal void _003COpenCoreBadgeSelectAsync_003Eb__2(int badgeId)
		{
			if (_003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0())
			{
				_003C_003E4__this.OpenPresetSelection(badgeId, returningFromDetail: false, fromCore: true);
			}
		}

		internal void _003COpenCoreBadgeSelectAsync_003Eb__3()
		{
			if (_003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0() && !_003C_003E4__this.ModeSwitching)
			{
				if (_003C_003E4__this.Mode == EDiceGameAssemblyMode.ChoosingCore)
				{
					_003C_003E4__this.ExitEditing();
				}
				else
				{
					_003C_003E4__this.Refresh();
				}
			}
		}

		[AsyncStateMachine(typeof(_003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed))]
		internal UniTask _003COpenCoreBadgeSelectAsync_003Eb__4()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass165_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CSaveAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass165_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass165_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = DiceGameOutgameController.SaveLoadoutAsync(obj.activityId, obj.loadoutIndex, ToProtocol(obj.draft)).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CSaveAsync_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					obj.success = result;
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

		public int activityId;

		public int loadoutIndex;

		public DiceGameLoadoutDraft draft;

		public bool success;

		[AsyncStateMachine(typeof(_003C_003CSaveAsync_003Eb__0_003Ed))]
		internal UniTask _003CSaveAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CSaveAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CSaveAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass166_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUseAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass166_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass166_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = DiceGameOutgameController.SwitchLoadoutAsync(obj.activityId, obj.index).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CUseAsync_003Eb__0_003Ed>(ref val, ref this);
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

		public int activityId;

		public int index;

		[AsyncStateMachine(typeof(_003C_003CUseAsync_003Eb__0_003Ed))]
		internal UniTask _003CUseAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUseAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUseAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass168_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CDeleteConfirmedAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass168_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass168_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = DiceGameOutgameController.DeleteLoadoutAsync(obj.activityId, obj.index).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CDeleteConfirmedAsync_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					obj.deleted = result;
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

		public int activityId;

		public int index;

		public bool deleted;

		[AsyncStateMachine(typeof(_003C_003CDeleteConfirmedAsync_003Eb__0_003Ed))]
		internal UniTask _003CDeleteConfirmedAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDeleteConfirmedAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDeleteConfirmedAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass96_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CReloadAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass96_0 _003C_003E4__this;

			private Awaiter<DiceGameViewData?> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass96_0 obj = _003C_003E4__this;
				try
				{
					Awaiter<DiceGameViewData> val;
					if (num != 0)
					{
						val = DiceGameEntryController.RefreshActivityAsync(obj.activityId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003C_003CReloadAsync_003Eb__0_003Ed>(ref val, ref this);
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

		public int activityId;

		[AsyncStateMachine(typeof(_003C_003CReloadAsync_003Eb__0_003Ed))]
		internal UniTask _003CReloadAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CReloadAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CReloadAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDeleteConfirmedAsync_003Ed__168 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		public int index;

		public DiceGameAssemblyView _003C_003E4__this;

		public DiceGameLoadoutSnapshot loadout;

		private _003C_003Ec__DisplayClass168_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0185;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass168_0();
				_003C_003E8__1.activityId = activityId;
				_003C_003E8__1.index = index;
				DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(_003C_003E8__1.activityId);
				if (!diceGameAssemblyView.Pending && !diceGameAssemblyView.ModeSwitching && diceGameAssemblyView.Visible && !diceGameAssemblyView.IsDestroyOrDestroying && diceGameAssemblyView.ActivityId == _003C_003E8__1.activityId && diceGameAssemblyView.Mode == EDiceGameAssemblyMode.Overview && diceGameAssemblyView.SelectedIndex == _003C_003E8__1.index && viewData != null && viewData.Loadouts.Count > 1 && _003C_003E8__1.index >= 0 && _003C_003E8__1.index < viewData.Loadouts.Count && viewData.Loadouts[_003C_003E8__1.index] == loadout)
				{
					_003C_003E8__1.deleted = false;
					val = diceGameAssemblyView.RunRequestAsync("DiceGameAssemblyView.Delete", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass168_0._003C_003CDeleteConfirmedAsync_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass168_0._003C_003CDeleteConfirmedAsync_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass168_0._003C_003CDeleteConfirmedAsync_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDeleteConfirmedAsync_003Ed__168>(ref val, ref this);
						return;
					}
					goto IL_0185;
				}
				goto end_IL_000e;
				IL_0185:
				if (val.GetResult())
				{
					if (_003C_003E8__1.deleted)
					{
						diceGameAssemblyView.SelectedIndex = Math.Max(0, diceGameAssemblyView.SelectedIndex - 1);
					}
					diceGameAssemblyView.Refresh();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0457: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView CS_0024_003C_003E8__locals51 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIVerticalLayout? verticalLayout;
				Func<DiceGameAssemblyBadgeItem> gridProxyCreateFunction;
				AActor owner;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner2;
				UUILoopScrollViewComponent? loopScrollViewComponent2;
				AActor owner3;
				UUILoopScrollViewComponent? loopScrollViewComponent3;
				AActor owner4;
				UUIHorizontalLayout? horizontalLayout;
				Func<DiceGameAssemblyTabItem> gridProxyCreateFunction2;
				AActor owner5;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals51.Caption = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals51.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022d;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_012d:
					val.GetResult();
					verticalLayout = CS_0024_003C_003E8__locals51.GetVerticalLayout(5);
					gridProxyCreateFunction = () => new DiceGameAssemblyBadgeItem();
					owner = ((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(6)).GetOwner();
					CS_0024_003C_003E8__locals51.Badges = new GenericLayout<DiceGameAssemblyBadgeItem, DiceGameAssemblyBadgeSlotData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals51.ConfirmButton = new ButtonItem();
					CS_0024_003C_003E8__locals51.ConfirmButton2 = new ButtonItem();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals51.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(8)).GetOwner()),
						CS_0024_003C_003E8__locals51.ConfirmButton2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(9)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_022d;
					IL_009a:
					val.GetResult();
					CS_0024_003C_003E8__locals51.Caption.SetCloseCallBack(CS_0024_003C_003E8__locals51.OnCloseRequested);
					CS_0024_003C_003E8__locals51.CoreBadge = new DiceGameAssemblyCoreItem();
					val2 = CS_0024_003C_003E8__locals51.CoreBadge.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_012d;
					IL_022d:
					val.GetResult();
					CS_0024_003C_003E8__locals51.ConfirmButton.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals51.OnPrimaryButton();
					});
					CS_0024_003C_003E8__locals51.ConfirmButton2.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals51.OnSecondaryButton();
					});
					loopScrollViewComponent = CS_0024_003C_003E8__locals51.GetLoopScrollViewComponent(1);
					owner2 = ((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals51.LoadoutItems = new LoopScrollView<DiceGameAssemblyLoadoutItem, DiceGameAssemblyLoadoutData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), () => new DiceGameAssemblyLoadoutItem(), isAsync: true);
					loopScrollViewComponent2 = CS_0024_003C_003E8__locals51.GetLoopScrollViewComponent(15);
					owner3 = ((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(16)).GetOwner();
					CS_0024_003C_003E8__locals51.DiceItems = new LoopScrollView<DiceGameAssemblyDiceItem, DiceGameAssemblyItemData>(loopScrollViewComponent2, (AUIBaseActor?)(object)((owner3 is AUIBaseActor) ? owner3 : null), () => new DiceGameAssemblyDiceItem(), isAsync: true);
					loopScrollViewComponent3 = CS_0024_003C_003E8__locals51.GetLoopScrollViewComponent(20);
					owner4 = ((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(21)).GetOwner();
					CS_0024_003C_003E8__locals51.EditItems = new LoopScrollView<DiceGameAssemblyGridItem, DiceGameAssemblyItemData>(loopScrollViewComponent3, (AUIBaseActor?)(object)((owner4 is AUIBaseActor) ? owner4 : null), () => new DiceGameAssemblyGridItem(), isAsync: true);
					horizontalLayout = CS_0024_003C_003E8__locals51.GetHorizontalLayout(18);
					gridProxyCreateFunction2 = () => new DiceGameAssemblyTabItem();
					owner5 = ((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(19)).GetOwner();
					CS_0024_003C_003E8__locals51.Tabs = new GenericLayout<DiceGameAssemblyTabItem, DiceGameAssemblyTabData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner5 is AUIBaseActor) ? owner5 : null));
					CS_0024_003C_003E8__locals51.ItemTips = new DiceGameDiceTipsPanel
					{
						CloseRequested = CS_0024_003C_003E8__locals51.CloseItemTips
					};
					val2 = CS_0024_003C_003E8__locals51.ItemTips.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(25)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__74>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals51.TipsSequence = new LevelSequencePlayer(CS_0024_003C_003E8__locals51.ItemTips.GetRootItem());
				CS_0024_003C_003E8__locals51.FilterSort = new FilterSortEntrance<DiceGameAssemblyItemData>(CS_0024_003C_003E8__locals51.GetItem(22), CS_0024_003C_003E8__locals51.OnEditItemsFilterSorted);
				CS_0024_003C_003E8__locals51.CloseItemTips();
				UUIButtonComponent? button = CS_0024_003C_003E8__locals51.GetButton(24);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				}
				CS_0024_003C_003E8__locals51.AssemblyScene = new DiceGameAssemblyScene(CS_0024_003C_003E8__locals51.RootItem, CS_0024_003C_003E8__locals51.GetViewId(), CS_0024_003C_003E8__locals51.CanInteractWithScene, CS_0024_003C_003E8__locals51.ShowSceneDiceDetails, CS_0024_003C_003E8__locals51.GetButton(32), CS_0024_003C_003E8__locals51.GetSceneInputBlockers());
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
	private struct _003COnHandlePostLoadSceneAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				if (diceGameAssemblyView.AssemblyScene != null && !diceGameAssemblyView.IsDestroyOrDestroying)
				{
					UniTask val2 = diceGameAssemblyView.AssemblyScene.InitializeAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__77>(ref val, ref this);
						return;
					}
					goto IL_007f;
				}
				goto end_IL_000e;
				IL_007f:
				val.GetResult();
				if (diceGameAssemblyView.Visible && !diceGameAssemblyView.IsDestroyOrDestroying)
				{
					diceGameAssemblyView.Refresh();
				}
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
	private struct _003COpenCoreBadgeSelectAsync_003Ed__143 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		public int initialCoreBadgeId;

		private _003C_003Ec__DisplayClass143_0 _003C_003E8__1;

		private UiAsyncTask _003Ctask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ad;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass143_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (!diceGameAssemblyView.Pending && !diceGameAssemblyView.BadgeSelectLoading && diceGameAssemblyView.Draft != null && diceGameAssemblyView.Visible && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameBadgeSelectView) && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameLoadoutSelectView) && (diceGameAssemblyView.Mode == EDiceGameAssemblyMode.Editing || diceGameAssemblyView.Mode == EDiceGameAssemblyMode.ChoosingCore) && DiceGameModel.Instance.GetViewData(diceGameAssemblyView.ActivityId) != null)
				{
					_003C_003E8__1.draft = diceGameAssemblyView.Draft;
					diceGameAssemblyView.CloseItemTips();
					_003C_003E8__1.param = new DiceGameBadgeSelectParam(diceGameAssemblyView.ActivityId, (initialCoreBadgeId > 0) ? initialCoreBadgeId : _003C_003E8__1.draft.CoreBadgeId, (int badgeId) =>
					{
						if (_003C_003E8__1._003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0())
						{
							_003C_003E8__1._003C_003E4__this.ApplyCoreBadgeSelection(badgeId);
						}
					}, (int badgeId) =>
					{
						if (_003C_003E8__1._003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0())
						{
							_003C_003E8__1._003C_003E4__this.OpenPresetSelection(badgeId, returningFromDetail: false, fromCore: true);
						}
					}, () =>
					{
						if (_003C_003E8__1._003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0() && !_003C_003E8__1._003C_003E4__this.ModeSwitching)
						{
							if (_003C_003E8__1._003C_003E4__this.Mode == EDiceGameAssemblyMode.ChoosingCore)
							{
								_003C_003E8__1._003C_003E4__this.ExitEditing();
							}
							else
							{
								_003C_003E8__1._003C_003E4__this.Refresh();
							}
						}
					});
					_003Ctask_003E5__2 = new UiAsyncTask("DiceGameAssemblyView.OpenCoreBadgeSelect", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass143_0._003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass143_0._003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass143_0._003C_003COpenCoreBadgeSelectAsync_003Eb__4_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					diceGameAssemblyView.BadgeSelectLoading = true;
					diceGameAssemblyView.Refresh();
					UniTask val2 = diceGameAssemblyView.RunAsyncTask(_003Ctask_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenCoreBadgeSelectAsync_003Ed__143>(ref val, ref this);
						return;
					}
					goto IL_01ad;
				}
				goto end_IL_000e;
				IL_01ad:
				val.GetResult();
				if (_003Ctask_003E5__2.Status == EUiAsyncTaskStatus.Canceled)
				{
					if (!diceGameAssemblyView.BadgeSelectLoading && !_003C_003E8__1._003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0())
					{
						UiManager.Instance.CloseView(EUiViewName.DiceGameBadgeSelectView);
					}
				}
				else
				{
					diceGameAssemblyView.BadgeSelectLoading = false;
					if (!_003C_003E8__1._003COpenCoreBadgeSelectAsync_003Eg__IsCurrent_007C0())
					{
						UiManager.Instance.CloseView(EUiViewName.DiceGameBadgeSelectView);
					}
					else
					{
						diceGameAssemblyView.Refresh();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ctask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ctask_003E5__2 = null;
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
	private struct _003CPlayItemTipsCloseAsync_003Ed__163 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private UiAsyncTask _003Ctask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LevelSequencePlayer sequence = diceGameAssemblyView.TipsSequence;
					sequence.StopSequenceByKey("Start");
					_003Ctask_003E5__2 = (diceGameAssemblyView.TipsCloseTask = new UiAsyncTask("DiceGameAssemblyView.TipsClose", () =>
					{
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						return sequence.PlaySequenceAsync("Close", new CustomPromise<bool>());
					}, () =>
					{
						sequence.StopSequenceByKey("Close");
					}));
					UniTask val = diceGameAssemblyView.RunAsyncTask(_003Ctask_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayItemTipsCloseAsync_003Ed__163>(ref val2, ref this);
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
				if (_003Ctask_003E5__2.Status != EUiAsyncTaskStatus.Canceled)
				{
					diceGameAssemblyView.TipsCloseTask = null;
					UUIItem? item = diceGameAssemblyView.GetItem(23);
					if (item != null)
					{
						item.SetUIActive(false);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctask_003E5__2 = null;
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
	private struct _003CPlayModeSwitchAsync_003Ed__104 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private UiAsyncTask _003Ctask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals12.UiViewSequence?.StopSequenceByKey("SwitchB");
					CS_0024_003C_003E8__locals12.UiViewSequence?.StopSequenceByKey("SwitchA");
					CS_0024_003C_003E8__locals12.ModeSwitching = true;
					_003Ctask_003E5__2 = new UiAsyncTask("DiceGameAssemblyView.ModeSwitch", () =>
					{
						//IL_0011: Unknown result type (might be due to invalid IL or missing references)
						return CS_0024_003C_003E8__locals12.PlaySequenceAsync("SwitchA", blockClick: true);
					}, () =>
					{
						CS_0024_003C_003E8__locals12.UiViewSequence?.StopSequenceByKey("SwitchA");
					});
					UniTask val = CS_0024_003C_003E8__locals12.RunAsyncTask(_003Ctask_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayModeSwitchAsync_003Ed__104>(ref val2, ref this);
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
				if (_003Ctask_003E5__2.Status != EUiAsyncTaskStatus.Canceled)
				{
					Action action = CS_0024_003C_003E8__locals12.EndModeSwitch();
					if (CS_0024_003C_003E8__locals12.Visible && !CS_0024_003C_003E8__locals12.IsDestroyOrDestroying)
					{
						CS_0024_003C_003E8__locals12.LoadoutAnimPending = true;
						action?.Invoke();
						CS_0024_003C_003E8__locals12.Refresh();
						CS_0024_003C_003E8__locals12.PlayOrReplaySequence("SwitchB");
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctask_003E5__2 = null;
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
	private struct _003CReloadAsync_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private UiAsyncTask _003Ctask_003E5__2;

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
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass96_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass96_0();
					CS_0024_003C_003E8__locals2.activityId = diceGameAssemblyView.ActivityId;
					_003Ctask_003E5__2 = new UiAsyncTask("DiceGameAssemblyView.Reload", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass96_0._003C_003CReloadAsync_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass96_0._003C_003CReloadAsync_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass96_0._003C_003CReloadAsync_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					UniTask val = diceGameAssemblyView.RunAsyncTask(_003Ctask_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReloadAsync_003Ed__96>(ref val2, ref this);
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
				if (_003Ctask_003E5__2.Status == EUiAsyncTaskStatus.Completed && diceGameAssemblyView.Visible && !diceGameAssemblyView.IsDestroyOrDestroying)
				{
					diceGameAssemblyView.Refresh();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctask_003E5__2 = null;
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
	private struct _003CReopenPresetSelectionAsync_003Ed__149 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!diceGameAssemblyView.PresetReturnToCore)
					{
						goto IL_007a;
					}
					UniTask val = diceGameAssemblyView.OpenCoreBadgeSelectAsync(diceGameAssemblyView.PresetCoreBadgeId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReopenPresetSelectionAsync_003Ed__149>(ref val2, ref this);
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
				goto IL_007a;
				IL_007a:
				diceGameAssemblyView.OpenPresetSelection(diceGameAssemblyView.PresetCoreBadgeId, returningFromDetail: true);
				if (diceGameAssemblyView.Visible && !diceGameAssemblyView.IsDestroyOrDestroying)
				{
					diceGameAssemblyView.Refresh();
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
	private struct _003CRunRequestAsync_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string name;

		public Func<UniTask> request;

		public DiceGameAssemblyView _003C_003E4__this;

		private UiAsyncTask _003Ctask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Ctask_003E5__2 = new UiAsyncTask(name, request);
					diceGameAssemblyView.Pending = true;
					diceGameAssemblyView.Refresh();
					UniTask val = diceGameAssemblyView.RunAsyncTask(_003Ctask_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunRequestAsync_003Ed__99>(ref val2, ref this);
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
				if (_003Ctask_003E5__2.Status == EUiAsyncTaskStatus.Canceled)
				{
					result = false;
				}
				else
				{
					diceGameAssemblyView.Pending = false;
					if (!diceGameAssemblyView.Visible || diceGameAssemblyView.IsDestroyOrDestroying)
					{
						result = false;
					}
					else if (_003Ctask_003E5__2.Status == EUiAsyncTaskStatus.Completed)
					{
						result = true;
					}
					else
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("ActivityId", diceGameAssemblyView.ActivityId);
						buffer[1] = ("Request", name);
						instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyView] 构筑请求异常", (ReadOnlySpan<(string, object)>)buffer);
						diceGameAssemblyView.Refresh();
						result = false;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctask_003E5__2 = null;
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
	private struct _003CSaveAsync_003Ed__165 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private _003C_003Ec__DisplayClass165_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_025b;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass165_0();
				DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(diceGameAssemblyView.ActivityId);
				Nullable activity = DiceGameConfig.Instance.GetActivity(diceGameAssemblyView.ActivityId);
				if (diceGameAssemblyView.CanEditDraft() && viewData != null && diceGameAssemblyView.Draft != null && diceGameAssemblyView.SelectedIndex >= 0 && diceGameAssemblyView.SelectedIndex <= viewData.Loadouts.Count)
				{
					_003C_003E8__1.draft = diceGameAssemblyView.Draft;
					_003C_003E8__1.activityId = diceGameAssemblyView.ActivityId;
					int selectedIndex = diceGameAssemblyView.SelectedIndex;
					if (activity.HasValue && diceGameAssemblyView.TryGetCompletedDice(viewData, activity.Value, out List<int> dice))
					{
						if (DiceGameLoadoutRules.IsValid(viewData, _003C_003E8__1.draft.CoreBadgeId, _003C_003E8__1.draft.BadgeIds, dice))
						{
							_003C_003E8__1.draft.DiceConfIds.Clear();
							_003C_003E8__1.draft.DiceConfIds.AddRange(dice);
							diceGameAssemblyView.CloseItemTips();
							_003C_003E8__1.loadoutIndex = ((selectedIndex == viewData.Loadouts.Count) ? (-1) : selectedIndex);
							_003C_003E8__1.success = false;
							val = diceGameAssemblyView.RunRequestAsync("DiceGameAssemblyView.Save", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass165_0._003C_003CSaveAsync_003Eb__0_003Ed))] () =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0031: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass165_0._003C_003CSaveAsync_003Eb__0_003Ed obj = default;
								obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj._003C_003E4__this = _003C_003E8__1;
								obj._003C_003E1__state = -1;
								obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass165_0._003C_003CSaveAsync_003Eb__0_003Ed>(ref obj);
								return obj._003C_003Et__builder.Task;
							}).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSaveAsync_003Ed__165>(ref val, ref this);
								return;
							}
							goto IL_025b;
						}
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("ActivityId", _003C_003E8__1.activityId);
						buffer[1] = ("CoreBadgeId", _003C_003E8__1.draft.CoreBadgeId);
						buffer[2] = ("DiceCount", dice.Count);
						instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyView] 构筑校验失败，未发送保存请求", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
				goto end_IL_000e;
				IL_025b:
				if (val.GetResult())
				{
					if (_003C_003E8__1.success && diceGameAssemblyView.Draft == _003C_003E8__1.draft)
					{
						diceGameAssemblyView.Draft = null;
						diceGameAssemblyView.SwitchMode(EDiceGameAssemblyMode.Overview);
					}
					else
					{
						diceGameAssemblyView.Refresh();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CUseAsync_003Ed__166 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyView diceGameAssemblyView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				_003C_003Ec__DisplayClass166_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass166_0();
				DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(diceGameAssemblyView.ActivityId);
				if (!diceGameAssemblyView.Pending && diceGameAssemblyView.Visible && diceGameAssemblyView.Mode == EDiceGameAssemblyMode.Overview && viewData != null && diceGameAssemblyView.SelectedIndex >= 0 && diceGameAssemblyView.SelectedIndex < viewData.Loadouts.Count && viewData.CurLoadoutIndex != diceGameAssemblyView.SelectedIndex)
				{
					CS_0024_003C_003E8__locals3.activityId = diceGameAssemblyView.ActivityId;
					CS_0024_003C_003E8__locals3.index = diceGameAssemblyView.SelectedIndex;
					val = diceGameAssemblyView.RunRequestAsync("DiceGameAssemblyView.Use", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass166_0._003C_003CUseAsync_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass166_0._003C_003CUseAsync_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass166_0._003C_003CUseAsync_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUseAsync_003Ed__166>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				goto end_IL_000e;
				IL_00f6:
				if (val.GetResult())
				{
					diceGameAssemblyView.Refresh();
				}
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

	private const string BoardCounterTextId = "PrefabTextItem_1119496437_Text";

	private const string SelectLoadoutTextId = "DiceGame_SelectLoadout";

	private const string LoadoutReadyTextId = "DiceGame_LoadoutReady";

	private const string OpponentDetailsTextId = "DiceGame_OpponentDetails";

	private const string BuildNewTextId = "FateDice_Build_New";

	private const string BuildEditTextId = "FateDice_Build_Edit";

	private const string BuildActivateTextId = "FateDice_Build_Activate";

	private const string BuildUsePlanTextId = "FateDice_Build_UsePlan";

	private const string BuildConfirmTextId = "FateDice_Build_Comfirm";

	private const string RenameTitleTextId = "FateDice_Popup_Title_EditName";

	private const string UnsaveTitleTextId = "FateDice_Popup_Title_Unsave";

	private const string UnsaveContentTextId = "FateDice_Popup_Content_Unsave";

	private const string DeleteTitleTextId = "FateDice_Popup_Title_ConfirmDelete";

	private const string DeleteContentTextId = "FateDice_Popup_Content_ConfirmDelete";

	private const string InsufficientTitleTextId = "FateDice_Popup_Title_Insuffieint";

	private const string InsufficientContentTextId = "FateDice_Popup_Content_Insuffieint";

	private const string OnlyRedTipsTextId = "FateDice_Popup_Tips_OnlyRed";

	private const string BuildApplyTextId = "FateDice_Build_Apply";

	private const string OwnedCountTextId = "PrefabTextItem_1339089559_Text";

	private const string SwitchOutSequence = "SwitchA";

	private const string SwitchInSequence = "SwitchB";

	private const int BoardCoreSlot = -2;

	private PopupCaptionItem? Caption;

	private LoopScrollView<DiceGameAssemblyLoadoutItem, DiceGameAssemblyLoadoutData>? LoadoutItems;

	private GenericLayout<DiceGameAssemblyBadgeItem, DiceGameAssemblyBadgeSlotData>? Badges;

	private LoopScrollView<DiceGameAssemblyDiceItem, DiceGameAssemblyItemData>? DiceItems;

	private LoopScrollView<DiceGameAssemblyGridItem, DiceGameAssemblyItemData>? EditItems;

	private GenericLayout<DiceGameAssemblyTabItem, DiceGameAssemblyTabData>? Tabs;

	private FilterSortEntrance<DiceGameAssemblyItemData>? FilterSort;

	private readonly List<(EDiceGameAssemblyItemType, int, int)> EditItemsOrder = new List<(EDiceGameAssemblyItemType, int, int)>();

	private readonly HashSet<(EDiceGameAssemblyItemType, int, int)> EditItemsSourceKeys = new HashSet<(EDiceGameAssemblyItemType, int, int)>();

	private List<DiceGameAssemblyItemData> ShownEditItems = new List<DiceGameAssemblyItemData>();

	private List<DiceGameAssemblyItemData> ShownDetailItems = new List<DiceGameAssemblyItemData>();

	private bool EditItemsDirty = true;

	private bool EditItemsAnimPending;

	private bool ReloadingEditItems;

	private readonly Dictionary<int, List<int>> EquippedDiceCopies = new Dictionary<int, List<int>>();

	private DiceGameDiceTipsPanel? ItemTips;

	private DiceGameTipItem? SelectedTip;

	private ButtonItem? ConfirmButton;

	private ButtonItem? ConfirmButton2;

	private DiceGameAssemblyCoreItem? CoreBadge;

	private DiceGameLoadoutSnapshot? SelectedLoadout;

	private DiceGameLoadoutDetailData? ReadOnlyDetail;

	private int ActivityId;

	private int SelectedIndex;

	private int SelectedBadgeSlot = -1;

	private bool BadgeSelectLoading;

	private bool Pending;

	private bool Visible;

	private EDiceGameAssemblyMode Mode;

	private DiceGameLoadoutDraft? Draft;

	private EDiceGameAssemblyItemType SelectedTab;

	private EDiceGameAssemblyMode PresetReturnMode;

	private bool PresetReturnToCore;

	private int PresetCoreBadgeId;

	private int PreviewPresetId;

	private int UnlockAnimSlotFrom = -1;

	private bool UnlockAnimArmed;

	private DiceGameAssemblyScene? AssemblyScene;

	private int TipBoardSlot = -1;

	private int TipDiceSlot = -1;

	private LevelSequencePlayer? TipsSequence;

	private UiAsyncTask? TipsCloseTask;

	private bool ModeSwitching;

	private EDiceGameAssemblyMode PendingMode;

	private Action? PendingModeSwitched;

	private bool LoadoutAnimPending;

	private EFilterSortGroupId EditItemsGroupId
	{
		get
		{
			if (SelectedTab != EDiceGameAssemblyItemType.Badge)
			{
				return EFilterSortGroupId.DiceGameAssemblyDice;
			}
			return EFilterSortGroupId.DiceGameAssemblyBadge;
		}
	}

	public DiceGameAssemblyView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 33;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIText));
		num2++;
		span[num2] = (28, typeof(UUIText));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(DeleteLoadout));
		num++;
		span2[num] = (11, new Action(OpenRename));
		num++;
		span2[num] = (32, new Action(OnSceneRaycastClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__74))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSceneRaycastClicked()
	{
		DiceGameAssemblyScene? assemblyScene = AssemblyScene;
		if (assemblyScene == null || !assemblyScene.OnPointerClicked())
		{
			CloseItemTips();
		}
	}

	private UUIItem?[] GetSceneInputBlockers()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		UUIItem[] array = new UUIItem[10]
		{
			Caption?.GetRootItem(),
			default,
			default,
			default,
			default,
			default,
			default,
			default,
			default,
			default
		};
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		array[1] = ((loopScrollViewComponent != null) ? ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get() : null);
		array[2] = GetItem(12);
		array[3] = GetItem(17);
		array[4] = GetItem(26);
		array[5] = GetItem(4);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		array[6] = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
		array[7] = GetItem(8);
		array[8] = GetItem(9);
		UUIButtonComponent? button = GetButton(7);
		array[9] = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		return array;
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__77))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask OnHandlePreReleaseSceneAsync(bool isSceneRelease)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		AssemblyScene?.Release();
		return UniTask.CompletedTask;
	}

	private bool CanInteractWithScene()
	{
		if (Visible && !IsDestroyOrDestroying && !Pending && !BadgeSelectLoading && !ModeSwitching && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameBadgeSelectView) && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameLoadoutSelectView) && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameTipsView))
		{
			return !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameConfirmView);
		}
		return false;
	}

	private void ShowSceneDiceDetails(int id, int slotIndex)
	{
		if (CanInteractWithScene())
		{
			if (CanEditDraft())
			{
				LocateEditDiceItem(id);
			}
			bool scrollDetail = Mode == EDiceGameAssemblyMode.PresetDetail || Mode == EDiceGameAssemblyMode.ReadOnlyDetail;
			ShowItemTips(EDiceGameAssemblyItemType.Dice, id, -1, slotIndex, scrollDetail);
		}
	}

	private void LocateEditDiceItem(int id)
	{
		if (SelectedTab != EDiceGameAssemblyItemType.Dice)
		{
			SetSelectedTab(EDiceGameAssemblyItemType.Dice);
			EditItemsDirty = true;
			Refresh();
		}
		ScrollToEditItem(EDiceGameAssemblyItemType.Dice, id);
	}

	private void ScrollToEditItem(EDiceGameAssemblyItemType type, int id)
	{
		for (int i = 0; i < ShownEditItems.Count; i++)
		{
			DiceGameAssemblyItemData diceGameAssemblyItemData = ShownEditItems[i];
			if (diceGameAssemblyItemData.Type == type && diceGameAssemblyItemData.Id == id && diceGameAssemblyItemData.EquippedCount > 0)
			{
				EditItems?.ScrollToGridIndex(i, playGridAnim: false);
				break;
			}
		}
	}

	private DiceGameLoadoutSnapshot? GetPresetPreview()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (!DiceGameLoadoutRules.TryGetPreset(ActivityId, PreviewPresetId, out var preset))
		{
			return null;
		}
		DiceGameLoadout val = new DiceGameLoadout
		{
			CoreBadgeId = preset.CoreBadgeId
		};
		for (int i = 0; i < preset.DiceIdsLength; i++)
		{
			val.DiceConfIds.Add(preset.DiceIds(i));
		}
		for (int j = 0; j < preset.BadgeIdsLength; j++)
		{
			val.BadgeIds.Add(preset.BadgeIds(j));
		}
		return new DiceGameLoadoutSnapshot(val);
	}

	private void RefreshAssemblyScene()
	{
		IReadOnlyList<int> readOnlyList = Array.Empty<int>();
		if (Mode == EDiceGameAssemblyMode.PresetDetail)
		{
			readOnlyList = GetPresetPreview()?.DiceConfIds ?? readOnlyList;
		}
		else if (Mode == EDiceGameAssemblyMode.Editing && Draft != null)
		{
			readOnlyList = Draft.DiceConfIds;
		}
		else if (SelectedLoadout != null)
		{
			readOnlyList = SelectedLoadout.DiceConfIds;
		}
		UUIText text = GetText(27);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(Mode == EDiceGameAssemblyMode.Editing);
		}
		LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_1119496437_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(readOnlyList.Count));
		DiceGameAssemblyScene? assemblyScene = AssemblyScene;
		if (assemblyScene != null && assemblyScene.IsReady)
		{
			AssemblyScene.Refresh(readOnlyList);
			ApplySceneSelection();
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		Visible = true;
		ReadOnlyDetail = OpenParam as DiceGameLoadoutDetailData;
		ActivityId = ReadOnlyDetail?.ActivityId ?? ((OpenParam is int num) ? num : 0);
		DiceGameEntryController.CheckActivityId(ActivityId, "DiceGameAssemblyView");
		UnlockAnimArmed = false;
		UnlockAnimSlotFrom = ((ReadOnlyDetail == null) ? DiceGameModel.Instance.MarkBadgeSlotsSeen(ActivityId) : (-1));
		SelectedIndex = DiceGameModel.Instance.GetViewData(ActivityId)?.CurLoadoutIndex ?? 0;
		CancelAsyncTasks();
		Mode = ((ReadOnlyDetail != null) ? EDiceGameAssemblyMode.ReadOnlyDetail : EDiceGameAssemblyMode.Overview);
		Draft = ((ReadOnlyDetail != null) ? new DiceGameLoadoutDraft(ReadOnlyDetail.Loadout) : null);
		SelectedBadgeSlot = -1;
		SelectedTab = EDiceGameAssemblyItemType.Dice;
		EditItemsDirty = true;
		EditItemsAnimPending = true;
		PreviewPresetId = 0;
		LoadoutAnimPending = true;
		CloseSubPanels();
		Refresh();
		UniTaskExtensions.Forget(ReloadAsync());
	}

	protected override void OnBeforeHide()
	{
		Visible = false;
		CancelAsyncTasks();
	}

	protected override void OnAfterHideImplementImplement()
	{
		Visible = false;
		CancelAsyncTasks();
		if (Mode == EDiceGameAssemblyMode.Editing)
		{
			MarkTabRead(SelectedTab);
		}
		CloseSubPanels();
		SelectedBadgeSlot = -1;
		AssemblyScene?.Release();
	}

	protected override void OnAfterShow()
	{
		AssemblyScene?.ApplyCamera();
		UnlockAnimArmed = true;
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		Visible = false;
		CancelAsyncTasks();
		SelectedTip = null;
		AssemblyScene?.Release();
		LoadoutItems?.ClearGridProxies();
		DiceItems?.ClearGridProxies();
		EditItems?.ClearGridProxies();
		FilterSort?.Destroy();
		FilterSort = null;
		Tabs?.ClearChildren();
		if (CoreBadge != null)
		{
			CoreBadge.OnClick = null;
		}
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnViewClosed);
		EventSystem.Instance.Add<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnViewClosed);
		EventSystem.Instance.Remove<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (Visible && !IsDestroyOrDestroying && activityId == ActivityId)
		{
			RefreshRedDots();
			if (Mode == EDiceGameAssemblyMode.Editing && Draft != null)
			{
				RefreshTabs(CanEditDraft());
			}
		}
	}

	private void RefreshRedDots()
	{
		bool flag = Mode == EDiceGameAssemblyMode.Editing && Draft != null;
		UUIItem? item = GetItem(33);
		if (item != null)
		{
			item.SetUIActive(flag && DiceGameModel.Instance.HasNewCoreBadge(ActivityId));
		}
		bool flag2 = flag && DiceGameModel.Instance.HasNewPreset(ActivityId);
		bool flag3 = Mode == EDiceGameAssemblyMode.Overview && DiceGameModel.Instance.HasConstructRedDot(ActivityId);
		ConfirmButton?.SetRedDotVisible(flag2 | flag3);
		ConfirmButton2?.SetRedDotVisible(bVisible: false);
	}

	private void OnViewClosed(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.DiceGameLoadoutSelectView && Visible && !IsDestroyOrDestroying && Mode == EDiceGameAssemblyMode.Editing)
		{
			Refresh();
		}
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (Visible && activityId == ActivityId && !IsDestroyOrDestroying)
		{
			Refresh();
		}
	}

	[AsyncStateMachine(typeof(_003CReloadAsync_003Ed__96))]
	private UniTask ReloadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReloadAsync_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReloadAsync_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelAsyncTasks()
	{
		CancelAllAsyncTask();
		TipsCloseTask = null;
		CancelModeSwitch();
		Pending = false;
		BadgeSelectLoading = false;
	}

	private void CloseSubPanels()
	{
		UiManager.Instance.CloseView(EUiViewName.DiceGameBadgeSelectView);
		UiManager.Instance.CloseView(EUiViewName.DiceGameLoadoutSelectView);
		CloseItemTips();
	}

	[AsyncStateMachine(typeof(_003CRunRequestAsync_003Ed__99))]
	private UniTask<bool> RunRequestAsync(string name, Func<UniTask> request)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunRequestAsync_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj.request = request;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunRequestAsync_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetUnlockedBadgeSlots(DiceGameViewData snapshot)
	{
		return DiceGameEntryController.GetUnlockedBadgeSlots(ActivityId, snapshot.RankInfo?.RankLevel ?? 0);
	}

	private void PlayPendingBadgeSlotUnlock()
	{
		if (!UnlockAnimArmed || !Visible || UnlockAnimSlotFrom < 0)
		{
			return;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData != null)
		{
			int unlockedBadgeSlots = GetUnlockedBadgeSlots(viewData);
			for (int i = UnlockAnimSlotFrom; i < unlockedBadgeSlots; i++)
			{
				Badges?.GetLayoutItemByIndex(i)?.PlayUnlock();
			}
			UnlockAnimSlotFrom = -1;
		}
	}

	private void Refresh()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		if (ModeSwitching)
		{
			return;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		RefreshRedDots();
		Caption?.SetHelpBtnActive(Mode != EDiceGameAssemblyMode.ReadOnlyDetail);
		UUIText? text = GetText(14);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(Mode == EDiceGameAssemblyMode.PresetDetail);
		}
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(Mode == EDiceGameAssemblyMode.Overview || Mode == EDiceGameAssemblyMode.Editing);
		}
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(Mode == EDiceGameAssemblyMode.Editing);
			}
		}
		UUIItem? item2 = GetItem(22);
		if (item2 != null)
		{
			item2.SetUIActive(viewData != null && Mode == EDiceGameAssemblyMode.Editing && Draft != null);
		}
		if (Mode == EDiceGameAssemblyMode.ReadOnlyDetail && ReadOnlyDetail != null)
		{
			RefreshReadOnlyDetail(viewData);
			RefreshAssemblyScene();
			return;
		}
		if (viewData == null)
		{
			SelectedLoadout = null;
			ShownDetailItems.Clear();
			LoadoutItems?.RefreshByData(Array.Empty<DiceGameAssemblyLoadoutData>());
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText(string.Empty, true);
			}
			CoreBadge?.Refresh(0);
			Badges?.RefreshByData(Array.Empty<DiceGameAssemblyBadgeSlotData>());
			DiceItems?.RefreshByData(Array.Empty<DiceGameAssemblyItemData>());
			EditItems?.RefreshByData(Array.Empty<DiceGameAssemblyItemData>());
			UUIText? text3 = GetText(13);
			if (text3 != null)
			{
				text3.SetText(string.Empty, true);
			}
			UUIText? text4 = GetText(14);
			if (text4 != null)
			{
				text4.SetText(string.Empty, true);
			}
			UUIButtonComponent? button2 = GetButton(7);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(false);
			}
			UUIButtonComponent? button3 = GetButton(11);
			if (button3 != null)
			{
				((UUISelectableComponent)button3).SetSelfInteractive(false);
			}
			ConfirmButton?.SetEnableClick(state: false);
			ConfirmButton2?.SetEnableClick(state: false);
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(17);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			CloseSubPanels();
			UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
			if (loopScrollViewComponent != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(true);
				}
			}
			RefreshAssemblyScene();
			return;
		}
		if (Mode == EDiceGameAssemblyMode.PresetDetail)
		{
			RefreshPresetDetail(viewData);
			RefreshAssemblyScene();
			return;
		}
		if (Mode == EDiceGameAssemblyMode.Editing && Draft != null)
		{
			RefreshEditing(viewData);
			RefreshAssemblyScene();
			return;
		}
		RefreshOverview(viewData);
		if (Mode == EDiceGameAssemblyMode.ChoosingCore)
		{
			ButtonItem? confirmButton = ConfirmButton;
			if (confirmButton != null)
			{
				UUIItem? rootItem = confirmButton.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(false);
				}
			}
			ButtonItem? confirmButton2 = ConfirmButton2;
			if (confirmButton2 != null)
			{
				UUIItem? rootItem2 = confirmButton2.GetRootItem();
				if (rootItem2 != null)
				{
					rootItem2.SetUIActive(false);
				}
			}
			UUIButtonComponent? button4 = GetButton(7);
			if (button4 != null)
			{
				((UUISelectableComponent)button4).SetSelfInteractive(false);
			}
			UUIButtonComponent? button5 = GetButton(11);
			if (button5 != null)
			{
				((UUISelectableComponent)button5).SetSelfInteractive(false);
			}
		}
		RefreshAssemblyScene();
	}

	private void SwitchMode(EDiceGameAssemblyMode mode, Action? onSwitched = null)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (ModeSwitching)
		{
			PendingMode = mode;
			PendingModeSwitched = (Action)Delegate.Combine(PendingModeSwitched, onSwitched);
		}
		else if (mode != Mode && Visible && !IsDestroyOrDestroying && UiViewSequence != null)
		{
			PendingMode = mode;
			PendingModeSwitched = onSwitched;
			UniTaskExtensions.Forget(PlayModeSwitchAsync());
		}
		else
		{
			Mode = mode;
			onSwitched?.Invoke();
			Refresh();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayModeSwitchAsync_003Ed__104))]
	private UniTask PlayModeSwitchAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayModeSwitchAsync_003Ed__104 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayModeSwitchAsync_003Ed__104>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private Action? EndModeSwitch()
	{
		ModeSwitching = false;
		Mode = PendingMode;
		Action? pendingModeSwitched = PendingModeSwitched;
		PendingModeSwitched = null;
		return pendingModeSwitched;
	}

	private void CancelModeSwitch()
	{
		if (ModeSwitching)
		{
			EndModeSwitch();
		}
		UiViewSequence?.StopSequenceByKey("SwitchB");
	}

	private void ShowBoardCoreBadgeTips()
	{
		ShowItemTips(EDiceGameAssemblyItemType.Badge, (Mode != EDiceGameAssemblyMode.PresetDetail) ? (SelectedLoadout?.CoreBadgeId ?? 80894001) : (GetPresetPreview()?.CoreBadgeId ?? 0), -2, -1, Mode == EDiceGameAssemblyMode.PresetDetail || Mode == EDiceGameAssemblyMode.ReadOnlyDetail);
	}

	private Action<int> ShowBoardBadgeTips(int slot)
	{
		return (int id) =>
		{
			ShowItemTips(EDiceGameAssemblyItemType.Badge, id, slot, -1, Mode == EDiceGameAssemblyMode.PresetDetail || Mode == EDiceGameAssemblyMode.ReadOnlyDetail);
		};
	}

	private void ApplyBoardSelection()
	{
		int num = ((Mode == EDiceGameAssemblyMode.Editing) ? (-1) : TipBoardSlot);
		CoreBadge?.SetSelected(num == -2);
		if (Badges != null)
		{
			if (num >= 0)
			{
				Badges.SelectGridProxy(num);
			}
			else
			{
				Badges.DeselectCurrentGridProxy();
			}
		}
		ApplyDetailSelection();
		ApplySceneSelection();
	}

	private void ApplySceneSelection()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		DiceGameAssemblyScene? assemblyScene = AssemblyScene;
		if (assemblyScene == null || !assemblyScene.IsReady)
		{
			return;
		}
		if (Mode == EDiceGameAssemblyMode.Editing && Draft != null)
		{
			AssemblyScene.ApplyDiceSelection(SelectedTab == EDiceGameAssemblyItemType.Dice);
			return;
		}
		if (Mode == EDiceGameAssemblyMode.PresetDetail || Mode == EDiceGameAssemblyMode.ReadOnlyDetail)
		{
			DiceGameTipItem selectedTip = SelectedTip;
			int selectedDiceId = (((object)selectedTip != null && (int)selectedTip.Type == 1) ? selectedTip.Id : 0);
			AssemblyScene.ApplyDiceSelection(selectAll: false, -1, selectedDiceId);
			return;
		}
		if (Mode == EDiceGameAssemblyMode.Overview)
		{
			DiceGameTipItem selectedTip2 = SelectedTip;
			if ((object)selectedTip2 != null && (int)selectedTip2.Type == 1)
			{
				AssemblyScene.ApplyDiceSelection(selectAll: false, TipDiceSlot);
				return;
			}
		}
		AssemblyScene.ApplyDiceSelection(selectAll: false);
	}

	private void ApplyDetailSelection(bool scrollIfNotDisplaying = false)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		if (DiceItems == null)
		{
			return;
		}
		if ((Mode != EDiceGameAssemblyMode.PresetDetail && Mode != EDiceGameAssemblyMode.ReadOnlyDetail) || SelectedTip == null)
		{
			DiceItems.DeselectCurrentGridProxy();
			return;
		}
		EDiceGameAssemblyItemType targetType = (((int)SelectedTip.Type != 1) ? EDiceGameAssemblyItemType.Badge : EDiceGameAssemblyItemType.Dice);
		int num = ShownDetailItems.FindIndex((DiceGameAssemblyItemData item) => item.Type == targetType && item.Id == SelectedTip.Id);
		if (num < 0)
		{
			DiceItems.DeselectCurrentGridProxy();
			return;
		}
		DiceItems.SelectGridProxy(num);
		if (scrollIfNotDisplaying && !DiceItems.IsGridDisplaying(num))
		{
			DiceItems.ScrollToGridIndex(num, playGridAnim: false);
		}
	}

	private int ResolveDetailBadgeBoardSlot(EDiceGameAssemblyItemType type, int id, DiceGameLoadoutSnapshot loadout)
	{
		if (type == EDiceGameAssemblyItemType.Dice || (Mode != EDiceGameAssemblyMode.PresetDetail && Mode != EDiceGameAssemblyMode.ReadOnlyDetail))
		{
			return -1;
		}
		if (DiceGameConfig.Instance.GetCoreBadge(id).HasValue && loadout.CoreBadgeId == id)
		{
			return -2;
		}
		for (int i = 0; i < loadout.BadgeIds.Count; i++)
		{
			if (loadout.BadgeIds[i] == id)
			{
				return i;
			}
		}
		return -1;
	}

	private void RefreshOverview(DiceGameViewData snapshot)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (loopScrollViewComponent != null)
		{
			UUIItem val = ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(17);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		bool flag = !Pending && !BadgeSelectLoading;
		Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
		int num;
		DiceGameActivity valueOrDefault;
		if (!activity.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = activity.GetValueOrDefault();
			num = valueOrDefault.MaxPlanCount;
		}
		int num2 = num;
		int num3 = snapshot.Loadouts.Count;
		if (num2 <= 0 || num3 < num2)
		{
			num3++;
		}
		SelectedIndex = ((num3 == 0) ? (-1) : Math.Clamp(SelectedIndex, 0, num3 - 1));
		List<DiceGameAssemblyLoadoutData> list = new List<DiceGameAssemblyLoadoutData>();
		for (int i = 0; i < num3; i++)
		{
			DiceGameLoadoutSnapshot diceGameLoadoutSnapshot = ((i < snapshot.Loadouts.Count) ? snapshot.Loadouts[i] : null);
			list.Add(new DiceGameAssemblyLoadoutData(i, diceGameLoadoutSnapshot, i == SelectedIndex, diceGameLoadoutSnapshot != null && i == snapshot.CurLoadoutIndex, !flag || Mode != EDiceGameAssemblyMode.Overview, SelectLoadout, ActivityId, snapshot.RankInfo?.RankLevel ?? 0));
		}
		LoadoutItems?.RefreshByData(list, keepContentPosition: false, null, LoadoutAnimPending);
		LoadoutAnimPending = false;
		SelectedLoadout = ((SelectedIndex >= 0 && SelectedIndex < snapshot.Loadouts.Count) ? snapshot.Loadouts[SelectedIndex] : null);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(DiceGameLoadoutRules.LoadoutDisplayName(SelectedLoadout?.Name), true);
		}
		CoreBadge.OnClick = ShowBoardCoreBadgeTips;
		CoreBadge.ShowChangeIndicator = false;
		CoreBadge.Refresh(SelectedLoadout?.CoreBadgeId ?? 80894001);
		List<DiceGameAssemblyBadgeSlotData> list2 = new List<DiceGameAssemblyBadgeSlotData>();
		activity = DiceGameConfig.Instance.GetActivity(ActivityId);
		int num4;
		if (!activity.HasValue)
		{
			num4 = 0;
		}
		else
		{
			valueOrDefault = activity.GetValueOrDefault();
			num4 = valueOrDefault.BadgeEquipMaxCount;
		}
		int num5 = num4;
		int unlockedBadgeSlots = GetUnlockedBadgeSlots(snapshot);
		for (int j = 0; j < num5; j++)
		{
			int num6 = ((SelectedLoadout != null && j < SelectedLoadout.BadgeIds.Count) ? SelectedLoadout.BadgeIds[j] : 0);
			list2.Add(new DiceGameAssemblyBadgeSlotData(new DiceGameEntryBadgeData(num6, j >= unlockedBadgeSlots, ShowBoardBadgeTips(j), num6 > 0)));
		}
		Badges?.RefreshByData(list2, () =>
		{
			ApplyBoardSelection();
			PlayPendingBadgeSlotUnlock();
		});
		ShownDetailItems.Clear();
		DiceItems?.RefreshByData(Array.Empty<DiceGameAssemblyItemData>());
		EditItems?.RefreshByData(Array.Empty<DiceGameAssemblyItemData>());
		UUIText? text2 = GetText(13);
		if (text2 != null)
		{
			text2.SetText((SelectedLoadout == null) ? (ConfigMultiTextLang.GetLocalTextNew("DiceGame_SelectLoadout", (string)null) ?? string.Empty) : (ConfigMultiTextLang.GetLocalTextNew("DiceGame_LoadoutReady", (string)null) ?? string.Empty), true);
		}
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		ConfirmButton?.SetText((SelectedLoadout == null) ? (ConfigMultiTextLang.GetLocalTextNew("FateDice_Build_New", (string)null) ?? string.Empty) : (ConfigMultiTextLang.GetLocalTextNew("FateDice_Build_Edit", (string)null) ?? string.Empty));
		ConfirmButton2?.SetLocalTextNew("FateDice_Build_Activate");
		ButtonItem? confirmButton = ConfirmButton;
		if (confirmButton != null)
		{
			UUIItem? rootItem = confirmButton.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(SelectedIndex >= 0);
			}
		}
		ButtonItem? confirmButton2 = ConfirmButton2;
		if (confirmButton2 != null)
		{
			UUIItem? rootItem2 = confirmButton2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(SelectedLoadout != null && snapshot.CurLoadoutIndex != SelectedIndex);
			}
		}
		ConfirmButton?.SetEnableClick(flag && SelectedIndex >= 0);
		ConfirmButton2?.SetEnableClick(flag && SelectedLoadout != null && snapshot.CurLoadoutIndex != SelectedIndex);
		UUIButtonComponent? button2 = GetButton(7);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(SelectedLoadout != null && snapshot.Loadouts.Count > 1);
			}
		}
		UUIButtonComponent? button3 = GetButton(7);
		if (button3 != null)
		{
			((UUISelectableComponent)button3).SetSelfInteractive(flag && SelectedLoadout != null && snapshot.Loadouts.Count > 1);
		}
	}

	private void RefreshEditing(DiceGameViewData snapshot)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		if (Draft == null)
		{
			return;
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (loopScrollViewComponent != null)
		{
			UUIItem val = ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(17);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		SelectedLoadout = ((SelectedIndex >= 0 && SelectedIndex < snapshot.Loadouts.Count) ? snapshot.Loadouts[SelectedIndex] : null);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(DiceGameLoadoutRules.LoadoutDisplayName(Draft.Name), true);
		}
		CoreBadge.OnClick = OpenCoreBadgeSelect;
		CoreBadge.ShowChangeIndicator = true;
		CoreBadge.Refresh(Draft.CoreBadgeId);
		Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
		int unlockedBadgeSlots = GetUnlockedBadgeSlots(snapshot);
		List<DiceGameAssemblyBadgeSlotData> list = new List<DiceGameAssemblyBadgeSlotData>();
		bool flag = CanEditDraft();
		bool highlightEquipped = SelectedTab == EDiceGameAssemblyItemType.Badge;
		int num = 0;
		while (true)
		{
			int num2 = num;
			int num3;
			if (!activity.HasValue)
			{
				num3 = 0;
			}
			else
			{
				DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
				num3 = valueOrDefault.BadgeEquipMaxCount;
			}
			if (num2 >= num3)
			{
				break;
			}
			int capturedSlotIndex = num;
			int configId = ((num < Draft.BadgeIds.Count) ? Draft.BadgeIds[num] : 0);
			list.Add(new DiceGameAssemblyBadgeSlotData(new DiceGameEntryBadgeData(configId, num >= unlockedBadgeSlots, (int _) =>
			{
				SelectBadgeSlot(capturedSlotIndex);
			}, flag), highlightEquipped));
			num++;
		}
		Badges?.RefreshByData(list, ApplyBoardSelection);
		RefreshTabs(flag);
		ShownEditItems = GetOrderedEditItems(snapshot);
		EditItems?.RefreshByData(ShownEditItems, keepContentPosition: false, null, EditItemsAnimPending);
		EditItemsAnimPending = false;
		ShownDetailItems.Clear();
		DiceItems?.RefreshByData(Array.Empty<DiceGameAssemblyItemData>());
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(11);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(flag);
		}
		ButtonItem? confirmButton = ConfirmButton;
		if (confirmButton != null)
		{
			UUIItem? rootItem = confirmButton.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(true);
			}
		}
		ButtonItem? confirmButton2 = ConfirmButton2;
		if (confirmButton2 != null)
		{
			UUIItem? rootItem2 = confirmButton2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
		}
		ConfirmButton?.SetLocalTextNew("FateDice_Build_UsePlan");
		ConfirmButton2?.SetLocalTextNew("FateDice_Build_Comfirm");
		ConfirmButton?.SetEnableClick(flag);
		ConfirmButton2?.SetEnableClick(flag && activity.HasValue);
		RefreshItemTips();
	}

	private bool CanEditDraft()
	{
		if (Visible && !IsDestroyOrDestroying && !Pending && !BadgeSelectLoading && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameBadgeSelectView) && !UiManager.Instance.IsViewOpen(EUiViewName.DiceGameLoadoutSelectView) && Mode == EDiceGameAssemblyMode.Editing)
		{
			return Draft != null;
		}
		return false;
	}

	private static (EDiceGameAssemblyItemType, int, int) GetEditItemKey(DiceGameAssemblyItemData item)
	{
		return (item.Type, item.Id, item.CopyIndex);
	}

	private List<DiceGameAssemblyItemData> BuildEditItems(DiceGameViewData snapshot)
	{
		if (SelectedTab != EDiceGameAssemblyItemType.Badge)
		{
			return BuildAvailableItems(snapshot);
		}
		return BuildBadgeSelectionItems(snapshot);
	}

	private List<DiceGameAssemblyItemData> GetOrderedEditItems(DiceGameViewData snapshot)
	{
		List<DiceGameAssemblyItemData> list = BuildEditItems(snapshot);
		if (FilterSort == null)
		{
			return list;
		}
		HashSet<(EDiceGameAssemblyItemType, int, int)> hashSet = new HashSet<(EDiceGameAssemblyItemType, int, int)>();
		foreach (DiceGameAssemblyItemData item in list)
		{
			hashSet.Add(GetEditItemKey(item));
		}
		if (EditItemsDirty || !hashSet.SetEquals(EditItemsSourceKeys))
		{
			EditItemsDirty = false;
			EditItemsSourceKeys.Clear();
			EditItemsSourceKeys.UnionWith(hashSet);
			EquippedDiceCopies.Clear();
			list = BuildEditItems(snapshot);
			ReloadingEditItems = true;
			try
			{
				FilterSort.UpdateData(EditItemsGroupId, list);
			}
			finally
			{
				ReloadingEditItems = false;
			}
		}
		Dictionary<(EDiceGameAssemblyItemType, int, int), DiceGameAssemblyItemData> dictionary = new Dictionary<(EDiceGameAssemblyItemType, int, int), DiceGameAssemblyItemData>();
		foreach (DiceGameAssemblyItemData item2 in list)
		{
			dictionary[GetEditItemKey(item2)] = item2;
		}
		List<DiceGameAssemblyItemData> list2 = new List<DiceGameAssemblyItemData>(EditItemsOrder.Count);
		foreach (var item3 in EditItemsOrder)
		{
			if (dictionary.TryGetValue(item3, out var value))
			{
				list2.Add(value);
			}
		}
		return list2;
	}

	private void OnEditItemsFilterSorted(List<DiceGameAssemblyItemData> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		EditItemsOrder.Clear();
		foreach (DiceGameAssemblyItemData data in dataList)
		{
			EditItemsOrder.Add(GetEditItemKey(data));
		}
		if (!ReloadingEditItems)
		{
			EquippedDiceCopies.Clear();
			if (CanEditDraft())
			{
				CloseItemTips();
				Refresh();
			}
		}
	}

	private void RefreshTabs(bool interactive)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameAssemblyTabData> list = new List<DiceGameAssemblyTabData>();
		EDiceGameAssemblyItemType[] array = new EDiceGameAssemblyItemType[2]
		{
			EDiceGameAssemblyItemType.Dice,
			EDiceGameAssemblyItemType.Badge
		};
		foreach (EDiceGameAssemblyItemType eDiceGameAssemblyItemType in array)
		{
			EUiTabViewName eUiTabViewName = ((eDiceGameAssemblyItemType == EDiceGameAssemblyItemType.Dice) ? EUiTabViewName.DiceGameDiceCollectView : EUiTabViewName.DiceGameBadgeCollectView);
			string icon = string.Empty;
			foreach (UiDynamicTab viewTab in DynamicTabConfig.Instance.GetViewTabList(EUiViewName.DiceGameCollectView))
			{
				UiDynamicTab current = viewTab;
				if (current.ChildViewName == eUiTabViewName)
				{
					icon = current.Icon;
					break;
				}
			}
			list.Add(new DiceGameAssemblyTabData(eDiceGameAssemblyItemType, icon, eDiceGameAssemblyItemType == SelectedTab, interactive, SelectTab, (eDiceGameAssemblyItemType == EDiceGameAssemblyItemType.Dice) ? DiceGameModel.Instance.HasNewDice(ActivityId) : DiceGameModel.Instance.HasNewBadge(ActivityId)));
		}
		Tabs?.RefreshByData(list);
	}

	private void SelectTab(EDiceGameAssemblyItemType type)
	{
		if (CanEditDraft())
		{
			if (SelectedTab != type)
			{
				EditItemsDirty = true;
			}
			SetSelectedTab(type);
			SelectedBadgeSlot = -1;
			CloseItemTips();
			Refresh();
		}
	}

	private void SetSelectedTab(EDiceGameAssemblyItemType type)
	{
		if (SelectedTab != type)
		{
			if (Mode == EDiceGameAssemblyMode.Editing || Mode == EDiceGameAssemblyMode.ChoosingCore)
			{
				MarkTabRead(SelectedTab);
			}
			SelectedTab = type;
			EditItemsAnimPending = true;
		}
	}

	private void MarkTabRead(EDiceGameAssemblyItemType type)
	{
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData == null)
		{
			return;
		}
		List<int> list = new List<int>();
		if (type == EDiceGameAssemblyItemType.Badge)
		{
			foreach (DiceGameBadgeSnapshot badge in viewData.BadgeList)
			{
				list.Add(badge.Id);
			}
		}
		else
		{
			foreach (DiceGameDiceSnapshot dice in viewData.DiceList)
			{
				if (dice.Num > 0)
				{
					list.Add(dice.Id);
				}
			}
		}
		DiceGameModel.Instance.MarkItemsRead(ActivityId, list);
	}

	private void SelectLoadout(int index)
	{
		if (!Pending && !BadgeSelectLoading && Mode == EDiceGameAssemblyMode.Overview)
		{
			SelectedIndex = index;
			CloseItemTips();
			Refresh();
		}
	}

	private void OnPrimaryButton()
	{
		if (Mode == EDiceGameAssemblyMode.ReadOnlyDetail)
		{
			CloseMe();
		}
		else
		{
			if (Pending || BadgeSelectLoading)
			{
				return;
			}
			if (Mode == EDiceGameAssemblyMode.PresetDetail)
			{
				ReturnToPresetSelection();
				return;
			}
			DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
			if (viewData == null)
			{
				return;
			}
			if (Mode == EDiceGameAssemblyMode.Editing)
			{
				if (CanEditDraft())
				{
					OpenPresetSelection(0);
				}
			}
			else if (Mode == EDiceGameAssemblyMode.Overview)
			{
				BeginEditing(viewData);
			}
		}
	}

	private void OnSecondaryButton()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (Mode != EDiceGameAssemblyMode.ReadOnlyDetail)
		{
			if (Mode == EDiceGameAssemblyMode.PresetDetail)
			{
				ApplySelectedPreset(PreviewPresetId);
			}
			else if (Mode == EDiceGameAssemblyMode.Editing)
			{
				UniTaskExtensions.Forget(SaveAsync());
			}
			else
			{
				UniTaskExtensions.Forget(UseAsync());
			}
		}
	}

	private void OpenRename()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		int activityId;
		int index;
		DiceGameLoadoutDraft draft;
		if (SelectedIndex >= 0 && CanEditDraft())
		{
			CloseItemTips();
			activityId = ActivityId;
			index = SelectedIndex;
			draft = Draft;
			UiManager instance = UiManager.Instance;
			EUiViewName diceGameConfirmView = EUiViewName.DiceGameConfirmView;
			string title = ConfigMultiTextLang.GetLocalTextNew("FateDice_Popup_Title_EditName", (string)null) ?? string.Empty;
			string name = DiceGameLoadoutRules.LoadoutDisplayName(draft?.Name ?? string.Empty);
			Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
			int maxLength;
			if (!activity.HasValue)
			{
				maxLength = 0;
			}
			else
			{
				DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
				maxLength = valueOrDefault.PlanNameMaxLength;
			}
			instance.OpenView(diceGameConfirmView, new DiceGameRenameData(title, name, maxLength, Rename));
		}
		UniTask<ErrorCode> Rename(string input)
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			if (!Visible || IsDestroyOrDestroying || Pending || SelectedIndex != index || Draft != draft)
			{
				return UniTask.FromResult<ErrorCode>((ErrorCode)3);
			}
			input = input.Trim();
			Nullable activity2 = DiceGameConfig.Instance.GetActivity(activityId);
			int num;
			if (!activity2.HasValue)
			{
				num = 0;
			}
			else
			{
				DiceGameActivity valueOrDefault2 = activity2.GetValueOrDefault();
				num = valueOrDefault2.PlanNameMaxLength;
			}
			int num2 = num;
			if (string.IsNullOrEmpty(input) || (num2 > 0 && StringUtils.GetStringRealCount(input) > num2))
			{
				return UniTask.FromResult<ErrorCode>((ErrorCode)3);
			}
			if (Mode != EDiceGameAssemblyMode.Editing || draft == null)
			{
				return UniTask.FromResult<ErrorCode>((ErrorCode)3);
			}
			draft.Name = input;
			Refresh();
			return UniTask.FromResult<ErrorCode>((ErrorCode)0);
		}
	}

	private void BeginEditing(DiceGameViewData snapshot)
	{
		if (SelectedIndex >= 0 && SelectedIndex <= snapshot.Loadouts.Count && !Pending)
		{
			SelectedLoadout = ((SelectedIndex < snapshot.Loadouts.Count) ? snapshot.Loadouts[SelectedIndex] : null);
			Draft = ((SelectedLoadout == null) ? DiceGameLoadoutDraft.CreateNew() : new DiceGameLoadoutDraft(SelectedLoadout));
			SelectedBadgeSlot = -1;
			SelectedTab = EDiceGameAssemblyItemType.Dice;
			EditItemsDirty = true;
			EditItemsAnimPending = true;
			CloseItemTips();
			if (SelectedLoadout == null)
			{
				SwitchMode(EDiceGameAssemblyMode.ChoosingCore, OpenCoreBadgeSelect);
			}
			else
			{
				SwitchMode(EDiceGameAssemblyMode.Editing);
			}
		}
	}

	private void ExitEditing()
	{
		Draft = null;
		CloseSubPanels();
		SelectedBadgeSlot = -1;
		SwitchMode(EDiceGameAssemblyMode.Overview);
	}

	private void OnCloseRequested()
	{
		if (Pending || ModeSwitching)
		{
			return;
		}
		if (SelectedTip != null)
		{
			CloseItemTips();
			return;
		}
		if (Mode == EDiceGameAssemblyMode.ReadOnlyDetail)
		{
			CloseMe();
			return;
		}
		if (Mode == EDiceGameAssemblyMode.PresetDetail)
		{
			ReturnToPresetSelection();
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DiceGameLoadoutSelectView))
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameLoadoutSelectView);
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DiceGameBadgeSelectView))
		{
			UiManager.Instance.CloseView(EUiViewName.DiceGameBadgeSelectView);
			return;
		}
		if (Mode == EDiceGameAssemblyMode.ChoosingCore)
		{
			ExitEditing();
			return;
		}
		if (Mode != EDiceGameAssemblyMode.Editing || Draft == null || !IsDraftDirty())
		{
			if (Mode == EDiceGameAssemblyMode.Editing)
			{
				ExitEditing();
			}
			else
			{
				CloseMe();
			}
			return;
		}
		DiceGameLoadoutDraft draft = Draft;
		DiceGameUiDialog.Confirm(ConfigMultiTextLang.GetLocalTextNew("FateDice_Popup_Title_Unsave", (string)null) ?? string.Empty, ConfigMultiTextLang.GetLocalTextNew("FateDice_Popup_Content_Unsave", (string)null) ?? string.Empty, () =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (IsCurrent())
			{
				UniTaskExtensions.Forget(SaveAsync());
			}
		}, () =>
		{
			if (IsCurrent())
			{
				ExitEditing();
			}
		}, EDiceGameConfirmId.AssemblyUnsave, dismissInvokesCancel: false);
		bool IsCurrent()
		{
			if (Visible && !IsDestroyOrDestroying && !Pending && !ModeSwitching)
			{
				return Draft == draft;
			}
			return false;
		}
	}

	private bool IsDraftDirty()
	{
		if (Draft == null)
		{
			return false;
		}
		if (SelectedLoadout == null)
		{
			if (Draft.CoreBadgeId == 0 && Draft.BadgeIds.Count <= 0)
			{
				return Draft.DiceConfIds.Count > 0;
			}
			return true;
		}
		return !Draft.Matches(SelectedLoadout);
	}

	private List<DiceGameAssemblyItemData> BuildAvailableItems(DiceGameViewData snapshot)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameAssemblyItemData> list = new List<DiceGameAssemblyItemData>();
		foreach (DiceGameDiceSnapshot dice2 in snapshot.DiceList)
		{
			if (dice2.Id <= 0 || dice2.Num <= 0)
			{
				continue;
			}
			Nullable dice = DiceGameConfig.Instance.GetDice(dice2.Id);
			if (!dice.HasValue)
			{
				continue;
			}
			List<int> equippedDiceCopies = GetEquippedDiceCopies(dice2.Id, Count(Draft.DiceConfIds, dice2.Id), dice2.Num);
			for (int i = 0; i < dice2.Num; i++)
			{
				bool flag = equippedDiceCopies.Contains(i);
				int id = dice2.Id;
				bool equipped = flag;
				DiceGameDice value = dice.Value;
				bool recommended = value.Recommend == Draft.CoreBadgeId;
				int copyIndex = i;
				value = dice.Value;
				int disabled;
				if (value.IsRed && !flag)
				{
					int num = CountRedDice(Draft.DiceConfIds);
					Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
					int val;
					if (!activity.HasValue)
					{
						val = 1;
					}
					else
					{
						DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
						val = valueOrDefault.RedDiceEquipMaxCount;
					}
					disabled = ((num >= Math.Min(1, val)) ? 1 : 0);
				}
				else
				{
					disabled = 0;
				}
				list.Add(CreateAssemblyItemData(EDiceGameAssemblyItemType.Dice, id, equipped ? 1 : 0, 1, recommended, readOnly: false, copyIndex, (byte)disabled != 0));
			}
		}
		list.Sort(CompareAssemblyItem);
		return list;
	}

	private List<int> GetEquippedDiceCopies(int id, int equipped, int owned)
	{
		if (!EquippedDiceCopies.TryGetValue(id, out List<int> value))
		{
			value = (EquippedDiceCopies[id] = new List<int>());
		}
		value.RemoveAll((int index) => index >= owned);
		while (value.Count > equipped)
		{
			value.RemoveAt(value.Count - 1);
		}
		int num = 0;
		while (value.Count < equipped && num < owned)
		{
			if (!value.Contains(num))
			{
				value.Add(num);
			}
			num++;
		}
		return value;
	}

	private List<DiceGameAssemblyItemData> BuildBadgeSelectionItems(DiceGameViewData snapshot)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameAssemblyItemData> list = new List<DiceGameAssemblyItemData>();
		if (Draft == null)
		{
			return list;
		}
		foreach (DiceGameBadgeSnapshot badge2 in snapshot.BadgeList)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(badge2.Id);
			if (badge2.Id > 0 && badge.HasValue)
			{
				int id = badge2.Id;
				bool equipped = Draft.BadgeIds.Contains(badge2.Id);
				DiceGameBadge value = badge.Value;
				list.Add(CreateAssemblyItemData(EDiceGameAssemblyItemType.Badge, id, equipped ? 1 : 0, 1, value.Recommend == Draft.CoreBadgeId));
			}
		}
		list.Sort(CompareAssemblyItem);
		return list;
	}

	private DiceGameAssemblyItemData CreateAssemblyItemData(EDiceGameAssemblyItemType type, int id, int equipped, int owned, bool recommended, bool readOnly = false, int copyIndex = 0, bool disabled = false)
	{
		DiceGameLoadoutDraft draft = Draft;
		EDiceGameAssemblyMode mode = Mode;
		int presetId = PreviewPresetId;
		bool recommended2 = recommended;
		DiceGameLoadoutDraft draft2 = draft;
		Action<EDiceGameAssemblyItemType, int> onAdd = (EDiceGameAssemblyItemType itemType, int itemId) =>
		{
			if (IsCurrent() && !readOnly)
			{
				AddItem(itemType, itemId, copyIndex);
			}
		};
		Action<EDiceGameAssemblyItemType, int> onRemove = (EDiceGameAssemblyItemType itemType, int itemId) =>
		{
			if (IsCurrent() && !readOnly)
			{
				RemoveItem(itemType, itemId, copyIndex);
			}
		};
		Action<EDiceGameAssemblyItemType, int> onShowTips = (EDiceGameAssemblyItemType itemType, int itemId) =>
		{
			if (IsCurrent())
			{
				ShowItemTips(itemType, itemId);
			}
		};
		bool interactive = readOnly || CanEditDraft();
		bool readOnly2 = readOnly;
		int opponent;
		if (Mode == EDiceGameAssemblyMode.ReadOnlyDetail)
		{
			DiceGameLoadoutDetailData? readOnlyDetail = ReadOnlyDetail;
			opponent = (((object)readOnlyDetail != null && readOnlyDetail.NpcId > 0) ? 1 : 0);
		}
		else
		{
			opponent = 0;
		}
		return new DiceGameAssemblyItemData(type, id, equipped, owned, recommended2, draft2, onAdd, onRemove, onShowTips, interactive, readOnly2, (byte)opponent != 0, copyIndex, disabled, Mode != EDiceGameAssemblyMode.PresetDetail, ActivityId);
		bool IsCurrent()
		{
			if (Visible && !IsDestroyOrDestroying && !ModeSwitching && Draft == draft && Mode == mode)
			{
				if (readOnly)
				{
					return PreviewPresetId == presetId;
				}
				return true;
			}
			return false;
		}
	}

	private static int CompareAssemblyItem(DiceGameAssemblyItemData left, DiceGameAssemblyItemData right)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		int num = left.Type.CompareTo(right.Type);
		if (num != 0)
		{
			return num;
		}
		int num2 = right.EquippedCount.CompareTo(left.EquippedCount);
		if (num2 != 0)
		{
			return num2;
		}
		int num3 = right.Recommended.CompareTo(left.Recommended);
		if (num3 != 0)
		{
			return num3;
		}
		int num4;
		DiceGameBadge valueOrDefault;
		DiceGameDice valueOrDefault2;
		if (left.Type != EDiceGameAssemblyItemType.Dice)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(left.Id);
			if (!badge.HasValue)
			{
				num4 = 0;
			}
			else
			{
				valueOrDefault = badge.GetValueOrDefault();
				num4 = valueOrDefault.SortIndex;
			}
		}
		else
		{
			Nullable dice = DiceGameConfig.Instance.GetDice(left.Id);
			if (!dice.HasValue)
			{
				num4 = 0;
			}
			else
			{
				valueOrDefault2 = dice.GetValueOrDefault();
				num4 = valueOrDefault2.SortIndex;
			}
		}
		int num5 = num4;
		int num6;
		if (right.Type != EDiceGameAssemblyItemType.Dice)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(right.Id);
			if (!badge.HasValue)
			{
				num6 = 0;
			}
			else
			{
				valueOrDefault = badge.GetValueOrDefault();
				num6 = valueOrDefault.SortIndex;
			}
		}
		else
		{
			Nullable dice = DiceGameConfig.Instance.GetDice(right.Id);
			if (!dice.HasValue)
			{
				num6 = 0;
			}
			else
			{
				valueOrDefault2 = dice.GetValueOrDefault();
				num6 = valueOrDefault2.SortIndex;
			}
		}
		int value = num6;
		int num7 = num5.CompareTo(value);
		if (num7 != 0)
		{
			return num7;
		}
		int num8 = left.Id.CompareTo(right.Id);
		if (num8 == 0)
		{
			return left.CopyIndex.CompareTo(right.CopyIndex);
		}
		return num8;
	}

	private static int CompareDetailItem(DiceGameAssemblyItemData left, DiceGameAssemblyItemData right)
	{
		int num = Group(left).CompareTo(Group(right));
		if (num != 0)
		{
			return num;
		}
		int num2 = Rarity(right).CompareTo(Rarity(left));
		if (num2 == 0)
		{
			return left.Id.CompareTo(right.Id);
		}
		return num2;
		static EDetailItemGroup Group(DiceGameAssemblyItemData item)
		{
			if (item.Type != EDiceGameAssemblyItemType.Dice)
			{
				if (!DiceGameConfig.Instance.GetCoreBadge(item.Id).HasValue)
				{
					return EDetailItemGroup.Badge;
				}
				return EDetailItemGroup.Core;
			}
			return EDetailItemGroup.Dice;
		}
		static int Rarity(DiceGameAssemblyItemData item)
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			if (item.Type != EDiceGameAssemblyItemType.Dice)
			{
				Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(item.Id);
				if (!coreBadge.HasValue)
				{
					Nullable badge = DiceGameConfig.Instance.GetBadge(item.Id);
					if (!badge.HasValue)
					{
						return 0;
					}
					DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
					return valueOrDefault.Rarity;
				}
				DiceGameCoreBadge valueOrDefault2 = coreBadge.GetValueOrDefault();
				return valueOrDefault2.Rarity;
			}
			Nullable dice = DiceGameConfig.Instance.GetDice(item.Id);
			if (!dice.HasValue)
			{
				return 0;
			}
			DiceGameDice valueOrDefault3 = dice.GetValueOrDefault();
			return valueOrDefault3.Rarity;
		}
	}

	private static int Count(IReadOnlyList<int> values, int id)
	{
		int num = 0;
		foreach (int value in values)
		{
			if (value == id)
			{
				num++;
			}
		}
		return num;
	}

	private void AddItem(EDiceGameAssemblyItemType type, int id, int copyIndex)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (!CanEditDraft())
		{
			return;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
		if (viewData == null || !activity.HasValue)
		{
			return;
		}
		if (type == EDiceGameAssemblyItemType.Dice)
		{
			int num = 0;
			foreach (DiceGameDiceSnapshot dice2 in viewData.DiceList)
			{
				if (dice2.Id == id)
				{
					num = dice2.Num;
					break;
				}
			}
			if (Count(Draft.DiceConfIds, id) >= num)
			{
				return;
			}
			Nullable dice = DiceGameConfig.Instance.GetDice(id);
			if (!dice.HasValue)
			{
				return;
			}
			DiceGameDice value = dice.Value;
			DiceGameActivity value2;
			if (value.IsRed)
			{
				int num2 = CountRedDice(Draft.DiceConfIds);
				value2 = activity.Value;
				if (num2 >= Math.Min(1, value2.RedDiceEquipMaxCount))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("FateDice_Popup_Tips_OnlyRed");
					return;
				}
			}
			int count = Draft.DiceConfIds.Count;
			value2 = activity.Value;
			if (count >= value2.DiceEquipMaxCount)
			{
				return;
			}
			Draft.DiceConfIds.Add(id);
			if (copyIndex >= 0 && copyIndex < num)
			{
				List<int> equippedDiceCopies = GetEquippedDiceCopies(id, Count(Draft.DiceConfIds, id) - 1, num);
				if (!equippedDiceCopies.Contains(copyIndex))
				{
					equippedDiceCopies.Add(copyIndex);
				}
			}
		}
		else
		{
			if (SelectedBadgeSlot >= 0)
			{
				ApplyBadgeSelection(SelectedBadgeSlot, id);
				return;
			}
			if (Draft.BadgeIds.Count >= GetUnlockedBadgeSlots(viewData) || Draft.BadgeIds.Contains(id) || !DiceGameLoadoutRules.OwnsBadge(viewData, id) || !DiceGameConfig.Instance.GetBadge(id).HasValue)
			{
				return;
			}
			Draft.BadgeIds.Add(id);
		}
		Refresh();
	}

	private void RemoveItem(EDiceGameAssemblyItemType type, int id, int copyIndex)
	{
		if (!CanEditDraft())
		{
			return;
		}
		if (type == EDiceGameAssemblyItemType.Dice)
		{
			if (Draft.DiceConfIds.Remove(id) && EquippedDiceCopies.TryGetValue(id, out List<int> value))
			{
				value.Remove(copyIndex);
			}
		}
		else
		{
			Draft.BadgeIds.Remove(id);
			SelectedBadgeSlot = -1;
		}
		Refresh();
	}

	private void SelectBadgeSlot(int slotIndex)
	{
		if (!CanEditDraft())
		{
			return;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData != null && slotIndex >= 0 && slotIndex < GetUnlockedBadgeSlots(viewData))
		{
			SelectedBadgeSlot = -1;
			if (SelectedTab != EDiceGameAssemblyItemType.Badge)
			{
				EditItemsDirty = true;
				SetSelectedTab(EDiceGameAssemblyItemType.Badge);
			}
			int num = ((slotIndex < Draft.BadgeIds.Count) ? Draft.BadgeIds[slotIndex] : 0);
			if (num <= 0)
			{
				CloseItemTips();
			}
			Refresh();
			if (num > 0)
			{
				ScrollToEditItem(EDiceGameAssemblyItemType.Badge, num);
				ShowItemTips(EDiceGameAssemblyItemType.Badge, num);
			}
		}
	}

	private void OpenCoreBadgeSelect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(OpenCoreBadgeSelectAsync());
	}

	[AsyncStateMachine(typeof(_003COpenCoreBadgeSelectAsync_003Ed__143))]
	private UniTask OpenCoreBadgeSelectAsync(int initialCoreBadgeId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenCoreBadgeSelectAsync_003Ed__143 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.initialCoreBadgeId = initialCoreBadgeId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenCoreBadgeSelectAsync_003Ed__143>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyBadgeSelection(int slotIndex, int badgeId)
	{
		if (!CanEditDraft() || slotIndex < 0)
		{
			return;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData == null || slotIndex >= GetUnlockedBadgeSlots(viewData))
		{
			return;
		}
		if (badgeId > 0)
		{
			if (!DiceGameLoadoutRules.OwnsBadge(viewData, badgeId) || !DiceGameConfig.Instance.GetBadge(badgeId).HasValue)
			{
				return;
			}
			for (int i = 0; i < Draft.BadgeIds.Count; i++)
			{
				if (i != slotIndex && Draft.BadgeIds[i] == badgeId)
				{
					return;
				}
			}
		}
		if (slotIndex < Draft.BadgeIds.Count)
		{
			if (badgeId > 0)
			{
				Draft.BadgeIds[slotIndex] = badgeId;
			}
			else
			{
				Draft.BadgeIds.RemoveAt(slotIndex);
			}
		}
		else if (badgeId > 0)
		{
			Draft.BadgeIds.Add(badgeId);
		}
		SelectedBadgeSlot = -1;
		Refresh();
	}

	private void ApplyCoreBadgeSelection(int badgeId)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (Pending || Draft == null || badgeId <= 0 || !Visible || IsDestroyOrDestroying || (Mode != EDiceGameAssemblyMode.Editing && Mode != EDiceGameAssemblyMode.ChoosingCore))
		{
			return;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData == null)
		{
			return;
		}
		Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(badgeId);
		int? num;
		if (!coreBadge.HasValue)
		{
			num = null;
		}
		else
		{
			DiceGameCoreBadge valueOrDefault = coreBadge.GetValueOrDefault();
			num = valueOrDefault.ActivityId;
		}
		if (num != ActivityId)
		{
			return;
		}
		foreach (DiceGameCoreBadgeSnapshot coreBadge2 in viewData.CoreBadges)
		{
			if (coreBadge2.Id == badgeId)
			{
				Draft.CoreBadgeId = badgeId;
				EditItemsDirty = true;
				SwitchMode(EDiceGameAssemblyMode.Editing);
				break;
			}
		}
	}

	private static int CountRedDice(IReadOnlyList<int> ids)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (int id in ids)
		{
			Nullable dice = DiceGameConfig.Instance.GetDice(id);
			if (dice.HasValue)
			{
				DiceGameDice valueOrDefault = dice.GetValueOrDefault();
				if (valueOrDefault.IsRed)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void OpenPresetSelection(int coreBadgeId, bool returningFromDetail = false, bool fromCore = false)
	{
		if (Pending || Draft == null || !Visible || IsDestroyOrDestroying || UiManager.Instance.IsViewOpen(EUiViewName.DiceGameLoadoutSelectView))
		{
			return;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData == null || (coreBadgeId > 0 && !DiceGameLoadoutRules.OwnsCoreBadge(viewData, coreBadgeId)))
		{
			return;
		}
		DiceGameLoadoutDraft draft = Draft;
		if (!returningFromDetail)
		{
			PresetReturnMode = Mode;
			PresetReturnToCore = fromCore;
		}
		PresetCoreBadgeId = coreBadgeId;
		CloseItemTips();
		UiManager.Instance.OpenViewWithLayer(EUiViewName.DiceGameLoadoutSelectView, ELayerType.Pop, new DiceGamePresetSelectParam(ActivityId, PreviewPresetId, (int presetId) =>
		{
			if (IsCurrent())
			{
				PreviewPresetId = presetId;
				SwitchMode(EDiceGameAssemblyMode.PresetDetail);
				UiManager.Instance.CloseView(EUiViewName.DiceGameBadgeSelectView);
			}
		}, (int presetId) =>
		{
			if (IsCurrent())
			{
				ApplySelectedPreset(presetId);
			}
		}, () =>
		{
			if (IsCurrent())
			{
				Refresh();
			}
		}));
		bool IsCurrent()
		{
			if (Visible && !IsDestroyOrDestroying)
			{
				return Draft == draft;
			}
			return false;
		}
	}

	private void ReturnToPresetSelection()
	{
		if (!Pending && Mode == EDiceGameAssemblyMode.PresetDetail)
		{
			CloseItemTips();
			SwitchMode(PresetReturnMode, () =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(ReopenPresetSelectionAsync());
			});
		}
	}

	[AsyncStateMachine(typeof(_003CReopenPresetSelectionAsync_003Ed__149))]
	private UniTask ReopenPresetSelectionAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReopenPresetSelectionAsync_003Ed__149 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReopenPresetSelectionAsync_003Ed__149>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowDetailPanels(string title)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		if (loopScrollViewComponent != null)
		{
			UUIItem val = ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(11);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(false);
		}
		UUIText? text = GetText(28);
		if (text != null)
		{
			text.SetText(title, true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(title, true);
		}
	}

	private void AddDetailDiceItems(List<DiceGameAssemblyItemData> items, IReadOnlyList<int> ids, DiceGameViewData? snapshot)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int id in ids)
		{
			if (hashSet.Add(id))
			{
				int owned = ((snapshot != null) ? DiceGameLoadoutRules.OwnedDiceCount(snapshot, id) : 0);
				items.Add(CreateAssemblyItemData(EDiceGameAssemblyItemType.Dice, id, Count(ids, id), owned, recommended: false, readOnly: true));
			}
		}
	}

	private void RefreshReadOnlyDetail(DiceGameViewData? snapshot)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		DiceGameLoadoutSnapshot diceGameLoadoutSnapshot = (SelectedLoadout = ReadOnlyDetail.Loadout);
		Nullable npc = DiceGameConfig.Instance.GetNpc(ReadOnlyDetail.NpcId);
		ShowDetailPanels(npc.HasValue ? DiceGameEntryController.GetNpcName(ReadOnlyDetail.NpcId) : DiceGameLoadoutRules.LoadoutDisplayName(diceGameLoadoutSnapshot.Name));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(13);
		string textStringId;
		if (!npc.HasValue)
		{
			textStringId = "DiceGame_OpponentDetails";
		}
		else
		{
			DiceGameNpc value = npc.Value;
			textStringId = value.Desc;
		}
		instance.SetLocalTextNew(text, textStringId);
		CoreBadge.OnClick = ShowBoardCoreBadgeTips;
		CoreBadge.ShowChangeIndicator = false;
		CoreBadge.Refresh(diceGameLoadoutSnapshot.CoreBadgeId);
		List<DiceGameAssemblyBadgeSlotData> list = new List<DiceGameAssemblyBadgeSlotData>();
		Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
		int num;
		if (!activity.HasValue)
		{
			num = diceGameLoadoutSnapshot.BadgeIds.Count;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num = valueOrDefault.BadgeEquipMaxCount;
		}
		int num2 = num;
		for (int i = 0; i < num2; i++)
		{
			list.Add(new DiceGameAssemblyBadgeSlotData(new DiceGameEntryBadgeData((i < diceGameLoadoutSnapshot.BadgeIds.Count) ? diceGameLoadoutSnapshot.BadgeIds[i] : 0, Locked: false, ShowBoardBadgeTips(i), Interactive: true, ShowEmptyAdd: false, ShowUnused: true)));
		}
		Badges?.RefreshByData(list, ApplyBoardSelection);
		List<DiceGameAssemblyItemData> list2 = new List<DiceGameAssemblyItemData>();
		AddDetailDiceItems(list2, diceGameLoadoutSnapshot.DiceConfIds, snapshot);
		if (diceGameLoadoutSnapshot.CoreBadgeId > 0)
		{
			list2.Add(CreateAssemblyItemData(EDiceGameAssemblyItemType.Badge, diceGameLoadoutSnapshot.CoreBadgeId, 1, (snapshot != null && DiceGameLoadoutRules.OwnsCoreBadge(snapshot, diceGameLoadoutSnapshot.CoreBadgeId)) ? 1 : 0, recommended: false, readOnly: true));
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int badgeId in diceGameLoadoutSnapshot.BadgeIds)
		{
			if (badgeId > 0 && hashSet.Add(badgeId))
			{
				list2.Add(CreateAssemblyItemData(EDiceGameAssemblyItemType.Badge, badgeId, Count(diceGameLoadoutSnapshot.BadgeIds, badgeId), (snapshot != null && DiceGameLoadoutRules.OwnsBadge(snapshot, badgeId)) ? 1 : 0, recommended: false, readOnly: true));
			}
		}
		list2.Sort(CompareDetailItem);
		ShownDetailItems = list2;
		DiceItems?.RefreshByData(list2, keepContentPosition: false, () =>
		{
			ApplyDetailSelection();
		});
		UUIText? text2 = GetText(14);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		ButtonItem? confirmButton = ConfirmButton;
		if (confirmButton != null)
		{
			UUIItem? rootItem = confirmButton.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
		}
		ButtonItem? confirmButton2 = ConfirmButton2;
		if (confirmButton2 != null)
		{
			UUIItem? rootItem2 = confirmButton2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(false);
			}
		}
		RefreshItemTips();
	}

	private void RefreshPresetDetail(DiceGameViewData snapshot)
	{
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DiceGameLoadoutRules.TryGetPreset(ActivityId, PreviewPresetId, out var preset);
		ShowDetailPanels(flag ? (ConfigMultiTextLang.GetLocalTextNew(preset.Name, (string)null) ?? string.Empty) : string.Empty);
		UUIText? text = GetText(13);
		if (text != null)
		{
			text.SetText(flag ? (ConfigMultiTextLang.GetLocalTextNew(preset.Desc, (string)null) ?? string.Empty) : string.Empty, true);
		}
		CoreBadge.OnClick = ShowBoardCoreBadgeTips;
		CoreBadge.ShowChangeIndicator = false;
		CoreBadge.Refresh(flag ? preset.CoreBadgeId : 0);
		List<DiceGameAssemblyBadgeSlotData> list = new List<DiceGameAssemblyBadgeSlotData>();
		List<DiceGameAssemblyItemData> list2 = new List<DiceGameAssemblyItemData>();
		if (flag && Draft != null)
		{
			if (preset.CoreBadgeId > 0)
			{
				list2.Add(CreateAssemblyItemData(EDiceGameAssemblyItemType.Badge, preset.CoreBadgeId, 1, DiceGameLoadoutRules.OwnsCoreBadge(snapshot, preset.CoreBadgeId) ? 1 : 0, recommended: false, readOnly: true));
			}
			List<int> list3 = new List<int>();
			for (int i = 0; i < preset.DiceIdsLength; i++)
			{
				list3.Add(preset.DiceIds(i));
			}
			AddDetailDiceItems(list2, list3, snapshot);
			for (int j = 0; j < preset.BadgeIdsLength; j++)
			{
				int num = preset.BadgeIds(j);
				bool owned = DiceGameLoadoutRules.OwnsBadge(snapshot, num);
				list.Add(new DiceGameAssemblyBadgeSlotData(new DiceGameEntryBadgeData(num, Locked: false, ShowBoardBadgeTips(j))));
				list2.Add(CreateAssemblyItemData(EDiceGameAssemblyItemType.Badge, num, 1, owned ? 1 : 0, recommended: false, readOnly: true));
			}
		}
		Nullable activity = DiceGameConfig.Instance.GetActivity(ActivityId);
		int num2;
		if (!activity.HasValue)
		{
			num2 = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			num2 = valueOrDefault.BadgeEquipMaxCount;
		}
		int num3 = num2;
		for (int k = list.Count; k < num3; k++)
		{
			list.Add(new DiceGameAssemblyBadgeSlotData(new DiceGameEntryBadgeData(0, Locked: false, null, Interactive: true, ShowEmptyAdd: false)));
		}
		DiceGameLoadoutSnapshot diceGameLoadoutSnapshot = (flag ? DiceGameLoadoutRules.PresetSnapshot(preset, string.Empty) : null);
		UUIText? text2 = GetText(14);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(flag);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(14), "PrefabTextItem_1339089559_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			(diceGameLoadoutSnapshot != null) ? DiceGameLoadoutRules.OwnedItemCount(snapshot, diceGameLoadoutSnapshot) : 0,
			(diceGameLoadoutSnapshot != null) ? DiceGameLoadoutRules.TotalItemCount(diceGameLoadoutSnapshot) : 0
		}));
		Badges?.RefreshByData(list, ApplyBoardSelection);
		list2.Sort(CompareDetailItem);
		ShownDetailItems = list2;
		DiceItems?.RefreshByData(list2, keepContentPosition: false, () =>
		{
			ApplyDetailSelection();
		});
		RefreshItemTips();
		ButtonItem? confirmButton = ConfirmButton;
		if (confirmButton != null)
		{
			UUIItem? rootItem = confirmButton.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
		}
		ButtonItem? confirmButton2 = ConfirmButton2;
		if (confirmButton2 != null)
		{
			UUIItem? rootItem2 = confirmButton2.GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
		}
		ConfirmButton2?.SetLocalTextNew("FateDice_Build_Apply");
		ConfirmButton?.SetEnableClick(!Pending);
		ConfirmButton2?.SetEnableClick((!Pending & flag) && DiceGameLoadoutRules.IsPresetUnlocked(snapshot, preset));
	}

	private void ApplySelectedPreset(int presetId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetApplicablePreset(presetId, out DiceGameViewData snapshot, out DiceGamePreset preset))
		{
			return;
		}
		if (DiceGameLoadoutRules.OwnsAllPresetItems(snapshot, preset))
		{
			ApplyPreset(presetId);
			return;
		}
		DiceGameLoadoutDraft draft = Draft;
		DiceGameUiDialog.Confirm(ConfigMultiTextLang.GetLocalTextNew("FateDice_Popup_Title_Insuffieint", (string)null) ?? string.Empty, ConfigMultiTextLang.GetLocalTextNew("FateDice_Popup_Content_Insuffieint", (string)null) ?? string.Empty, () =>
		{
			if (Visible && !IsDestroyOrDestroying && Draft == draft)
			{
				ApplyPreset(presetId);
			}
		}, null, EDiceGameConfirmId.PresetInsufficient);
	}

	private bool TryGetApplicablePreset(int presetId, out DiceGameViewData snapshot, out DiceGamePreset preset)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		snapshot = null;
		preset = default;
		if (Pending || Draft == null || !Visible || IsDestroyOrDestroying || (Mode != EDiceGameAssemblyMode.PresetDetail && Mode != EDiceGameAssemblyMode.Editing && Mode != EDiceGameAssemblyMode.ChoosingCore))
		{
			return false;
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData == null || !DiceGameLoadoutRules.TryGetPreset(ActivityId, presetId, out preset))
		{
			return false;
		}
		snapshot = viewData;
		return true;
	}

	private void ApplyPreset(int presetId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetApplicablePreset(presetId, out DiceGameViewData snapshot, out DiceGamePreset preset) && DiceGameLoadoutRules.TryBuildOwnedPreset(snapshot, preset, out DiceGameLoadout loadout) && Draft != null)
		{
			PreviewPresetId = presetId;
			Draft.CoreBadgeId = loadout.CoreBadgeId;
			Draft.BadgeIds.Clear();
			Draft.BadgeIds.AddRange((IEnumerable<int>)loadout.BadgeIds);
			Draft.DiceConfIds.Clear();
			Draft.DiceConfIds.AddRange((IEnumerable<int>)loadout.DiceConfIds);
			EditItemsDirty = true;
			SelectedBadgeSlot = -1;
			CloseItemTips();
			SwitchMode(EDiceGameAssemblyMode.Editing, () =>
			{
				SetSelectedTab(EDiceGameAssemblyItemType.Dice);
			});
			UiManager.Instance.CloseView(EUiViewName.DiceGameBadgeSelectView);
		}
	}

	private void ShowItemTips(EDiceGameAssemblyItemType type, int id, int boardSlot = -1, int diceSlot = -1, bool scrollDetail = false)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		if (!Visible || IsDestroyOrDestroying || Pending || id <= 0 || Mode == EDiceGameAssemblyMode.ChoosingCore)
		{
			return;
		}
		DiceGameLoadoutSnapshot diceGameLoadoutSnapshot;
		if (Mode != EDiceGameAssemblyMode.PresetDetail)
		{
			diceGameLoadoutSnapshot = ((Mode != EDiceGameAssemblyMode.Editing || Draft == null) ? (ReadOnlyDetail?.Loadout ?? SelectedLoadout ?? new DiceGameLoadoutSnapshot(new DiceGameLoadout
			{
				CoreBadgeId = 80894001
			})) : new DiceGameLoadoutSnapshot(ToProtocol(Draft)));
		}
		else
		{
			if (!DiceGameLoadoutRules.TryGetPreset(ActivityId, PreviewPresetId, out var preset))
			{
				return;
			}
			diceGameLoadoutSnapshot = DiceGameLoadoutRules.PresetSnapshot(preset, Draft?.Name ?? string.Empty);
		}
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		bool flag = type != EDiceGameAssemblyItemType.Dice && DiceGameConfig.Instance.GetCoreBadge(id).HasValue;
		int level = ((flag && viewData != null && (ReadOnlyDetail?.NpcId ?? 0) <= 0) ? DiceGameLoadoutRules.CoreBadgeLevel(viewData, id) : 0);
		int num = ((type == EDiceGameAssemblyItemType.Dice && viewData != null) ? DiceGameLoadoutRules.OwnedDiceCount(viewData, id) : 0);
		EDiceGameTipsSource source = Mode switch
		{
			EDiceGameAssemblyMode.PresetDetail => EDiceGameTipsSource.QuickBuild, 
			EDiceGameAssemblyMode.ReadOnlyDetail => EDiceGameTipsSource.Opponent, 
			_ => EDiceGameTipsSource.Assembly, 
		};
		int num2 = ((type == EDiceGameAssemblyItemType.Dice) ? 1 : 2);
		bool isCore = flag;
		DiceGameLoadoutSnapshot loadout = diceGameLoadoutSnapshot;
		int count = num;
		SelectedTip = new DiceGameTipItem(id, (DiceGameMatchUnitType)num2, source, isCore, level, null, loadout, null, count);
		TipBoardSlot = ((boardSlot != -1) ? boardSlot : ResolveDetailBadgeBoardSlot(type, id, diceGameLoadoutSnapshot));
		TipDiceSlot = diceSlot;
		RefreshItemTips();
		PlayItemTipsStart();
		ApplyBoardSelection();
		if (scrollDetail)
		{
			ApplyDetailSelection(scrollIfNotDisplaying: true);
		}
	}

	private void RefreshItemTips()
	{
		if (!(SelectedTip == null))
		{
			if (Mode == EDiceGameAssemblyMode.Editing && Draft != null)
			{
				SelectedTip = SelectedTip with
				{
					Loadout = new DiceGameLoadoutSnapshot(ToProtocol(Draft))
				};
			}
			UUIItem? item = GetItem(23);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			AttachItemTipsToContent();
			ItemTips?.Refresh(SelectedTip);
		}
	}

	private void AttachItemTipsToContent()
	{
		UUIItem item = GetItem(25);
		if (item == null)
		{
			return;
		}
		EDiceGameAssemblyMode mode = Mode;
		int num;
		if (mode != EDiceGameAssemblyMode.Editing)
		{
			if ((uint)(mode - 3) > 1u)
			{
				goto IL_0035;
			}
			num = 30;
		}
		else
		{
			if (Draft == null)
			{
				goto IL_0035;
			}
			num = 31;
		}
		goto IL_0038;
		IL_0038:
		int name = num;
		UUIItem item2 = GetItem(name);
		if (item2 != null)
		{
			item.SetUIParent(item2, false);
		}
		return;
		IL_0035:
		num = 29;
		goto IL_0038;
	}

	private void CloseItemTips()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		SelectedTip = null;
		TipBoardSlot = -1;
		TipDiceSlot = -1;
		ApplyBoardSelection();
		UUIItem item = GetItem(23);
		if (item != null)
		{
			if (!Visible || IsDestroyOrDestroying || TipsSequence == null || !item.IsUIActiveSelf())
			{
				CancelItemTipsClose();
				TipsSequence?.StopSequenceByKey("Start");
				item.SetUIActive(false);
			}
			else if (TipsCloseTask == null)
			{
				UniTaskExtensions.Forget(PlayItemTipsCloseAsync());
			}
		}
	}

	private void PlayItemTipsStart()
	{
		CancelItemTipsClose();
		TipsSequence?.StopSequenceByKey("Start");
		TipsSequence?.PlayLevelSequenceByName("Start");
	}

	private void CancelItemTipsClose()
	{
		UiAsyncTask tipsCloseTask = TipsCloseTask;
		TipsCloseTask = null;
		if (tipsCloseTask != null)
		{
			tipsCloseTask.Cancel();
		}
		else
		{
			TipsSequence?.StopSequenceByKey("Close");
		}
	}

	[AsyncStateMachine(typeof(_003CPlayItemTipsCloseAsync_003Ed__163))]
	private UniTask PlayItemTipsCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayItemTipsCloseAsync_003Ed__163 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayItemTipsCloseAsync_003Ed__163>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryGetCompletedDice(DiceGameViewData snapshot, DiceGameActivity activity, out List<int> dice)
	{
		dice = ((Draft == null) ? new List<int>() : new List<int>(Draft.DiceConfIds));
		int num = activity.DiceEquipMaxCount - dice.Count;
		if (num <= 0)
		{
			return num == 0;
		}
		int num2 = DiceGameLoadoutRules.OwnedDiceCount(snapshot, 80893001);
		int num3 = Count(dice, 80893001);
		if (!DiceGameConfig.Instance.GetDice(80893001).HasValue || num2 - num3 < num)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("ActivityId", ActivityId);
			buffer[1] = ("DiceConfId", 80893001);
			buffer[2] = ("Owned", num2);
			buffer[3] = ("Equipped", num3);
			buffer[4] = ("RequiredAdditional", num);
			buffer[5] = ("Missing", Math.Max(0, num - num2 + num3));
			instance.Error((ELogModule)202, (ELogAuthor)44, "[DiceGameAssemblyView] 默认骰子不足，无法补齐构筑", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			dice.Add(80893001);
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CSaveAsync_003Ed__165))]
	private UniTask SaveAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSaveAsync_003Ed__165 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSaveAsync_003Ed__165>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUseAsync_003Ed__166))]
	private UniTask UseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUseAsync_003Ed__166 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUseAsync_003Ed__166>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DeleteLoadout()
	{
		if (Pending || SelectedIndex < 0 || SelectedLoadout == null || Mode != EDiceGameAssemblyMode.Overview)
		{
			return;
		}
		DiceGameViewData? viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		if (viewData == null || viewData.Loadouts.Count > 1)
		{
			int activityId = ActivityId;
			int index = SelectedIndex;
			DiceGameLoadoutSnapshot loadout = SelectedLoadout;
			DiceGameUiDialog.Confirm(ConfigMultiTextLang.GetLocalTextNew("FateDice_Popup_Title_ConfirmDelete", (string)null) ?? string.Empty, ConfigMultiTextLang.GetLocalTextNew("FateDice_Popup_Content_ConfirmDelete", (string)null) ?? string.Empty, () =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(DeleteConfirmedAsync(activityId, index, loadout));
			}, null, EDiceGameConfirmId.AssemblyDelete);
		}
	}

	[AsyncStateMachine(typeof(_003CDeleteConfirmedAsync_003Ed__168))]
	private UniTask DeleteConfirmedAsync(int activityId, int index, DiceGameLoadoutSnapshot loadout)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CDeleteConfirmedAsync_003Ed__168 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.index = index;
		obj.loadout = loadout;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDeleteConfirmedAsync_003Ed__168>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static DiceGameLoadout ToProtocol(DiceGameLoadoutDraft draft)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		DiceGameLoadout val = new DiceGameLoadout
		{
			Name = draft.Name,
			CoreBadgeId = draft.CoreBadgeId
		};
		val.BadgeIds.Add((IEnumerable<int>)draft.BadgeIds);
		val.DiceConfIds.Add((IEnumerable<int>)draft.DiceConfIds);
		return val;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Visible && !IsDestroyOrDestroying)
		{
			LoopScrollView<DiceGameAssemblyLoadoutItem, DiceGameAssemblyLoadoutData>? loadoutItems = LoadoutItems;
			if (loadoutItems != null && loadoutItems.DataInited)
			{
				UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
				if (loopScrollViewComponent != null)
				{
					UUIItem val = ((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get();
					if (((val != null) ? new bool?(val.IsUIActiveInHierarchy()) : ((bool?)null)) == true && configParams != null && configParams.Length == 1 && !(configParams[0] != "NewLoadout"))
					{
						DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
						if (viewData == null)
						{
							return null;
						}
						int count = viewData.Loadouts.Count;
						DiceGameAssemblyLoadoutData diceGameAssemblyLoadoutData = LoadoutItems.TryGetCachedData(count);
						if (diceGameAssemblyLoadoutData.OnSelect == null || diceGameAssemblyLoadoutData.Loadout != null || diceGameAssemblyLoadoutData.Index != count || diceGameAssemblyLoadoutData.ActivityId != ActivityId)
						{
							return null;
						}
						LoadoutItems.ScrollToGridIndex(count, playGridAnim: false);
						UUIItem val2 = LoadoutItems.UnsafeGetGridProxy(count)?.GetRootItem();
						if (val2 == null || !val2.IsUIActiveInHierarchy())
						{
							return null;
						}
						return new UUIItem[2] { val2, val2 };
					}
				}
			}
		}
		return null;
	}
}
