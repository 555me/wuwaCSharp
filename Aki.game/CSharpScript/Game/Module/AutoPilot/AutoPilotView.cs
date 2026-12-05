using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public abstract class AutoPilotView : UiPanelBase, IExtraShowCursor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwaitEnterRideShare_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				}
				ShipTogetherModel instance = ShipTogetherModel.Instance;
				if (instance != null && instance.RiderSharingState)
				{
					AutoPilotModel.Instance.EnterRideSharePromise = new CustomPromise<bool>();
					EventSystem.Instance.Emit(EEventName.OnMovieMotorRideSharingModeChangeRequest, p1: true, p2: false);
					val = AutoPilotModel.Instance.EnterRideSharePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAwaitEnterRideShare_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				goto end_IL_0007;
				IL_00b0:
				if (val.GetResult())
				{
					UniTask val3 = TimerSystem.GameplayTimeInstance.Wait(ShipTogetherModel.Instance.MotorSharingRideBlackScreenQuit * 1000f, (Stat)null);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwaitEnterRideShare_003Ed__55>(ref val2, ref this);
						return;
					}
					goto IL_0123;
				}
				goto end_IL_0007;
				IL_0123:
				val2.GetResult();
				end_IL_0007:;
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
	private struct _003CAwaitExitRideShare_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				}
				ShipTogetherModel instance = ShipTogetherModel.Instance;
				if (instance != null && instance.RiderSharingState)
				{
					AutoPilotModel.Instance.ExitMovieModeWithRideShareQuitPromise = new CustomPromise<bool>();
					EventSystem.Instance.Emit(EEventName.OnMovieMotorRideSharingModeChangeRequest, p1: false, p2: false);
					val = AutoPilotModel.Instance.ExitMovieModeWithRideShareQuitPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAwaitExitRideShare_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				goto end_IL_0007;
				IL_00b0:
				if (val.GetResult())
				{
					UniTask val3 = TimerSystem.GameplayTimeInstance.Wait(ShipTogetherModel.Instance.MotorSharingRideBlackScreenQuit * 1000f, (Stat)null);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwaitExitRideShare_003Ed__56>(ref val2, ref this);
						return;
					}
					goto IL_0123;
				}
				goto end_IL_0007;
				IL_0123:
				val2.GetResult();
				end_IL_0007:;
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
	private struct _003CAwaitRideShareCamera_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "播放共乘镜头（开始）", default(ReadOnlySpan<(string, object)>));
					UniTask val = MovieModeController.Instance.PlaySpecialMovieCamera(ShipTogetherModel.Instance.MotorSharingMovieCameraConfig);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwaitRideShareCamera_003Ed__54>(ref val2, ref this);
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
				Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "播放共乘镜头（结束）", default(ReadOnlySpan<(string, object)>));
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
	private struct _003CExitMovieMode_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? blendTime;

		public AutoPilotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ExitMovieModeParams exitMovieModeParams = new ExitMovieModeParams
					{
						BlendTime = (blendTime ?? CS_0024_003C_003E8__locals5.ExitMovieModeConfigTime),
						BlackFadeInTime = CS_0024_003C_003E8__locals5.ExitMovieModeConfigTime
					};
					exitMovieModeParams.AfterBlackFadeInCallbackAsync = CS_0024_003C_003E8__locals5.AwaitExitRideShare;
					UniTask val = MovieModeController.Instance.ExitMovieMode(exitMovieModeParams, (bool success) =>
					{
						if (success)
						{
							CS_0024_003C_003E8__locals5.UpdateMovieBtnProgress(0f);
							BattleUiModel.Instance?.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.AutoPilot, new List<EBattleUiChild>
							{
								EBattleUiChild.MiniMap,
								EBattleUiChild.MotorcycleControlTop,
								EBattleUiChild.MotorcycleControlHud
							}, bVisible: true);
							EventSystem.Instance.Emit(EEventName.OnAutoPilotTrackMarkVisibleChanged, p1: true);
							AutoPilotModel.Instance?.SetIsInMovieMode(value: false);
							CS_0024_003C_003E8__locals5.RefreshUiByIsInMovieMode();
							EventSystem.Instance.Emit(EEventName.RefreshCursor);
						}
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitMovieMode_003Ed__59>(ref val2, ref this);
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
	private struct _003CHandleClickExitBtn_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotView autoPilotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0082;
				}
				AutoPilotModel instance = AutoPilotModel.Instance;
				if (instance != null && instance.GetIsInMovieMode())
				{
					UniTask val2 = autoPilotView.ExitMovieMode();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleClickExitBtn_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_0082;
				}
				UniTaskExtensions.Forget(AutoPilotController.Instance.ExitAutoPilot("OnClickExitBtn"));
				goto end_IL_000e;
				IL_0082:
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
	private struct _003CHandleMovieModeHideUiChange_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotView _003C_003E4__this;

		public bool isHide;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotView autoPilotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				}
				if (autoPilotView.IsMovieModeHideUi != isHide)
				{
					goto IL_003a;
				}
				AutoPilotModel instance = AutoPilotModel.Instance;
				if (instance == null || !instance.GetIsInMovieMode())
				{
					goto IL_003a;
				}
				goto end_IL_000e;
				IL_003a:
				autoPilotView.IsMovieModeHideUi = isHide;
				EventSystem.Instance.Emit(EEventName.RefreshCursor);
				BattleUiModel.Instance?.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.AutoPilot, new List<EBattleUiChild> { EBattleUiChild.MotorcycleControlTop }, !isHide);
				UUIItem? rootItem = autoPilotView.RootItem;
				float num2 = ((rootItem != null) ? rootItem.GetAlpha() : 0f);
				if (isHide)
				{
					if (num2 > 0f)
					{
						UUIItem? rootItem2 = autoPilotView.RootItem;
						if (rootItem2 != null)
						{
							rootItem2.PlayUIItemAlphaTween(1f, 0f, AutoPilotDefine.MOVIEMODE_UIVISIBLE_ANIM_TIME);
						}
						UniTask val2 = TimerSystem.GameplayTimeInstance.Wait(AutoPilotDefine.MOVIEMODE_UIVISIBLE_ANIM_TIME * 1000f, (Stat)null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleMovieModeHideUiChange_003Ed__75>(ref val, ref this);
							return;
						}
						goto IL_013d;
					}
					goto IL_0144;
				}
				autoPilotView.RefreshUiByIsMovieModeHideUi();
				UUIItem? rootItem3 = autoPilotView.RootItem;
				if (rootItem3 != null)
				{
					rootItem3.PlayUIItemAlphaTween(0f, 1f, AutoPilotDefine.MOVIEMODE_UIVISIBLE_ANIM_TIME);
				}
				goto end_IL_000e;
				IL_013d:
				val.GetResult();
				goto IL_0144;
				IL_0144:
				autoPilotView.RefreshUiByIsMovieModeHideUi();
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotView autoPilotView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					autoPilotView.AutoPilotStateView = new AutoPilotStateView();
					UniTask val = autoPilotView.AutoPilotStateView.CreateByResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotState.ToEnumString(), autoPilotView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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
				autoPilotView.AddChild(autoPilotView.AutoPilotStateView);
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
	private struct _003COpenRideShareView_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotView autoPilotView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (MovieModeController.Instance.IsPlayingSpecialMovieCamera(ShipTogetherModel.Instance.MotorSharingMovieCameraConfig))
					{
						break;
					}
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "AutoPilotView_OpenRideShareView", ShipTogetherModel.Instance?.MotorSharingRideBlackScreenLoad);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRideShareView_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0127;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0196;
					}
					IL_0127:
					val.GetResult();
					val2 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Common, "AutoPilotView_OpenRideShareView");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRideShareView_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_0196;
					IL_00c8:
					val.GetResult();
					val2 = autoPilotView.AwaitRideShareCamera();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRideShareView_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_0127;
					IL_0196:
					val.GetResult();
					break;
				}
				autoPilotView.OpenMotorcycleTogetherView();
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
	private struct _003COpenRideShareViewWithRequest_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AutoPilotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AutoPilotView autoPilotView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "AutoPilotView_OpenRideShareViewWithRequest", ShipTogetherModel.Instance?.MotorSharingRideBlackScreenLoad);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRideShareViewWithRequest_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0112;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0171;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00b3:
					val.GetResult();
					val2 = autoPilotView.AwaitEnterRideShare();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRideShareViewWithRequest_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_0112;
					IL_0171:
					val.GetResult();
					val2 = LevelLoadingController.Instance.WaitCloseLoading(ELoadingReason.Common, "AutoPilotView_OpenRideShareViewWithRequest");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRideShareViewWithRequest_003Ed__51>(ref val, ref this);
						return;
					}
					break;
					IL_0112:
					val.GetResult();
					val2 = autoPilotView.AwaitRideShareCamera();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenRideShareViewWithRequest_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_0171;
				}
				val.GetResult();
				autoPilotView.OpenMotorcycleTogetherView();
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

	private AutoPilotStateView? AutoPilotStateView;

	private int TickId = -1;

	private UUITexture? MovieBtnProgress;

	private UUIButtonComponent? SkipBtn;

	private UUIButtonComponent? MovieBtn;

	private UUIButtonComponent? RideShareBtn;

	private UUIButtonComponent? ExitBtn;

	protected UUIButtonComponent? PhotoBtn;

	protected bool IsMovieModeHideUi;

	private bool IsRideSharePressed;

	private float RideSharePressedTime;

	private float RideSharePressConfigTime;

	private float EnterMovieModeConfigTime;

	private float ExitMovieModeConfigTime;

	private bool IsCanShowMovieBtnInner;

	private bool IsCanShowSkipBtnInner;

	private bool IsCanShowMovieBtn
	{
		get
		{
			return IsCanShowMovieBtnInner;
		}
		set
		{
			if (IsCanShowMovieBtnInner != value)
			{
				IsCanShowMovieBtnInner = value;
				RefreshMovieBtnVisible();
				if (value)
				{
					EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "ShowAutoPilotMovieBtn");
				}
			}
		}
	}

	private bool IsCanShowSkipBtn
	{
		get
		{
			return IsCanShowSkipBtnInner;
		}
		set
		{
			if (IsCanShowSkipBtnInner != value)
			{
				IsCanShowSkipBtnInner = value;
				RefreshSkipBtnVisible();
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AddTick();
		InitUi();
		RefreshUiVisible();
		AddEvents();
	}

	protected virtual void InitUi()
	{
		InitSkipBtn();
		InitExitBtn();
		InitMovieBtn();
		InitRideShareBtn();
		InitPhotoBtn();
		EventSystem.Instance.Emit(EEventName.OnAutoPilotTrackMarkVisibleChanged, p1: true);
	}

	private void AddEvents()
	{
		InputManager.Instance.RegisterLockShortcutKeyReason("AutoPilotView", LockShortCutKeyDelegate);
		if (AutoPilotModel.Instance.IsAllowExitByMove)
		{
			InputDistributeController.Instance.BindAxis("MotorMoveForward", ExitAutoPilotByInput);
			InputDistributeController.Instance.BindAxis("MotorMoveRight", ExitAutoPilotByInput);
		}
		EventSystem.Instance.Add<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnAspectOffsetUpdate);
		EventSystem.Instance.Add<bool>(EEventName.MovieModeHideUiChange, OnMovieModeHideUiChange);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		InputExtraShowCursorCenter.Instance.RegisterExtraRefreshData("AutoPilotView", this);
	}

	private void RemoveEvents()
	{
		InputManager.Instance.RemoveLockShortcutKeyReason("AutoPilotView");
		if (AutoPilotModel.Instance.IsAllowExitByMove)
		{
			InputDistributeController.Instance.UnBindAxis("MotorMoveForward", ExitAutoPilotByInput);
			InputDistributeController.Instance.UnBindAxis("MotorMoveRight", ExitAutoPilotByInput);
		}
		EventSystem.Instance.Remove<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnAspectOffsetUpdate);
		EventSystem.Instance.Remove<bool>(EEventName.MovieModeHideUiChange, OnMovieModeHideUiChange);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		InputExtraShowCursorCenter.Instance.UnRegisterExtraRefreshData("AutoPilotView");
	}

	protected abstract int GetSkipBtnCompId();

	private void InitSkipBtn()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		SkipBtn = GetButton(GetSkipBtnCompId());
		if (SkipBtn != null)
		{
			if (AutoPilotModel.Instance.GetIsCanShowSkipBtn())
			{
				SkipBtn.OnClickCallBack.Bind((Action)OnClickSkipBtn);
			}
			else
			{
				((ULGUIBehaviour)SkipBtn).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	protected abstract int GetRideShareBtnCompId();

	private void InitRideShareBtn()
	{
		RideShareBtn = GetButton(GetRideShareBtnCompId());
		UUIButtonComponent? rideShareBtn = RideShareBtn;
		if (rideShareBtn != null)
		{
			rideShareBtn.OnPointDownCallBack.Bind((Action)OnPointDownRideShareBtn);
		}
		UUIButtonComponent? rideShareBtn2 = RideShareBtn;
		if (rideShareBtn2 != null)
		{
			rideShareBtn2.OnPointUpCallBack.Bind((Action)OnPointUpRideShareBtn);
		}
		UUIButtonComponent? rideShareBtn3 = RideShareBtn;
		if (rideShareBtn3 != null)
		{
			rideShareBtn3.OnPointExitCallBack.Bind((Action)OnPointUpRideShareBtn);
		}
		RideSharePressConfigTime = ConfigCommonParamById.GetIntConfig("AutoPilotMovieModeRideShareLongPressTime") ?? 1;
		RideSharePressConfigTime *= 1000f;
	}

	protected abstract int GetExitBtnCompId();

	private void InitExitBtn()
	{
		ExitBtn = GetButton(GetExitBtnCompId());
		if (ExitBtn != null)
		{
			ExitBtn.OnClickCallBack.Bind((Action)OnClickExitBtn);
		}
	}

	protected abstract int GetMovieBtnCompId();

	protected abstract int GetMovieBtnProgressCompId();

	private void InitMovieBtn()
	{
		MovieBtn = GetButton(GetMovieBtnCompId());
		UUIButtonComponent? movieBtn = MovieBtn;
		if (movieBtn != null)
		{
			movieBtn.OnPointDownCallBack.Bind((Action)OnPointDownMovieBtn);
		}
		UUIButtonComponent? movieBtn2 = MovieBtn;
		if (movieBtn2 != null)
		{
			movieBtn2.OnPointUpCallBack.Bind((Action)OnPointUpMovieBtn);
		}
		UUIButtonComponent? movieBtn3 = MovieBtn;
		if (movieBtn3 != null)
		{
			movieBtn3.OnPointExitCallBack.Bind((Action)OnPointUpMovieBtn);
		}
		MovieBtnProgress = GetTexture(GetMovieBtnProgressCompId());
		UpdateMovieBtnProgress(0f);
		EnterMovieModeConfigTime = ConfigCommonParamById.GetIntConfig("EnterMovieModeTimeThreshold") ?? 1;
		ExitMovieModeConfigTime = ConfigCommonParamById.GetIntConfig("ExitMovieModeTimeThreshold") ?? 1;
	}

	protected abstract int GetPhotoBtnCompId();

	private void InitPhotoBtn()
	{
		PhotoBtn = GetButton(GetPhotoBtnCompId());
		UUIButtonComponent? photoBtn = PhotoBtn;
		if (photoBtn != null)
		{
			photoBtn.OnClickCallBack.Bind((Action)OnClickPhotoBtn);
		}
	}

	private void AddTick()
	{
		TickId = TickSystem.Instance.Add((Action<float>)OnTick, "AutoPilotView", (ETickingGroup)0, true, 0, true).Id;
	}

	protected override void OnBeforeShow()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Resume(TickId);
		}
		UpdateRideShareProgress(0f);
	}

	protected override void OnAfterHide()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	private void OnTick(float deltaTime)
	{
		AutoPilotModel instance = AutoPilotModel.Instance;
		if (instance != null && instance.GetIsCanShowSkipBtn())
		{
			OnTickIsCanShowSkipBtn();
		}
		OnTickIsCanShowMovieBtn();
		OnTickRideShareProgress(deltaTime);
	}

	private void OnClickSkipBtn()
	{
		HandleClickSkipBtn();
	}

	protected abstract void HandleClickSkipBtn();

	private void OnClickExitBtn()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(HandleClickExitBtn());
	}

	[AsyncStateMachine(typeof(_003CHandleClickExitBtn_003Ed__45))]
	private UniTask HandleClickExitBtn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleClickExitBtn_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleClickExitBtn_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPointDownMovieBtn()
	{
		EnterMovieMode();
	}

	private void OnPointUpMovieBtn()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotModel instance = AutoPilotModel.Instance;
		if (instance == null || !instance.GetIsInMovieMode())
		{
			UniTaskExtensions.Forget(ExitMovieMode());
		}
	}

	private void OnPointDownRideShareBtn()
	{
		IsRideSharePressed = true;
	}

	private void OnPointUpRideShareBtn()
	{
		IsRideSharePressed = false;
	}

	private void EnterRideShareMode()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		MovieModeController.Instance.ResetMovieModeHideUi(isHide: true);
		MovieModeModel.Instance?.FreezeUi("EnterRideShareMode");
		if (!ShipTogetherModel.Instance.IsInMovieRideSharingMode)
		{
			UniTaskExtensions.Forget(OpenRideShareViewWithRequest());
		}
		else
		{
			UniTaskExtensions.Forget(OpenRideShareView());
		}
	}

	[AsyncStateMachine(typeof(_003COpenRideShareViewWithRequest_003Ed__51))]
	private UniTask OpenRideShareViewWithRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRideShareViewWithRequest_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRideShareViewWithRequest_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenRideShareView_003Ed__52))]
	private UniTask OpenRideShareView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenRideShareView_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenRideShareView_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OpenMotorcycleTogetherView()
	{
		UiManager.Instance.OpenView(EUiViewName.MotorcycleTogetherView, null, (bool success, int _) =>
		{
			if (!success)
			{
				MovieModeModel.Instance?.UnFreezeUi("EnterRideShareMode");
				UpdateRideShareProgress(0f);
			}
		});
	}

	[AsyncStateMachine(typeof(_003CAwaitRideShareCamera_003Ed__54))]
	private UniTask AwaitRideShareCamera()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitRideShareCamera_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitRideShareCamera_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAwaitEnterRideShare_003Ed__55))]
	private UniTask AwaitEnterRideShare()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitEnterRideShare_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitEnterRideShare_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAwaitExitRideShare_003Ed__56))]
	private UniTask AwaitExitRideShare()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitExitRideShare_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitExitRideShare_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void OnClickPhotoBtn()
	{
		PhotographController.Instance.ScreenShot(new PhotoSaveViewParam
		{
			ScreenShot = true,
			PrepareFullScreenShot = false,
			IsHiddenBattleView = true,
			HandBookPhotoData = null,
			GachaData = null,
			FragmentMemory = null,
			RoleSkinData = null,
			ShareId = 1
		});
	}

	public void EnterMovieMode()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		string randomItem = MathUtils.Instance.GetRandomItem<string>((IReadOnlyList<string>)AutoPilotModel.Instance.MovieModeCameraRowNameArray);
		if (randomItem == null)
		{
			Log.Instance.Error((ELogModule)305, (ELogAuthor)88, "EnterMovieMode: rowName is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IEnterCommonMovieCamera movieCameraType = new IEnterCommonMovieCamera
		{
			Type = (EMovieCameraType)0,
			RowName = randomItem
		};
		IMovieCameraConfig movieCameraConfig = new IMovieCameraConfig
		{
			MovieCameraType = (IEnterMovieCameraType)(object)movieCameraType
		};
		EnterMovieModeParams enterMovieModeParams = new EnterMovieModeParams();
		enterMovieModeParams.BlendTime = EnterMovieModeConfigTime;
		enterMovieModeParams.MovieCameraConfig = movieCameraConfig;
		enterMovieModeParams.Parent = this;
		enterMovieModeParams.UiLayer = ELayerType.Pop;
		enterMovieModeParams.AdaptUiLayers = new ELayerType[1] { ELayerType.Normal };
		enterMovieModeParams.IsIgnoreUiLayerVisible = true;
		enterMovieModeParams.IsNeedMovieModeUi = true;
		EnterMovieModeParams param = enterMovieModeParams;
		UniTaskExtensions.Forget(MovieModeController.Instance.EnterMovieMode(param, (bool success) =>
		{
			if (success)
			{
				BattleUiModel.Instance?.SetBattleUiAlpha(1f);
				BattleUiModel.Instance?.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.AutoPilot, new List<EBattleUiChild>
				{
					EBattleUiChild.MiniMap,
					EBattleUiChild.MotorcycleControlHud
				}, bVisible: false);
				EventSystem.Instance.Emit(EEventName.OnAutoPilotTrackMarkVisibleChanged, p1: false);
				AutoPilotModel.Instance?.SetIsInMovieMode(value: true);
				RefreshUiByIsInMovieMode();
				EventSystem.Instance.Emit(EEventName.RefreshCursor);
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CExitMovieMode_003Ed__59))]
	public UniTask ExitMovieMode(float? blendTime = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExitMovieMode_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.blendTime = blendTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitMovieMode_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTickIsCanShowMovieBtn()
	{
		double autoPilotTime = AutoPilotModel.Instance.GetAutoPilotTime();
		int enterMovieModeTimeThreshold = AutoPilotModel.Instance.GetEnterMovieModeTimeThreshold();
		if (autoPilotTime < (double)enterMovieModeTimeThreshold)
		{
			IsCanShowMovieBtn = false;
			return;
		}
		AutoPilotFindPathResult autoPilotFindPathResult = AutoPilotModel.Instance?.GetFindPathResult();
		if (autoPilotFindPathResult != null)
		{
			double enterMovieModeDistanceThreshold = AutoPilotModel.Instance.GetEnterMovieModeDistanceThreshold();
			if (autoPilotFindPathResult.GetDistSquaredPlayerToEndPoint() < enterMovieModeDistanceThreshold)
			{
				IsCanShowMovieBtn = false;
				return;
			}
		}
		IsCanShowMovieBtn = true;
	}

	private void OnTickIsCanShowSkipBtn()
	{
		double autoPilotTime = AutoPilotModel.Instance.GetAutoPilotTime();
		int canSkipTimeThreshold = AutoPilotModel.Instance.GetCanSkipTimeThreshold();
		if (autoPilotTime < (double)canSkipTimeThreshold)
		{
			IsCanShowSkipBtn = false;
		}
		AutoPilotFindPathResult autoPilotFindPathResult = AutoPilotModel.Instance?.GetFindPathResult();
		if (autoPilotFindPathResult != null)
		{
			double canSkipDistanceThreshold = AutoPilotModel.Instance.GetCanSkipDistanceThreshold();
			if (autoPilotFindPathResult.GetDistSquaredPlayerToEndPoint() < canSkipDistanceThreshold)
			{
				IsCanShowSkipBtn = false;
			}
		}
		IsCanShowSkipBtn = true;
	}

	private void RefreshMovieBtnVisible()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool isInMovieMode = AutoPilotModel.Instance.GetIsInMovieMode();
		UUIButtonComponent? movieBtn = MovieBtn;
		if (movieBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)movieBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(IsCanShowMovieBtn && !isInMovieMode);
			}
		}
	}

	private void RefreshSkipBtnVisible()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? skipBtn = SkipBtn;
		if (skipBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)skipBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!IsMovieModeHideUi && IsCanShowSkipBtn);
			}
		}
	}

	private void RefreshExitBtnVisible()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? exitBtn = ExitBtn;
		if (exitBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)exitBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!IsMovieModeHideUi);
			}
		}
	}

	protected virtual void RefreshPhotoBtnVisible()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? photoBtn = PhotoBtn;
		if (photoBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)photoBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!IsMovieModeHideUi);
			}
		}
	}

	private void RefreshRideShareBtnVisible()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = AutoPilotModel.Instance.GetIsInMovieMode() && !IsMovieModeHideUi;
		UUIButtonComponent? rideShareBtn = RideShareBtn;
		if (rideShareBtn != null)
		{
			UUIItem val = ((ULGUIBehaviour)rideShareBtn).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshAutoPilotStateViewVisible()
	{
		bool isInMovieMode = AutoPilotModel.Instance.GetIsInMovieMode();
		AutoPilotStateView?.SetUiActive(!isInMovieMode);
	}

	protected virtual void RefreshUiVisible()
	{
		RefreshRideShareBtnVisible();
		RefreshMovieBtnVisible();
		RefreshSkipBtnVisible();
		RefreshExitBtnVisible();
		RefreshPhotoBtnVisible();
	}

	protected virtual void RefreshUiByIsMovieModeHideUi()
	{
		RefreshSkipBtnVisible();
		RefreshExitBtnVisible();
		RefreshPhotoBtnVisible();
		RefreshRideShareBtnVisible();
	}

	protected virtual void RefreshUiByIsInMovieMode()
	{
		RefreshMovieBtnVisible();
		RefreshRideShareBtnVisible();
		RefreshAutoPilotStateViewVisible();
	}

	private bool LockShortCutKeyDelegate(string actionName, InputDistributeDefine.EActionType actionType)
	{
		if (AutoPilotModel.Instance.GetIsInMovieMode())
		{
			return true;
		}
		return actionName != "地图";
	}

	private void ExitAutoPilotByInput(string axisName, float value, InputIdentification inputIdentification)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (value != 0f)
		{
			UniTaskExtensions.Forget(AutoPilotController.Instance.ExitAutoPilot("ExitAutoPilotByInput"));
		}
	}

	private void OnAspectOffsetUpdate(IMovieModeAspectOffset aspectOffset)
	{
		if (!AutoPilotModel.Instance.GetIsInMovieMode())
		{
			UpdateMovieBtnProgress(aspectOffset.Progress);
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAlpha(1f - aspectOffset.Progress);
			}
			BattleUiModel.Instance.SetBattleUiAlpha(1f - aspectOffset.Progress);
		}
	}

	private void OnMovieModeHideUiChange(bool isHide)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(HandleMovieModeHideUiChange(isHide));
	}

	[AsyncStateMachine(typeof(_003CHandleMovieModeHideUiChange_003Ed__75))]
	private UniTask HandleMovieModeHideUiChange(bool isHide)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleMovieModeHideUiChange_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isHide = isHide;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleMovieModeHideUiChange_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTickRideShareProgress(float deltaTime)
	{
		if (!AutoPilotModel.Instance.GetIsInMovieMode() || IsMovieModeHideUi)
		{
			return;
		}
		if (RideSharePressedTime >= RideSharePressConfigTime)
		{
			if (ShipTogetherModel.Instance.CanEnterMotorcycleMovieRideSharingMode(tipsText: true))
			{
				EnterRideShareMode();
			}
			RideSharePressedTime = 0f;
			IsRideSharePressed = false;
			UpdateRideShareProgress(0f);
			return;
		}
		if (IsRideSharePressed)
		{
			RideSharePressedTime = Math.Min(RideSharePressedTime + deltaTime, RideSharePressConfigTime);
		}
		else
		{
			if (!(RideSharePressedTime > 0f))
			{
				return;
			}
			RideSharePressedTime = Math.Max(RideSharePressedTime - deltaTime, 0f);
		}
		float progress = RideSharePressedTime / RideSharePressConfigTime;
		UpdateRideShareProgress(progress);
	}

	protected virtual void UpdateRideShareProgress(float progress)
	{
		AutoPilotModel.Instance.RideShareBtnProgress = progress;
	}

	private void UpdateMovieBtnProgress(float progress)
	{
		UUITexture? movieBtnProgress = MovieBtnProgress;
		if (movieBtnProgress != null)
		{
			movieBtnProgress.SetFillAmount(progress);
		}
	}

	public bool IsShowCursor()
	{
		if (InputDistributeModel.Instance.GetNotAllowFightInputViewNameSet().Count > 0)
		{
			return true;
		}
		if (AutoPilotModel.Instance.GetIsInMovieMode())
		{
			return !IsMovieModeHideUi;
		}
		return false;
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.MotorcycleTogetherView))
		{
			MovieModeModel.Instance?.UnFreezeUi("EnterRideShareMode");
			UpdateRideShareProgress(0f);
		}
	}

	private void RemoveTick()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}

	protected override void OnBeforeDestroy()
	{
		BattleUiModel.Instance.SetBattleUiAlpha(1f);
		MovieModeModel.Instance?.UnFreezeUi("EnterRideShareMode");
		RemoveTick();
		RemoveEvents();
	}
}
