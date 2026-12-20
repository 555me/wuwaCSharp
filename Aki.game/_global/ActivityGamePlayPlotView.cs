using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityGamePlayPlotView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), ISimulatePlot
{
	private class EPlotChildCom
	{
		public const int BtnNextPage = 0;

		public const int PlotText = 1;

		public const int NPCName = 2;

		public const int TxtList = 3;

		public const int OptionItem = 4;

		public const int OptionLayout = 5;

		public const int TextList = 6;

		public const int PlotBg = 7;

		public const int PlotTextUHD = 8;

		public const int PanelLine = 9;

		public const int TxtFloat = 10;

		public const int ScreenEffect = 11;

		public const int NPCTitle = 12;

		public const int NextIcon = 13;

		public const int WaitingPoint = 14;

		public const int BlackScreenBg = 15;

		public const int PhotoScreenBg = 16;

		public const int PhotoScreenBgFront = 17;

		public const int DoingText = 18;

		public const int PhotoScreenMiddle = 19;

		public const int PhotoScreenBgMiddle = 20;

		public const int TextScrollView = 21;

		public const int OptionAdjustItem = 22;

		public const int PnlBg = 23;

		public const int PnlInfo = 24;

		public const int SonUi = 25;

		public const int BlockOption = 26;

		public const int OptionLimitBar = 27;

		public const int Caption = 28;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseChildView_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (activityGamePlayPlotView.ChildView != null)
				{
					UniTask val2 = activityGamePlayPlotView.ChildView.CloseAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseChildView_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
				val.GetResult();
				activityGamePlayPlotView.ChildView = null;
				activityGamePlayPlotView.ChildViewName = "";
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
	private struct _003CDoOnPlotViewBgFadeBlackScreen_003Ed__120 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public bool isFadeIn;

		public Action<ITalkItem?> callback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (num != 1)
				{
					activityGamePlayPlotView.IsFadeInBlackScreen = isFadeIn;
					UniTask val2;
					if (isFadeIn)
					{
						val2 = activityGamePlayPlotView.FadeInBgBlackScreen(callback);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadeBlackScreen_003Ed__120>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
					val2 = activityGamePlayPlotView.FadeOutBgBlackScreen(callback);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadeBlackScreen_003Ed__120>(ref val, ref this);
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
				goto end_IL_000e;
				IL_0089:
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
	private struct _003CDoOnPlotViewBgFadePhoto_003Ed__118 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public bool isFadeIn;

		public bool isFull;

		public Action<ITalkItem?> callback;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					activityGamePlayPlotView.ClearOptions();
					activityGamePlayPlotView.IsFadeInPhoto = isFadeIn;
					activityGamePlayPlotView.IsFullPhoto = isFull;
					if (!isFadeIn)
					{
						activityGamePlayPlotView.IsFullPhoto = true;
						val2 = activityGamePlayPlotView.FadeOutBgPhoto(callback);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__118>(ref val, ref this);
							return;
						}
						goto IL_00bb;
					}
					if (!isFull)
					{
						val2 = activityGamePlayPlotView.FadeInBgPhotoMiddle(path, callback);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__118>(ref val, ref this);
							return;
						}
						goto IL_01a2;
					}
					val2 = activityGamePlayPlotView.FadeInBgPhoto(path, callback);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__118>(ref val, ref this);
						return;
					}
					break;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a2;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01a2:
					val.GetResult();
					goto end_IL_000e;
					IL_012b:
					val.GetResult();
					goto end_IL_000e;
					IL_00bb:
					val.GetResult();
					activityGamePlayPlotView.IsFullPhoto = false;
					val2 = activityGamePlayPlotView.FadeOutBgPhotoMiddle(callback);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__118>(ref val, ref this);
						return;
					}
					goto IL_012b;
				}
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
	private struct _003CFadeInBgBlackScreen_003Ed__109 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public Action<ITalkItem?> callback;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					activityGamePlayPlotView.PlotFadeHidePromise = new CustomPromise<bool>();
					Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "FadeInBgBlackScreen黑幕进入", default(ReadOnlySpan<(string, object)>));
					activityGamePlayPlotView.PlotViewBlackScreenCallback = callback;
					activityGamePlayPlotView.AddTickBlackScreen();
					val = activityGamePlayPlotView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgBlackScreen_003Ed__109>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFadeInBgPhoto_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public Action<ITalkItem?> callback;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					ActivityGamePlayPlotView activityGamePlayPlotView2 = _003C_003E4__this;
					Action<ITalkItem?> callback = this.callback;
					activityGamePlayPlotView.PlotFadeHidePromise = new CustomPromise<bool>();
					activityGamePlayPlotView.IsFadeInPhoto = true;
					activityGamePlayPlotView.FadeTimePhoto = Number.op_Implicit(0);
					if (activityGamePlayPlotView.IsAlreadyHavePhoto)
					{
						if (!string.IsNullOrEmpty(path))
						{
							activityGamePlayPlotView.SetTextureByPath(path, activityGamePlayPlotView.BgWidgetFront, null, (bool _) =>
							{
								activityGamePlayPlotView2.PlotViewPhotoCallback = callback;
								activityGamePlayPlotView2.AddTickPhoto();
							});
						}
						else
						{
							activityGamePlayPlotView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", activityGamePlayPlotView.BgWidgetFront, null, (bool _) =>
							{
								activityGamePlayPlotView2.PlotViewPhotoCallback = callback;
								activityGamePlayPlotView2.AddTickPhoto();
							});
						}
					}
					else if (!string.IsNullOrEmpty(path))
					{
						activityGamePlayPlotView.SetTextureByPath(path, activityGamePlayPlotView.BgWidget, null, (bool _) =>
						{
							activityGamePlayPlotView2.PlotViewPhotoCallback = callback;
							activityGamePlayPlotView2.AddTickPhoto();
						});
					}
					else
					{
						activityGamePlayPlotView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", activityGamePlayPlotView.BgWidget, null, (bool _) =>
						{
							activityGamePlayPlotView2.PlotViewPhotoCallback = callback;
							activityGamePlayPlotView2.AddTickPhoto();
						});
					}
					val = activityGamePlayPlotView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgPhoto_003Ed__98>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFadeInBgPhotoMiddle_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public Action<ITalkItem?> callback;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					ActivityGamePlayPlotView activityGamePlayPlotView2 = _003C_003E4__this;
					Action<ITalkItem?> callback = this.callback;
					activityGamePlayPlotView.PlotFadeHidePromise = new CustomPromise<bool>();
					activityGamePlayPlotView.IsFadeInPhoto = true;
					activityGamePlayPlotView.FadeTimePhoto = Number.op_Implicit(0);
					if (!string.IsNullOrEmpty(path))
					{
						activityGamePlayPlotView.SetTextureByPath(path, activityGamePlayPlotView.WidgetMiddle, null, (bool _) =>
						{
							UUISprite? bgWidgetMiddle = activityGamePlayPlotView2.BgWidgetMiddle;
							if (bgWidgetMiddle != null)
							{
								((UUIItem)bgWidgetMiddle).SetUIActive(true);
							}
							activityGamePlayPlotView2.PlotViewPhotoCallback = callback;
							activityGamePlayPlotView2.AddTickPhoto();
						});
					}
					else
					{
						Log.Instance.Warn((ELogModule)218, (ELogAuthor)46, "PlotView设置图片,但未找到Path", default(ReadOnlySpan<(string, object)>));
						activityGamePlayPlotView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", activityGamePlayPlotView.WidgetMiddle, null, (bool _) =>
						{
							activityGamePlayPlotView2.PlotViewPhotoCallback = callback;
							activityGamePlayPlotView2.AddTickPhoto();
						});
					}
					val = activityGamePlayPlotView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgPhotoMiddle_003Ed__100>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFadeOutBgBlackScreen_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public Action<ITalkItem?> callback;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "FadeInBgBlackScreen黑幕退出", default(ReadOnlySpan<(string, object)>));
					activityGamePlayPlotView.PlotViewBlackScreenCallback = callback;
					activityGamePlayPlotView.PlotFadeShowPromise = new CustomPromise<bool>();
					activityGamePlayPlotView.AddTickBlackScreen();
					val = activityGamePlayPlotView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgBlackScreen_003Ed__110>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFadeOutBgPhoto_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public Action<ITalkItem?> callback;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					activityGamePlayPlotView.FadeTimePhoto = Number.op_Implicit(1000);
					activityGamePlayPlotView.PlotViewPhotoCallback = callback;
					activityGamePlayPlotView.PlotFadeShowPromise = new CustomPromise<bool>();
					activityGamePlayPlotView.AddTickPhoto();
					val = activityGamePlayPlotView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgPhoto_003Ed__99>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFadeOutBgPhotoMiddle_003Ed__101 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public Action<ITalkItem?> callback;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					activityGamePlayPlotView.FadeTimePhoto = Number.op_Implicit(1000);
					activityGamePlayPlotView.PlotViewPhotoCallback = callback;
					activityGamePlayPlotView.PlotFadeShowPromise = new CustomPromise<bool>();
					activityGamePlayPlotView.AddTickPhoto();
					val = activityGamePlayPlotView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgPhotoMiddle_003Ed__101>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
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
						goto IL_0107;
					}
					val2 = activityGamePlayPlotView.CommonLogic.DestroyPortraitItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__51>(ref val, ref this);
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
				UiParam obj = activityGamePlayPlotView.OpenParam as UiParam;
				if (obj == null || obj.DisableAnim != true)
				{
					val2 = activityGamePlayPlotView.PlaySequenceAsync("Close01", blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				goto end_IL_000e;
				IL_0107:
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityGamePlayPlotView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				}
				UiParam obj = activityGamePlayPlotView.OpenParam as UiParam;
				if (obj == null || obj.DisableAnim != true)
				{
					UniTask val2 = activityGamePlayPlotView.PlaySequenceAsync("Start01", blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_009d;
				}
				goto end_IL_000e;
				IL_009d:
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
	private struct _003COpenChildView_003Ed__113 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public ActivityGamePlayPlotView _003C_003E4__this;

		public bool isLoop;

		private string _003CprefabId_003E5__2;

		private string _003CanimationName_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityGamePlayPlotView activityGamePlayPlotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0193;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				}
				Nullable config = ConfigSpineBackgroundById.GetConfig(id, true);
				UniTask val2;
				if (config.HasValue)
				{
					SpineBackground value;
					if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
					{
						value = config.Value;
						string text;
						if (!StringUtils.IsEmpty(value.UiPrefabIdMaleVariant))
						{
							value = config.Value;
							text = value.UiPrefabIdMaleVariant;
						}
						else
						{
							value = config.Value;
							text = value.UiPrefabId;
						}
						_003CprefabId_003E5__2 = text;
						value = config.Value;
						string text2;
						if (!StringUtils.IsEmpty(value.AnimationNameMaleVariant))
						{
							value = config.Value;
							text2 = value.AnimationNameMaleVariant;
						}
						else
						{
							value = config.Value;
							text2 = value.AnimationName;
						}
						_003CanimationName_003E5__3 = text2;
					}
					else
					{
						value = config.Value;
						_003CprefabId_003E5__2 = value.UiPrefabId;
						value = config.Value;
						_003CanimationName_003E5__3 = value.AnimationName;
					}
					if (activityGamePlayPlotView.ChildView == null)
					{
						goto IL_01a1;
					}
					if (!(activityGamePlayPlotView.ChildViewName == _003CprefabId_003E5__2))
					{
						val2 = activityGamePlayPlotView.ChildView.CloseAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChildView_003Ed__113>(ref val, ref this);
							return;
						}
						goto IL_0193;
					}
					activityGamePlayPlotView.ChildView.PlaySpineAnimation(_003CanimationName_003E5__3, isLoop);
				}
				goto end_IL_000e;
				IL_01a1:
				UUIItem item = activityGamePlayPlotView.GetItem(25);
				activityGamePlayPlotView.ChildView = new PlotChildView();
				activityGamePlayPlotView.ChildViewName = _003CprefabId_003E5__2;
				val2 = activityGamePlayPlotView.ChildView.OpenAsync(item, _003CprefabId_003E5__2, _003CanimationName_003E5__3, isLoop);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChildView_003Ed__113>(ref val, ref this);
					return;
				}
				goto IL_0232;
				IL_0193:
				val.GetResult();
				activityGamePlayPlotView.ChildView = null;
				goto IL_01a1;
				IL_0232:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CprefabId_003E5__2 = null;
				_003CanimationName_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CprefabId_003E5__2 = null;
			_003CanimationName_003E5__3 = null;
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

	private const int FADE_TIME = 1000;

	private const float ROTATE_RATE_X = 0.06f;

	private const float ROTATE_RATE_Y = 0.03f;

	private const float ZOOM_RATE = 1.2f;

	private const string DEFAULT_PATH = "/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI";

	private const string CLICK_AUDIO_EVENT = "play_ui_ia_spl_plot_next";

	protected PopupCaptionItem CaptionItem;

	public List<PlotOption> CurOption = new List<PlotOption>();

	private PlotSkipComponent? SkipComp;

	private TimerHandle? DelayId;

	private TimerHandle? WaitingSkipTimerId;

	public PawnInteractController? InteractController;

	private List<ITalkItem>? PreTalkItems;

	private int PreTalkIndex;

	private bool CanJumpToNextTalk;

	private UUIItem? SkipSubtitleTipItem;

	private AUIContainerActor? ScreenEffectPlotRoot;

	private PlotTextCommonLogic? CommonLogic;

	private bool TickBlackScreenFade;

	private bool TickPhotoFade;

	private UUITexture? BgWidget;

	private UUITexture? BgWidgetFront;

	private UUITexture? WidgetMiddle;

	private UUISprite? BgWidgetMiddle;

	private UUISprite? BlackBgWidget;

	private CustomPromise<bool>? PlotFadeShowPromise;

	private CustomPromise<bool>? PlotFadeHidePromise;

	private Action<ITalkItem?>? PlotViewPhotoCallback;

	private Action<ITalkItem?>? PlotViewBlackScreenCallback;

	private Number FadeTimePhoto = Number.op_Implicit(0);

	private Number FadeTimeBlackScreen = Number.op_Implicit(0);

	private bool IsFadeInPhoto;

	private bool IsFadeInBlackScreen;

	private bool IsVisible = true;

	private bool IsAlreadyHavePhoto;

	private bool? IsFullPhoto;

	private bool IsShowBlackBg;

	private Nullable CurrentDragPosition;

	private TimerHandle? StartDelayTimer;

	private readonly Action OnSkip = () =>
	{
		FlowController.Instance.BackgroundFlow("UI点击跳过(PlotView)");
	};

	private readonly Action? OnSkipPop;

	private readonly Action? OnSkipCancel;

	private PlotChildView? ChildView;

	private string ChildViewName = "";

	public PlotOptionItem[]? Options => CommonLogic?.Options;

	public ITalkItem? CurrentSubtitle => CommonLogic.CurrentContent;

	public bool HasOptions
	{
		get
		{
			if (CurrentSubtitle == null || CurrentSubtitle.Options == null)
			{
				return false;
			}
			return CurrentSubtitle.Options.Count != 0;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUILayoutBase)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUISprite)),
			(16, typeof(UUITexture)),
			(17, typeof(UUITexture)),
			(18, typeof(UUIItem)),
			(19, typeof(UUITexture)),
			(20, typeof(UUISprite)),
			(21, typeof(UUIScrollViewComponent)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUISliderComponent)),
			(28, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(28));
		UUIButtonComponent closeBtn = CaptionItem.GetCloseBtn();
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		if (plotConfig.ActivityGamePlayPlotConfig.HasValue)
		{
			Nullable config = ConfigActivityGamePlayPlotById.GetConfig(plotConfig.ActivityGamePlayPlotConfig.Value, true);
			if (config.HasValue)
			{
				ActivityGamePlayPlot value = config.Value;
				if (value.NeedClose)
				{
					SkipComp = new PlotSkipComponent(closeBtn, OnSkip, OnSkipPop, null, OnSkipCancel);
				}
			}
		}
		UUIScrollViewComponent scrollView = GetScrollView(21);
		if (scrollView != null)
		{
			scrollView.SetCanScroll(false);
		}
		if (scrollView != null)
		{
			scrollView.SetRayCastTargetForScrollView(false);
		}
		CommonLogic = new PlotTextCommonLogic(GetItem(1), GetText(2), GetText(12), GetText(3), GetItem(9), scrollView, this, GetLayoutBase(5), GetItem(4), GetSlider(27), UiViewSequence, GetItem(26), GetItem(22));
		CommonLogic.SetPlotContentAnimFinishCallback(HandleSubtitleAnimFinished);
		SkipSubtitleTipItem = GetItem(13);
		SkipSubtitleTipItemActive(value: false);
		ShowWaitingPoint(enable: false);
		UpdateByPlotConfig();
		AddScreenEffectPlotRoot();
		FadeTimePhoto = Number.op_Implicit(0);
		FadeTimeBlackScreen = Number.op_Implicit(0);
		BgWidget = GetTexture(16);
		if (BgWidget != null)
		{
			((UUIItem)BgWidget).SetAlpha(0f);
		}
		BgWidgetFront = GetTexture(17);
		if (BgWidgetFront != null)
		{
			((UUIItem)BgWidgetFront).SetAlpha(0f);
		}
		WidgetMiddle = GetTexture(19);
		if (WidgetMiddle != null)
		{
			((UUIItem)WidgetMiddle).SetAlpha(0f);
		}
		BgWidgetMiddle = GetSprite(20);
		if (BgWidgetMiddle != null)
		{
			((UUIItem)BgWidgetMiddle).SetUIActive(false);
		}
		BlackBgWidget = GetSprite(15);
		if (BlackBgWidget != null)
		{
			((UUIItem)BlackBgWidget).SetAlpha(0f);
		}
		IsVisible = true;
	}

	private void ShowBlackBg(bool isShow)
	{
		if (isShow != IsShowBlackBg)
		{
			IsShowBlackBg = isShow;
			PlaySequence(isShow ? "PlotStart" : "PlotClose");
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__50))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__51))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: true);
	}

	protected override void OnBeforeHide()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: false);
		PlotModel.Instance.OptionEnable = true;
		SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", BgWidget);
		SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", BgWidgetFront);
		SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", WidgetMiddle);
		IsAlreadyHavePhoto = false;
		FadeTimePhoto = Number.op_Implicit(0);
		FadeTimeBlackScreen = Number.op_Implicit(0);
		RemoveTickPhoto();
		RemoveTickBlackScreen();
		CommonLogic.OnBeforeHide();
		ClearPlotView();
		TimerHandle? startDelayTimer = StartDelayTimer;
		if (startDelayTimer != null)
		{
			startDelayTimer.Remove();
		}
		StartDelayTimer = null;
		GetItem(26).SetUIActive(false);
		UniTaskExtensions.Forget(CloseChildView());
	}

	protected override void OnBeforeDestroy()
	{
		CommonLogic.Clear();
		RemoveScreenEffectPlotRoot();
		InteractController = null;
		PlotFadeShowPromise = null;
		PlotFadeHidePromise = null;
		SkipComp?.OnClear();
		SkipComp = null;
	}

	protected override void OnAddEventListener()
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add(EEventName.PlotConfigChanged, (Action)UpdateByPlotConfig);
		EventSystem.Instance.Add<ITalkItem>(EEventName.UpdatePlotSubtitle, UpdateSeqSubtitle);
		EventSystem.Instance.Add(EEventName.ShowPlotSubtitleOptions, (Action)ShowOptions);
		EventSystem.Instance.Add<SetHeadIconVisible, Action>(EEventName.UpdatePortraitVisible, HandlePortraitVisible);
		EventSystem.Instance.Add(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Add<PawnInteractController>(EEventName.TriggerPlotInteraction, TriggerPlotInteraction);
		EventSystem.Instance.Add<bool>(EEventName.HidePlotUi, HideAll);
		EventSystem.Instance.Add<bool, FKey>(EEventName.OnInputAnyKey, OnInputAnyKey);
		EventSystem.Instance.Add<bool, bool, string, Action>(EEventName.PlotViewBgFadePhoto, OnPlotViewBgFadePhoto);
		EventSystem.Instance.Add<bool, Action>(EEventName.PlotViewBgFadeBlackScreen, OnPlotViewBgFadeBlackScreen);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerPlotForward, OnNavigationTriggerPlotForward);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerPlotRight, OnNavigationTriggerPlotRight);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerPlotZoom, OnNavigationTriggerPlotZoom);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		SkipComp?.AddEventListener();
		InputDistributeController.Instance.BindTouch(0, OnTouchPlotVisible);
		UActorComponent componentByClass = ((UActorComponent)((ULGUIBehaviour)GetButton(0)).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		if (val != null)
		{
			val.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
			val.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
			val.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
			val.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnBtnSubtitleSkipClick);
			val.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallBack);
		}
		UUIItem item = GetItem(1);
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(3), ETermExplanationViewType.Center, ETermExplanationReportType.Plot, ETermExplanationViewAttachDirection.Up, item);
	}

	protected override void OnRemoveEventListener()
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Remove(EEventName.PlotConfigChanged, (Action)UpdateByPlotConfig);
		EventSystem.Instance.Remove<ITalkItem>(EEventName.UpdatePlotSubtitle, UpdateSeqSubtitle);
		EventSystem.Instance.Remove(EEventName.ShowPlotSubtitleOptions, (Action)ShowOptions);
		EventSystem.Instance.Remove<SetHeadIconVisible, Action>(EEventName.UpdatePortraitVisible, HandlePortraitVisible);
		EventSystem.Instance.Remove(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Remove<PawnInteractController>(EEventName.TriggerPlotInteraction, TriggerPlotInteraction);
		EventSystem.Instance.Remove<bool>(EEventName.HidePlotUi, HideAll);
		EventSystem.Instance.Remove<bool, FKey>(EEventName.OnInputAnyKey, OnInputAnyKey);
		EventSystem.Instance.Remove<bool, bool, string, Action>(EEventName.PlotViewBgFadePhoto, OnPlotViewBgFadePhoto);
		EventSystem.Instance.Remove<bool, Action>(EEventName.PlotViewBgFadeBlackScreen, OnPlotViewBgFadeBlackScreen);
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerPlotForward, OnNavigationTriggerPlotForward);
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerPlotRight, OnNavigationTriggerPlotRight);
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerPlotZoom, OnNavigationTriggerPlotZoom);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		SkipComp?.RemoveEventListener();
		InputDistributeController.Instance.UnBindTouch(0, OnTouchPlotVisible);
		UActorComponent componentByClass = ((UActorComponent)((ULGUIBehaviour)GetButton(0)).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		if (val != null)
		{
			((FScriptDelegate)val.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)val.OnPointerScrollCallBack).Unbind();
		}
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(3));
	}

	private void OnNavigationTriggerPlotForward(float value)
	{
		InputController.Instance.InputAxis(EInputAxis.LookUp, value);
	}

	private void OnNavigationTriggerPlotRight(float value)
	{
		InputController.Instance.InputAxis(EInputAxis.Turn, value);
	}

	private void OnNavigationTriggerPlotZoom(float value)
	{
		if (!MathUtils.Instance.IsNearlyZero((double)value, (double?)null))
		{
			float num = value * 1.2f;
			InputController.Instance.InputAxis(EInputAxis.Zoom, 0f - num);
		}
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (PlotModel.Instance.CanControlView)
		{
			CurrentDragPosition = eventData.GetLocalPointInPlane();
		}
	}

	private void OnPointerScrollCallBack(ULGUIPointerEventData? eventData)
	{
		if (PlotModel.Instance.CanControlView)
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				CurrentDragPosition = null;
				return;
			}
			float value = eventData.scrollAxisValue * 1.2f;
			InputController.Instance.InputAxis(EInputAxis.Zoom, value);
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!PlotModel.Instance.CanControlView)
		{
			return;
		}
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			CurrentDragPosition = null;
			return;
		}
		Nullable currentDragPosition = CurrentDragPosition;
		CurrentDragPosition = eventData.GetLocalPointInPlane();
		if (currentDragPosition.HasValue)
		{
			float num = (CurrentDragPosition.Value.Y - currentDragPosition.Value.Y) * 0.03f;
			float value = (CurrentDragPosition.Value.X - currentDragPosition.Value.X) * 0.06f;
			InputController.Instance.InputAxis(EInputAxis.Turn, value);
			InputController.Instance.InputAxis(EInputAxis.LookUp, 0f - num);
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (PlotModel.Instance.CanControlView)
		{
			CurrentDragPosition = null;
		}
	}

	protected override void OnTick(float delta)
	{
		if (TickPhotoFade)
		{
			OnFadeTickPhoto(delta);
		}
		if (TickBlackScreenFade)
		{
			OnFadeTickBlackScreen(delta);
		}
		CommonLogic.OnTick(delta);
	}

	public void SimulateClickSubtitle()
	{
	}

	public void SimulateClickOption()
	{
	}

	private void UpdateCaptionData()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		if (!plotConfig.ActivityGamePlayPlotConfig.HasValue)
		{
			return;
		}
		Nullable config = ConfigActivityGamePlayPlotById.GetConfig(plotConfig.ActivityGamePlayPlotConfig.Value, true);
		if (!config.HasValue)
		{
			return;
		}
		PopupCaptionItem captionItem = CaptionItem;
		ActivityGamePlayPlot value = config.Value;
		captionItem.SetTitleByTextIdAndArgNew(value.Name);
		PopupCaptionItem captionItem2 = CaptionItem;
		value = config.Value;
		captionItem2.SetTitleIcon(value.Icon);
		PopupCaptionItem captionItem3 = CaptionItem;
		value = config.Value;
		captionItem3.SetHelpBtnActive(value.HelpId != 0);
		value = config.Value;
		if (value.HelpId != 0)
		{
			CaptionItem.SetHelpCallBack(() =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				HelpController instance = HelpController.Instance;
				ActivityGamePlayPlot value2 = config.Value;
				instance.OpenHelpById(value2.HelpId);
			});
		}
		PopupCaptionItem captionItem4 = CaptionItem;
		value = config.Value;
		captionItem4.SetCloseBtnActive(value.NeedClose);
	}

	private void UpdateByPlotConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ClearOptions();
		UpdateCaptionData();
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(true);
		IsShowBlackBg = true;
		((UUIItem)GetSprite(7)).SetUIActive(IsShowBlackBg);
	}

	private void UpdateSeqSubtitle(ITalkItem inPlotSubtitleInfo)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Invalid comparison between Unknown and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		RemoveDelayTimer();
		CanJumpToNextTalk = false;
		TimerHandle? startDelayTimer = StartDelayTimer;
		if (startDelayTimer != null)
		{
			startDelayTimer.Remove();
		}
		StartDelayTimer = null;
		ICaptionParam captionParams = inPlotSubtitleInfo.CaptionParams;
		float num = ((captionParams != null) ? captionParams.StartTime : ((float?)null)).GetValueOrDefault() * 1000f;
		bool flag = false;
		if ((int)inPlotSubtitleInfo.Type.GetValueOrDefault() == 3)
		{
			ITalkItem val = inPlotSubtitleInfo;
			ITalkItemSystemOption val2 = (ITalkItemSystemOption)(object)((val is ITalkItemSystemOption) ? val : null);
			flag = val2 != null && val2.OptionConfig.KeepPreTalkItem == true;
		}
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC && num > 20f)
		{
			if (!flag)
			{
				ShowBlackBg(isShow: false);
			}
			ClearOptions();
			StartDelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Invalid comparison between Unknown and I4
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Invalid comparison between Unknown and I4
				StartDelayTimer = null;
				CommonLogic.UpdatePlotSubtitle(inPlotSubtitleInfo);
				if ((int)inPlotSubtitleInfo.Type.GetValueOrDefault() == 1 || (int)inPlotSubtitleInfo.Type.GetValueOrDefault() == 3)
				{
					HandleSubtitleActions();
				}
				else
				{
					PlaySubtitle(inPlotSubtitleInfo);
				}
			}), num, (Stat)null, (string)null, true, 1f);
			return;
		}
		CommonLogic.UpdatePlotSubtitle(inPlotSubtitleInfo);
		if ((int)inPlotSubtitleInfo.Type.GetValueOrDefault() == 1 || (int)inPlotSubtitleInfo.Type.GetValueOrDefault() == 3)
		{
			if (!flag)
			{
				ShowBlackBg(isShow: false);
			}
			ClearOptions();
			HandleSubtitleActions();
		}
		else
		{
			PlaySubtitle(inPlotSubtitleInfo);
		}
	}

	private void ShowOptions()
	{
		CommonLogic.ShowOptions();
	}

	private void ClearOptions()
	{
		CommonLogic.ClearOptions();
	}

	private void ShowUiExceptPhoto()
	{
		UUIItem? item = GetItem(23);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(24);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	private void HandlePortraitVisible(SetHeadIconVisible headIconInfo, Action callback)
	{
		CommonLogic.HandlePortraitVisible(RootItem, headIconInfo, callback);
	}

	private void TriggerPlotInteraction(PawnInteractController interactController)
	{
		CommonLogic.IsInteraction = true;
		InteractController = interactController;
		PreTalkItems = PlotController.Instance.GetTalkItemsOfFlow(InteractController.PreTalkConfigs);
		PreTalkIndex = -1;
		if (PreTalkItems != null)
		{
			PlotModel.Instance.FlowListName = InteractController.PreTalkConfigs.FlowListName;
			PlayNextPreTalk();
		}
		else
		{
			InitInteractOptions();
		}
	}

	private void PlaySubtitle(ITalkItem currentContent)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		ClearOptions();
		ShowBlackBg(isShow: true);
		if (CommonLogic.IsInteraction || !PlotModel.Instance.PlotConfig.CanInteractive)
		{
			SkipSubtitleTipItemActive(value: true);
			ShowWaitingPoint(enable: false);
			CanJumpToNextTalk = true;
			return;
		}
		float? num = currentContent.WaitTime;
		if (!num.HasValue)
		{
			num = (currentContent.WaitTime = PlotModel.Instance.PlotGlobalConfig.JumpWaitTime);
		}
		if ((double)num.Value < PlotModel.Instance.PlotTemplate.MinWaitingTime)
		{
			num = (currentContent.WaitTime = (float)PlotModel.Instance.PlotTemplate.MinWaitingTime);
		}
		double num4 = TimeUtil.Instance.SetTimeMillisecond(num.Value);
		if (num4 < 20.0)
		{
			SkipSubtitleTipItemActive(value: true);
			ShowWaitingPoint(enable: false);
			CanJumpToNextTalk = true;
			return;
		}
		SkipSubtitleTipItemActive(value: false);
		ShowWaitingPoint(enable: true);
		WaitingSkipTimerId = TimerSystem.Instance.Delay((TTimerAction)((float timeId) =>
		{
			ShowWaitingPoint(enable: false);
			WaitingSkipTimerId = null;
			CanJumpToNextTalk = true;
			if (!CommonLogic.IsTextAnimPlaying)
			{
				if (HasOptions)
				{
					HandleSubtitleActions();
					return;
				}
				if (PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual)
				{
					DelayHandleSubtitleActions();
				}
			}
			SkipSubtitleTipItemActive(value: true);
		}), (float)num4, (Stat)null, (string)null, true, 1f);
	}

	private void HandleSubtitleAnimFinished()
	{
		if (CommonLogic.IsInteraction)
		{
			DelayHandleSubtitleActions();
		}
		else if (CanJumpToNextTalk)
		{
			if (HasOptions)
			{
				SkipSubtitleTipItemActive(value: false);
				HandleSubtitleActions();
			}
			else if (PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual)
			{
				DelayHandleSubtitleActions();
			}
		}
	}

	private void DelayHandleSubtitleActions()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		RemoveDelayTimer();
		float num = 1f;
		if (CommonLogic.IsInteraction)
		{
			num = PlotModel.Instance.PlotGlobalConfig.EndWaitTimeInteraction;
		}
		else if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			num = PlotModel.Instance.PlotGlobalConfig.EndWaitTimeLevelC;
		}
		if ((double)num < PlotModel.Instance.PlotTemplate.MinWaitingTime)
		{
			num = (float)PlotModel.Instance.PlotTemplate.MinWaitingTime;
		}
		float num2 = num * 1000f;
		DelayId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SkipSubtitleTipItemActive(value: false);
			HandleSubtitleActions();
		}), (CommonLogic.PlayDelayTime <= num2) ? num2 : CommonLogic.PlayDelayTime.Value, (Stat)null, (string)null, true, 1f);
	}

	private void HandleSubtitleActions()
	{
		CanJumpToNextTalk = false;
		RemoveDelayTimer();
		if (CommonLogic.IsInteraction)
		{
			PlayNextPreTalk();
		}
		else
		{
			FlowController.Instance.FlowShowTalk.SubmitSubtitle(CommonLogic.CurrentContent);
		}
	}

	private void InitInteractOptions()
	{
		CommonLogic.InitInteractOptions();
	}

	private void PlayNextPreTalk()
	{
		PreTalkIndex++;
		if (PreTalkItems != null && PreTalkIndex < PreTalkItems.Count)
		{
			CommonLogic.ClearPlotContent();
			ITalkItem val = PreTalkItems[PreTalkIndex];
			CommonLogic.PlaySubtitle(val);
			PlaySubtitle(val);
		}
		else if (PreTalkItems != null && PreTalkIndex == PreTalkItems.Count)
		{
			InitInteractOptions();
		}
	}

	protected void OnBtnSubtitleSkipClick(ULGUIPointerEventData? eventData)
	{
		if (((eventData != null) ? eventData.dragComponent : null) != null && PlotModel.Instance.CanControlView)
		{
			return;
		}
		if (CommonLogic.IsInteraction)
		{
			if (PreTalkItems == null || PreTalkIndex >= PreTalkItems.Count)
			{
				return;
			}
		}
		else if (!FlowController.Instance.IsInShowTalk())
		{
			return;
		}
		if (!CanJumpToNextTalk)
		{
			if (WaitingSkipTimerId != null && CommonLogic.SubtitleAnimationTimer == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("TalkId", CommonLogic.CurrentContent.Id);
				buffer[1] = ("WaitTime", CommonLogic.CurrentContent.WaitTime);
				buffer[2] = ("AnimationTime", CommonLogic.GetPlotContentAnimDuration());
				instance.Warn((ELogModule)115, (ELogAuthor)27, "当前字幕已显示完全，但等待时间未结束，无法点到下一句", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else if (CommonLogic.SubtitleAnimationTimer != null)
		{
			CommonLogic.ForceSkipPlotContentAnim();
		}
		else
		{
			SkipSubtitleTipItemActive(value: false);
			HandleSubtitleActions();
			AudioSystem.Instance.PostEvent("play_ui_ia_spl_plot_next");
		}
	}

	private void OnOpenView(EUiViewName viewName, int _)
	{
		if (viewName == EUiViewName.PlotReviewView)
		{
			AudioSystem.Instance.PostEvent("plot_review_enter");
		}
	}

	private void OnCloseView(EUiViewName viewName, int _)
	{
		if (viewName == EUiViewName.PlotReviewView)
		{
			AudioSystem.Instance.PostEvent("plot_review_exit");
			IsVisible = true;
			ShowUiExceptPhoto();
		}
	}

	private void SkipSubtitleTipItemActive(bool value)
	{
		PlotModel.Instance.CanClick = value;
		UUIItem? skipSubtitleTipItem = SkipSubtitleTipItem;
		if (skipSubtitleTipItem != null)
		{
			skipSubtitleTipItem.SetUIActive(value);
		}
		EventSystem.Instance.Emit(EEventName.NavigationRefreshPlotNextPage, value);
	}

	private void ShowWaitingPoint(bool enable)
	{
		GetItem(14).SetUIActive(enable);
	}

	private void RemoveDelayTimer()
	{
		if (TimerSystem.Instance.Has(DelayId))
		{
			TimerSystem.Instance.Remove(DelayId);
		}
		DelayId = null;
	}

	public void RemoveWaitSkipTimer()
	{
		if (TimerSystem.Instance.Has(WaitingSkipTimerId))
		{
			TimerSystem.Instance.Remove(WaitingSkipTimerId);
		}
		WaitingSkipTimerId = null;
	}

	private void HideAll(bool isHidden)
	{
		RootItem.SetUIActive(!isHidden);
	}

	private void OnInputAnyKey(bool bPress, FKey _)
	{
		if (bPress && !IsVisible)
		{
			IsVisible = true;
			ShowUiExceptPhoto();
		}
	}

	private void OnTouchPlotVisible(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin && !IsVisible)
		{
			IsVisible = true;
			ShowUiExceptPhoto();
		}
	}

	private Number GetCurrentPercentPhoto()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		float rangePct = MathUtils.Instance.GetRangePct(0f, 1000f, Number.op_Implicit(FadeTimePhoto));
		if (IsAlreadyHavePhoto && IsFadeInPhoto)
		{
			((UUIItem)BgWidgetFront).SetAlpha(rangePct);
		}
		else
		{
			if (!IsFadeInPhoto && ((UUIItem)BgWidget).GetAlpha() <= 0f)
			{
				return Number.op_Implicit(0);
			}
			((UUIItem)BgWidget).SetAlpha(rangePct);
		}
		return Number.op_Implicit(rangePct);
	}

	private Number GetCurrentPercentPhotoMiddle()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		float rangePct = MathUtils.Instance.GetRangePct(0f, 1000f, Number.op_Implicit(FadeTimePhoto));
		if (!IsFadeInPhoto && ((UUIItem)WidgetMiddle).GetAlpha() <= 0f)
		{
			return Number.op_Implicit(0);
		}
		((UUIItem)WidgetMiddle).SetAlpha(rangePct);
		return Number.op_Implicit(rangePct);
	}

	private void OnFadeTickPhoto(float deltaTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (FadeTimePhoto < Number.op_Implicit(0))
		{
			FadeTimePhoto = Number.op_Implicit(0);
		}
		if (FadeTimePhoto > Number.op_Implicit(1000))
		{
			FadeTimePhoto = Number.op_Implicit(1000);
		}
		if (IsFadeInPhoto)
		{
			FadeTimePhoto += Number.op_Implicit(deltaTime);
			if (IsFullPhoto == true)
			{
				if (GetCurrentPercentPhoto() > Number.op_Implicit(1))
				{
					RemoveTickPhoto();
					OnCloseEventPhoto();
				}
			}
			else if (GetCurrentPercentPhotoMiddle() > Number.op_Implicit(1))
			{
				RemoveTickPhoto();
				OnCloseEventPhoto();
			}
			return;
		}
		FadeTimePhoto -= Number.op_Implicit(deltaTime);
		if (IsFullPhoto == true)
		{
			if (GetCurrentPercentPhoto() <= Number.op_Implicit(0))
			{
				RemoveTickPhoto();
				OnCloseEventPhoto();
			}
		}
		else if (GetCurrentPercentPhotoMiddle() <= Number.op_Implicit(0))
		{
			RemoveTickPhoto();
			OnCloseEventPhoto();
		}
	}

	private void OnCloseEventPhoto()
	{
		if (IsFullPhoto == true)
		{
			if (IsFadeInPhoto && PlotFadeHidePromise != null)
			{
				Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot图片FadeIn结束", default(ReadOnlySpan<(string, object)>));
				if (IsAlreadyHavePhoto)
				{
					((UUITextureBase)BgWidget).SetTexture(((UUITextureBase)BgWidgetFront).GetTexture());
					((UUIItem)BgWidgetFront).SetAlpha(0f);
					PlotFadeHidePromise.SetResult(true);
					PlotFadeHidePromise = null;
				}
				else
				{
					PlotFadeHidePromise.SetResult(true);
					PlotFadeHidePromise = null;
				}
				IsAlreadyHavePhoto = true;
			}
			else if (!IsFadeInPhoto && PlotFadeShowPromise != null)
			{
				Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot图片FadeOut结束", default(ReadOnlySpan<(string, object)>));
				PlotFadeShowPromise.SetResult(true);
				PlotFadeShowPromise = null;
				SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", BgWidget);
				IsAlreadyHavePhoto = false;
				PlotController.Instance.ResetViewControl();
			}
		}
		else if (IsFadeInPhoto && PlotFadeHidePromise != null)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot Middle图片FadeIn结束", default(ReadOnlySpan<(string, object)>));
			PlotFadeHidePromise.SetResult(true);
			PlotFadeHidePromise = null;
			IsAlreadyHavePhoto = true;
		}
		else if (!IsFadeInPhoto && PlotFadeShowPromise != null)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot Middle图片FadeOut结束", default(ReadOnlySpan<(string, object)>));
			UUISprite? bgWidgetMiddle = BgWidgetMiddle;
			if (bgWidgetMiddle != null)
			{
				((UUIItem)bgWidgetMiddle).SetUIActive(false);
			}
			PlotFadeShowPromise.SetResult(true);
			PlotFadeShowPromise = null;
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", WidgetMiddle);
			IsAlreadyHavePhoto = false;
			PlotController.Instance.ResetViewControl();
		}
		PlotViewPhotoCallback?.Invoke(CurrentSubtitle);
	}

	[AsyncStateMachine(typeof(_003CFadeInBgPhoto_003Ed__98))]
	public UniTask FadeInBgPhoto(string? path = null, Action<ITalkItem?>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgPhoto_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgPhoto_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgPhoto_003Ed__99))]
	public UniTask FadeOutBgPhoto(Action<ITalkItem?>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgPhoto_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgPhoto_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeInBgPhotoMiddle_003Ed__100))]
	public UniTask FadeInBgPhotoMiddle(string? path = null, Action<ITalkItem?>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgPhotoMiddle_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgPhotoMiddle_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgPhotoMiddle_003Ed__101))]
	public UniTask FadeOutBgPhotoMiddle(Action<ITalkItem?>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgPhotoMiddle_003Ed__101 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgPhotoMiddle_003Ed__101>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddTickPhoto()
	{
		TickPhotoFade = true;
	}

	private void RemoveTickPhoto()
	{
		TickPhotoFade = false;
	}

	private void AddTickBlackScreen()
	{
		TickBlackScreenFade = true;
	}

	private void RemoveTickBlackScreen()
	{
		TickBlackScreenFade = false;
	}

	private Number GetCurrentPercentBlackScreen()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		float rangePct = MathUtils.Instance.GetRangePct(0f, 1000f, Number.op_Implicit(FadeTimeBlackScreen));
		((UUIItem)BlackBgWidget).SetAlpha(rangePct);
		return Number.op_Implicit(rangePct);
	}

	private void OnFadeTickBlackScreen(float deltaTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (FadeTimeBlackScreen < Number.op_Implicit(0))
		{
			FadeTimeBlackScreen = Number.op_Implicit(0);
		}
		if (FadeTimeBlackScreen > Number.op_Implicit(1000))
		{
			FadeTimeBlackScreen = Number.op_Implicit(1000);
		}
		if (IsFadeInBlackScreen)
		{
			FadeTimeBlackScreen += Number.op_Implicit(deltaTime);
			if (GetCurrentPercentBlackScreen() > Number.op_Implicit(1))
			{
				RemoveTickBlackScreen();
				OnCloseEventBlackScreen();
			}
		}
		else
		{
			FadeTimeBlackScreen -= Number.op_Implicit(deltaTime);
			if (GetCurrentPercentBlackScreen() < Number.op_Implicit(0))
			{
				RemoveTickBlackScreen();
				OnCloseEventBlackScreen();
			}
		}
	}

	private void OnCloseEventBlackScreen()
	{
		if (IsFadeInBlackScreen && PlotFadeHidePromise != null)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot黑幕FadeIn结束", default(ReadOnlySpan<(string, object)>));
			PlotFadeHidePromise.SetResult(true);
			PlotFadeHidePromise = null;
		}
		else if (!IsFadeInBlackScreen && PlotFadeShowPromise != null)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot黑幕FadeOut结束", default(ReadOnlySpan<(string, object)>));
			PlotFadeShowPromise.SetResult(true);
			PlotFadeShowPromise = null;
		}
		PlotViewBlackScreenCallback?.Invoke(CurrentSubtitle);
	}

	[AsyncStateMachine(typeof(_003CFadeInBgBlackScreen_003Ed__109))]
	public UniTask FadeInBgBlackScreen(Action<ITalkItem?>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgBlackScreen_003Ed__109 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgBlackScreen_003Ed__109>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgBlackScreen_003Ed__110))]
	public UniTask FadeOutBgBlackScreen(Action<ITalkItem?>? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgBlackScreen_003Ed__110 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgBlackScreen_003Ed__110>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenChildView_003Ed__113))]
	public UniTask OpenChildView(int id, bool isLoop)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenChildView_003Ed__113 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.isLoop = isLoop;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenChildView_003Ed__113>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseChildView_003Ed__114))]
	public UniTask CloseChildView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseChildView_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseChildView_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void AddScreenEffectPlotRoot()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		UUIItem item = GetItem(11);
		if (instance != null && ((UnrealObject)instance).IsValid() && item != null)
		{
			AUIContainerActor ScreenEffectPlotRoot = null;
			instance.GetScreenEffectPlotRoot(ref ScreenEffectPlotRoot);
			this.ScreenEffectPlotRoot = ScreenEffectPlotRoot;
			if (this.ScreenEffectPlotRoot != null && ((UnrealObject)this.ScreenEffectPlotRoot).IsValid())
			{
				((AActor)this.ScreenEffectPlotRoot).K2_AttachRootComponentTo((USceneComponent)(object)item, default(FName), (EAttachLocation)0, true);
			}
		}
	}

	public void RemoveScreenEffectPlotRoot()
	{
		if (ScreenEffectPlotRoot != null && ((UnrealObject)ScreenEffectPlotRoot).IsValid())
		{
			((AActor)ScreenEffectPlotRoot).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		ScreenEffectPlotRoot = null;
	}

	private void OnPlotViewBgFadePhoto(bool isFadeIn, bool isFull, string? path, Action? callback)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		DoOnPlotViewBgFadePhoto(isFadeIn, isFull, path, (ITalkItem? _) =>
		{
			callback?.Invoke();
		});
	}

	[AsyncStateMachine(typeof(_003CDoOnPlotViewBgFadePhoto_003Ed__118))]
	private UniTask DoOnPlotViewBgFadePhoto(bool isFadeIn, bool isFull, string? path, Action<ITalkItem?>? callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CDoOnPlotViewBgFadePhoto_003Ed__118 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFadeIn = isFadeIn;
		obj.isFull = isFull;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoOnPlotViewBgFadePhoto_003Ed__118>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPlotViewBgFadeBlackScreen(bool isFadeIn, Action? callback)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(DoOnPlotViewBgFadeBlackScreen(isFadeIn, (ITalkItem? _) =>
		{
			callback?.Invoke();
		}));
	}

	[AsyncStateMachine(typeof(_003CDoOnPlotViewBgFadeBlackScreen_003Ed__120))]
	private UniTask DoOnPlotViewBgFadeBlackScreen(bool isFadeIn, Action<ITalkItem?>? callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDoOnPlotViewBgFadeBlackScreen_003Ed__120 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFadeIn = isFadeIn;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoOnPlotViewBgFadeBlackScreen_003Ed__120>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearPlotSubtitle()
	{
		ClearPlotView();
		CommonLogic.ClearPlotContent();
	}

	private void ClearPlotView()
	{
		RemoveWaitSkipTimer();
		RemoveDelayTimer();
		ClearOptions();
		GetItem(1).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		((UUIItem)GetText(12)).SetUIActive(false);
		GetItem(9).SetUIActive(false);
	}
}
