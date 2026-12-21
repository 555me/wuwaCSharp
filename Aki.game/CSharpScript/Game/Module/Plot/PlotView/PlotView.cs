using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), ISimulatePlot
{
	private enum EPlotChildCom
	{
		BtnAuto,
		BtnNextPage,
		BtnSkip,
		PlotText,
		NPCName,
		TxtList,
		OptionItem,
		OptionLayout,
		TextList,
		PlotBg,
		PlotTextUHD,
		PanelLine,
		TxtFloat,
		ScreenEffect,
		AutoPlayManualItem,
		AutoPlaySemiAutoItem,
		AutoPlayAutoItem,
		NPCTitle,
		BtnHide,
		NextIcon,
		WaitingPoint,
		BlackScreenBg,
		PhotoScreenBg,
		PhotoScreenBgFront,
		DoingText,
		PhotoScreenMiddle,
		PhotoScreenBgMiddle,
		TextScrollView,
		OptionAdjustItem,
		PnlBg,
		PnlInfo,
		SonUi,
		BlockOption,
		BtnReview,
		OptionLimitBar,
		VideoLayout,
		AniSkipIn,
		AniSkipOut,
		AniReviewIn,
		AniReviewOut,
		AniAutoHideIn,
		AniAutoHideOut,
		TextDebugInfo,
		FullscreenAdaptAnchor,
		ImportantList,
		PnlLayout02,
		TextScrollViewCopy,
		ImportantOptionTipsIcon,
		ImportantOptionTipsText,
		AutoSelectTimeBar,
		AutoSelectText,
		AniAutoTextIn,
		AniAutoTextOut,
		NextIconNew
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseChildView_003Ed__171 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotView _003C_003E4__this;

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
			PlotView plotView = _003C_003E4__this;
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
				if (plotView.ChildView != null)
				{
					UniTask val2 = plotView.ChildView.CloseAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseChildView_003Ed__171>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
				val.GetResult();
				plotView.ChildView = null;
				plotView.ChildViewName = "";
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
	private struct _003CDoOnPlotViewBgFadeBlackScreen_003Ed__146 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotView _003C_003E4__this;

		public bool isFadeIn;

		public Action callback;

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
			PlotView plotView = _003C_003E4__this;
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
					plotView.IsFadeInBlackScreen = isFadeIn;
					UniTask val2;
					if (isFadeIn)
					{
						val2 = plotView.FadeInBgBlackScreen(callback);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadeBlackScreen_003Ed__146>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
					val2 = plotView.FadeOutBgBlackScreen(callback);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadeBlackScreen_003Ed__146>(ref val, ref this);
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
	private struct _003CDoOnPlotViewBgFadePhoto_003Ed__144 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotView _003C_003E4__this;

		public bool isFadeIn;

		public bool isFull;

		public Action callback;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					plotView.ClearOptions();
					plotView.IsFadeInPhoto = isFadeIn;
					plotView.IsFullPhoto = isFull;
					if (!isFadeIn)
					{
						plotView.IsFullPhoto = true;
						val2 = plotView.FadeOutBgPhoto();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__144>(ref val, ref this);
							return;
						}
						goto IL_00b6;
					}
					if (!isFull)
					{
						val2 = plotView.FadeInBgPhotoMiddle(path, callback);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__144>(ref val, ref this);
							return;
						}
						goto IL_01ab;
					}
					val2 = plotView.FadeInBgPhoto(path, callback);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__144>(ref val, ref this);
						return;
					}
					break;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ab;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0121:
					val.GetResult();
					if (callback != null)
					{
						callback();
					}
					goto end_IL_000e;
					IL_01ab:
					val.GetResult();
					goto end_IL_000e;
					IL_00b6:
					val.GetResult();
					plotView.IsFullPhoto = false;
					val2 = plotView.FadeOutBgPhotoMiddle();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnPlotViewBgFadePhoto_003Ed__144>(ref val, ref this);
						return;
					}
					goto IL_0121;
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
	private struct _003CFadeInBgBlackScreen_003Ed__166 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public PlotView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Action callback = this.callback;
					plotView.PlotFadeHidePromise = new CustomPromise<bool>();
					Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "FadeInBgBlackScreen黑幕进入", default(ReadOnlySpan<(string, object)>));
					plotView.PlotViewBlackScreenCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
					{
						callback();
					})) : null);
					plotView.AddTickBlackScreen();
					val = plotView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgBlackScreen_003Ed__166>(ref val, ref this);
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
	private struct _003CFadeInBgPhoto_003Ed__157 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotView _003C_003E4__this;

		public Action callback;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PlotView plotView2 = _003C_003E4__this;
					Action callback = this.callback;
					plotView.PlotFadeHidePromise = new CustomPromise<bool>();
					plotView.IsFadeInPhoto = true;
					plotView.FadeTimePhoto = 0f;
					if (plotView.IsAlreadyHavePhoto)
					{
						if (path != null)
						{
							plotView.SetTextureByPath(path, plotView.BgWidgetFront, null, (bool _) =>
							{
								plotView2.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
								{
									callback();
								})) : null);
								plotView2.AddTickPhoto();
							});
						}
						else
						{
							plotView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", plotView.BgWidgetFront, null, (bool _) =>
							{
								plotView2.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
								{
									callback();
								})) : null);
								plotView2.AddTickPhoto();
							});
						}
					}
					else if (path != null)
					{
						plotView.SetTextureByPath(path, plotView.BgWidget, null, (bool _) =>
						{
							plotView2.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
							{
								callback();
							})) : null);
							plotView2.AddTickPhoto();
						});
					}
					else
					{
						plotView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", plotView.BgWidget, null, (bool _) =>
						{
							plotView2.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
							{
								callback();
							})) : null);
							plotView2.AddTickPhoto();
						});
					}
					val = plotView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgPhoto_003Ed__157>(ref val, ref this);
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
	private struct _003CFadeInBgPhotoMiddle_003Ed__159 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotView _003C_003E4__this;

		public Action callback;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PlotView plotView2 = _003C_003E4__this;
					Action callback = this.callback;
					plotView.PlotFadeHidePromise = new CustomPromise<bool>();
					plotView.IsFadeInPhoto = true;
					plotView.FadeTimePhoto = 0f;
					if (path != null)
					{
						plotView.SetTextureByPath(path, plotView.WidgetMiddle, null, (bool _) =>
						{
							UUISprite? bgWidgetMiddle = plotView2.BgWidgetMiddle;
							if (bgWidgetMiddle != null)
							{
								((UUIItem)bgWidgetMiddle).SetUIActive(true);
							}
							plotView2.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
							{
								callback();
							})) : null);
							plotView2.AddTickPhoto();
						});
					}
					else
					{
						Log.Instance.Warn((ELogModule)218, (ELogAuthor)46, "PlotView设置图片,但未找到Path", default(ReadOnlySpan<(string, object)>));
						plotView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", plotView.WidgetMiddle, null, (bool _) =>
						{
							plotView2.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
							{
								callback();
							})) : null);
							plotView2.AddTickPhoto();
						});
					}
					val = plotView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgPhotoMiddle_003Ed__159>(ref val, ref this);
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
	private struct _003CFadeOutBgBlackScreen_003Ed__167 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public PlotView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Action callback = this.callback;
					Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "FadeInBgBlackScreen黑幕退出", default(ReadOnlySpan<(string, object)>));
					plotView.PlotViewBlackScreenCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
					{
						callback();
					})) : null);
					plotView.PlotFadeShowPromise = new CustomPromise<bool>();
					plotView.AddTickBlackScreen();
					val = plotView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgBlackScreen_003Ed__167>(ref val, ref this);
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
	private struct _003CFadeOutBgPhoto_003Ed__158 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public PlotView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Action callback = this.callback;
					plotView.FadeTimePhoto = 1000f;
					plotView.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
					{
						callback();
					})) : null);
					plotView.PlotFadeShowPromise = new CustomPromise<bool>();
					plotView.AddTickPhoto();
					val = plotView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgPhoto_003Ed__158>(ref val, ref this);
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
	private struct _003CFadeOutBgPhotoMiddle_003Ed__160 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public PlotView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Action callback = this.callback;
					plotView.FadeTimePhoto = 1000f;
					plotView.PlotViewPhotoCallback = ((callback != null) ? ((Action<ITalkItem>)((ITalkItem? talkItem) =>
					{
						callback();
					})) : null);
					plotView.PlotFadeShowPromise = new CustomPromise<bool>();
					plotView.AddTickPhoto();
					val = plotView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgPhotoMiddle_003Ed__160>(ref val, ref this);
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotView _003C_003E4__this;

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
			PlotView plotView = _003C_003E4__this;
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
					val2 = plotView.CommonLogic.DestroyPortraitItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__70>(ref val, ref this);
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
				UiParam obj = plotView.OpenParam as UiParam;
				if (obj == null || obj.DisableAnim != true)
				{
					val2 = plotView.PlaySequenceAsync("Close01", blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__70>(ref val, ref this);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotView _003C_003E4__this;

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
			PlotView plotView = _003C_003E4__this;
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
				UiParam obj = plotView.OpenParam as UiParam;
				if (obj == null || obj.DisableAnim != true)
				{
					UniTask val2 = plotView.PlaySequenceAsync("Start01", blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__69>(ref val, ref this);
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
	private struct _003COpenChildView_003Ed__170 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public PlotView _003C_003E4__this;

		public bool isLoop;

		private string _003CprefabId_003E5__2;

		private PlotChildView _003ColdChildView_003E5__3;

		private PlotChildView _003CnewChildView_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotView plotView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01aa;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022e;
				}
				Nullable config = ConfigSpineBackgroundById.GetConfig(id, true);
				_003CprefabId_003E5__2 = null;
				string text = null;
				SpineBackground value;
				if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
				{
					value = config.Value;
					string text2;
					if (!StringUtils.IsEmpty(value.UiPrefabIdMaleVariant))
					{
						value = config.Value;
						text2 = value.UiPrefabIdMaleVariant;
					}
					else
					{
						value = config.Value;
						text2 = value.UiPrefabId;
					}
					_003CprefabId_003E5__2 = text2;
					value = config.Value;
					string text3;
					if (!StringUtils.IsEmpty(value.AnimationNameMaleVariant))
					{
						value = config.Value;
						text3 = value.AnimationNameMaleVariant;
					}
					else
					{
						value = config.Value;
						text3 = value.AnimationName;
					}
					text = text3;
				}
				else
				{
					value = config.Value;
					_003CprefabId_003E5__2 = value.UiPrefabId;
					value = config.Value;
					text = value.AnimationName;
				}
				UniTask val2;
				if (plotView.ChildView == null || !(plotView.ChildViewName == _003CprefabId_003E5__2))
				{
					UUIItem item = plotView.GetItem(31);
					_003ColdChildView_003E5__3 = plotView.ChildView;
					_003CnewChildView_003E5__4 = new PlotChildView();
					val2 = _003CnewChildView_003E5__4.OpenAsync(item, _003CprefabId_003E5__2, text, isLoop);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChildView_003Ed__170>(ref val, ref this);
						return;
					}
					goto IL_01aa;
				}
				plotView.ChildView.PlaySpineAnimation(text, isLoop);
				goto end_IL_000e;
				IL_01aa:
				val.GetResult();
				plotView.ChildView = _003CnewChildView_003E5__4;
				plotView.ChildViewName = _003CprefabId_003E5__2;
				if (_003ColdChildView_003E5__3 != null)
				{
					val2 = _003ColdChildView_003E5__3.CloseAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenChildView_003Ed__170>(ref val, ref this);
						return;
					}
					goto IL_022e;
				}
				goto end_IL_000e;
				IL_022e:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CprefabId_003E5__2 = null;
				_003ColdChildView_003E5__3 = null;
				_003CnewChildView_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CprefabId_003E5__2 = null;
			_003ColdChildView_003E5__3 = null;
			_003CnewChildView_003E5__4 = null;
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

	private const float PLOT_AUTO_HIDE_MOUSE_DELAY = 3000f;

	private const string AUTO_SELECT_TEXT_HALF_AUTO = "HotKeyText_HalfAutoPlot_Name";

	private const string AUTO_SELECT_TEXT_AUTO = "HotKeyText_AutoPlot_Name";

	private const string AUTO_SELECT_TEXT_CANCEL_AUTO = "HotKeyText_CancelAutoPlot_Name";

	public List<PlotOption> CurOption = new List<PlotOption>();

	private TimerHandle? DelayId;

	private TimerHandle? WaitingSkipTimerId;

	public PawnInteractController? InteractController;

	private List<ITalkItem>? PreTalkItems;

	private int PreTalkIndex;

	private bool CanJumpToNextTalk;

	private UUIItem? SkipSubtitleTipItem;

	private UUIItem? SkipSubtitleTipItemNew;

	private float PlotTextInitialAnchorY;

	private AUIContainerActor? ScreenEffectPlotRoot;

	private PlotSkipComponent? SkipComp;

	private PlotReviewComponent? ReviewComp;

	private PlotTextCommonLogic? CommonLogic;

	private bool ImmersiveInputWakeState;

	private bool? MainButtonsTweenShown;

	private bool? SkipTweenShown;

	private bool? ReviewTweenShown;

	private bool PendingImmersiveSleep;

	private TimerHandle? PendingImmersiveSleepTimerId;

	private Dictionary<int, List<ULGUIPlayTweenComponent>>? TweenAnimMap;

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

	private float FadeTimePhoto;

	private float FadeTimeBlackScreen;

	private bool IsFadeInPhoto;

	private bool IsFadeInBlackScreen;

	private bool IsVisible = true;

	private bool IsAlreadyHavePhoto;

	private bool? IsFullPhoto;

	private bool IsShowBlackBg;

	private Nullable CurrentDragPosition;

	private TimerHandle? StartDelayTimer;

	private bool IsSubtitleFinishDelay;

	private bool IsAudioFinishDelay;

	private TimerHandle? AudioEndDelayId;

	private readonly Action<ULGUIPointerEventData?> OnPointerScrollCallBack = (ULGUIPointerEventData? eventData) =>
	{
		if (PlotModel.Instance.CanControlView)
		{
			float value = eventData.scrollAxisValue * 1.2f;
			InputController.Instance.InputAxis(EInputAxis.Zoom, value);
		}
	};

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
		int num = 54;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUISprite));
		num2++;
		span[num2] = (22, typeof(UUITexture));
		num2++;
		span[num2] = (23, typeof(UUITexture));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUITexture));
		num2++;
		span[num2] = (26, typeof(UUISprite));
		num2++;
		span[num2] = (27, typeof(UUIScrollViewComponent));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (34, typeof(UUISliderComponent));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIText));
		num2++;
		span[num2] = (43, typeof(UUIItem));
		num2++;
		span[num2] = (44, typeof(UUIItem));
		num2++;
		span[num2] = (45, typeof(UUIItem));
		num2++;
		span[num2] = (46, typeof(UUIItem));
		num2++;
		span[num2] = (47, typeof(UUITexture));
		num2++;
		span[num2] = (48, typeof(UUIText));
		num2++;
		span[num2] = (49, typeof(UUISliderComponent));
		num2++;
		span[num2] = (50, typeof(UUIText));
		num2++;
		span[num2] = (51, typeof(UUIItem));
		num2++;
		span[num2] = (52, typeof(UUIItem));
		num2++;
		span[num2] = (53, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnAutoClick));
		num++;
		span2[num] = (18, new Action(OnBtnHideClick));
		num++;
		span2[num] = (33, new Action(OnBtnReviewClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().GetRenderCanvas().bPostTickUpdate = false;
		UUIScrollViewComponent scrollView = GetScrollView(27);
		if (scrollView != null)
		{
			scrollView.SetCanScroll(false);
		}
		if (scrollView != null)
		{
			scrollView.SetRayCastTargetForScrollView(false);
		}
		UUIText? text = GetText(42);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		CommonLogic = new PlotTextCommonLogic(GetItem(3), GetText(4), GetText(17), GetText(5), GetItem(11), scrollView, this, GetLayoutBase(7), GetItem(6), GetSlider(34), UiViewSequence, GetItem(32), GetItem(28), GetItem(44), GetTexture(47), GetText(48), (string path, UUITexture texture) =>
		{
			SetTextureByPath(path, texture);
		}, GetSlider(49), () =>
		{
			UpdateAutoPlayButton();
		}, GetItem(45));
		CommonLogic.SetPlotContentAnimFinishCallback(HandleSubtitleAnimFinished);
		CommonLogic.SetPlotAudioEndCallback(HandlePlotAudioEnd);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		SkipComp = new PlotSkipComponent(GetButton(2), OnSkip, OnSkipPop, null, OnSkipCancel);
		SkipComp.EnableSkipButton(enable: false);
		((ULGUIBehaviour)GetButton(33)).RootUIComp.Get().SetUIActive(false);
		ReviewComp = new PlotReviewComponent(GetButton(33), OnBtnReviewClick);
		ReviewComp.EnableReviewButton(enable: false);
		SkipSubtitleTipItem = GetItem(19);
		SkipSubtitleTipItemNew = GetItem(53);
		PlotTextInitialAnchorY = GetItem(3).GetAnchorOffsetY();
		SkipSubtitleTipItemActive(value: false);
		ShowWaitingPoint(enable: false);
		UpdateByPlotConfig();
		AddScreenEffectPlotRoot();
		InitTweenAnim(36);
		InitTweenAnim(37);
		InitTweenAnim(38);
		InitTweenAnim(39);
		InitTweenAnim(40);
		InitTweenAnim(41);
		InitTweenAnim(51);
		InitTweenAnim(52);
		FadeTimePhoto = 0f;
		FadeTimeBlackScreen = 0f;
		BgWidget = GetTexture(22);
		if (BgWidget != null)
		{
			((UUIItem)BgWidget).SetAlpha(0f);
		}
		BgWidgetFront = GetTexture(23);
		if (BgWidgetFront != null)
		{
			((UUIItem)BgWidgetFront).SetAlpha(0f);
		}
		WidgetMiddle = GetTexture(25);
		if (WidgetMiddle != null)
		{
			((UUIItem)WidgetMiddle).SetAlpha(0f);
		}
		BgWidgetMiddle = GetSprite(26);
		if (BgWidgetMiddle != null)
		{
			((UUIItem)BgWidgetMiddle).SetUIActive(false);
		}
		BlackBgWidget = GetSprite(21);
		if (BlackBgWidget != null)
		{
			((UUIItem)BlackBgWidget).SetAlpha(0f);
		}
		IsVisible = true;
	}

	private void ShowBlackBg(bool isShow, bool useAnim = true)
	{
		if (isShow == IsShowBlackBg)
		{
			return;
		}
		IsShowBlackBg = isShow;
		if (isShow)
		{
			((UUIItem)GetSprite(9)).SetUIActive(true);
			if (useAnim)
			{
				PlaySequence("PlotStart");
			}
		}
		else if (useAnim)
		{
			PlaySequence("PlotClose");
		}
		else
		{
			((UUIItem)GetSprite(9)).SetUIActive(false);
		}
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UpdateAutoSelectText();
		if (PlotModel.Instance.PlotConfig.SubtitleLevel == EPlotLevel.LevelC && PlotModel.Instance.IsUseNewLevelBStyle())
		{
			UUIItem item = GetItem(45);
			if (item != null)
			{
				item.SetAnchorOffsetY(GetPnlLayout02OffsetY(now));
			}
		}
	}

	private static float GetPnlLayout02OffsetY(EInputControllerMainType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)type == 2)
		{
			return -60f;
		}
		if ((int)type == 3)
		{
			return 0f;
		}
		return -80f;
	}

	private void UpdatePnlLayout02Offset()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		EPlotLevel? subtitleLevel = PlotModel.Instance.PlotConfig.SubtitleLevel;
		UUIItem item = GetItem(45);
		if (subtitleLevel == EPlotLevel.LevelC && PlotModel.Instance.IsUseNewLevelBStyle())
		{
			if (item != null)
			{
				item.SetAnchorOffsetY(GetPnlLayout02OffsetY(Info.Instance.InputControllerMainType));
			}
		}
		else if (item != null)
		{
			item.SetAnchorOffsetY(0f);
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__69))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__70))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshButtonsByPlotConfig();
		RestorePlotButtonsVisibility();
		UpdatePlotTextOffset();
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: true);
		SkipComp?.EnableSkipButton(FlowController.Instance.IsSkipEnabled());
	}

	private void InitButtonsVisibilityByImmersiveMode()
	{
		if (InputManager.Instance.IsImmersiveMouseModeEnabled())
		{
			ImmersiveInputWakeState = InputManager.Instance.IsShowMouseCursor();
			UpdatePlotButtonsVisibility(ImmersiveInputWakeState);
		}
	}

	protected override void OnBeforeHide()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: false);
		PlotModel.Instance.OptionEnable = true;
		IsAlreadyHavePhoto = false;
		FadeTimePhoto = 0f;
		FadeTimeBlackScreen = 0f;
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
		GetItem(32).SetUIActive(false);
		UniTaskExtensions.Forget(CloseChildView());
		ClearPendingImmersiveSleep();
	}

	protected override void OnBeforeDestroy()
	{
		CommonLogic.Clear();
		ClearPendingImmersiveSleep();
		RemoveScreenEffectPlotRoot();
		InteractController = null;
		PlotFadeShowPromise = null;
		PlotFadeHidePromise = null;
		SkipComp?.OnClear();
		SkipComp = null;
		ReviewComp?.OnClear();
		ReviewComp = null;
	}

	protected override void OnAddEventListener()
	{
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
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
		EventSystem.Instance.Add<ShowTalk>(EEventName.PlotStartShowTalk, OnShowTalkStart);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerPlotForward, OnNavigationTriggerPlotForward);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerPlotRight, OnNavigationTriggerPlotRight);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerPlotZoom, OnNavigationTriggerPlotZoom);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<ETermExplanationViewType>(EEventName.OnTermExplanationViewOpening, OnTermExplanationViewOpen);
		EventSystem.Instance.Add(EEventName.OnTermExplanationViewClosed, (Action)OnTermExplanationViewClose);
		EventSystem.Instance.Add<EInputControllerMainType, bool>(EEventName.OnImmersiveInputStateChange, OnImmersiveInputStateChange);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnSizeChanged);
		EventSystem.Instance.Add<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnMovieModeAspectOffsetChanged);
		EventSystem.Instance.Add<bool, IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetApply, OnMovieModeAspectOffsetChanged);
		InputDistributeController.Instance.BindTouch(0, OnTouchPlotVisible);
		SkipComp.AddEventListener();
		EventSystem.Instance.Add<bool>(EEventName.EnableSkipPlot, OnEnableSkipPlotRestoreTween);
		UActorComponent componentByClass = ((UActorComponent)((ULGUIBehaviour)GetButton(1)).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		if (val != null)
		{
			val.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
			val.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
			val.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
			val.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnBtnSubtitleSkipClick);
			val.OnPointerScrollCallBack.Bind(OnPointerScrollCallBack);
		}
		UUIItem item = GetItem(3);
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(5), ETermExplanationViewType.Center, ETermExplanationReportType.Plot, ETermExplanationViewAttachDirection.Up, item);
	}

	protected override void OnRemoveEventListener()
	{
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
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
		EventSystem.Instance.Remove<ShowTalk>(EEventName.PlotStartShowTalk, OnShowTalkStart);
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerPlotForward, OnNavigationTriggerPlotForward);
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerPlotRight, OnNavigationTriggerPlotRight);
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerPlotZoom, OnNavigationTriggerPlotZoom);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove<ETermExplanationViewType>(EEventName.OnTermExplanationViewOpening, OnTermExplanationViewOpen);
		EventSystem.Instance.Remove(EEventName.OnTermExplanationViewClosed, (Action)OnTermExplanationViewClose);
		EventSystem.Instance.Remove<EInputControllerMainType, bool>(EEventName.OnImmersiveInputStateChange, OnImmersiveInputStateChange);
		EventSystem.Instance.Remove<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnSizeChanged);
		EventSystem.Instance.Remove<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnMovieModeAspectOffsetChanged);
		EventSystem.Instance.Remove<bool, IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetApply, OnMovieModeAspectOffsetChanged);
		SkipComp?.RemoveEventListener();
		EventSystem.Instance.Remove<bool>(EEventName.EnableSkipPlot, OnEnableSkipPlotRestoreTween);
		InputDistributeController.Instance.UnBindTouch(0, OnTouchPlotVisible);
		UActorComponent componentByClass = ((UActorComponent)((ULGUIBehaviour)GetButton(1)).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		if (val != null)
		{
			((FScriptDelegate)val.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)val.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)val.OnPointerScrollCallBack).Unbind();
		}
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(5));
	}

	private void OnSizeChanged()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		GetRootItem().GetRenderCanvas().bPostTickUpdate = true;
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (((UnrealObject)GetRootItem()).IsValid())
			{
				GetRootItem().GetRenderCanvas().bPostTickUpdate = false;
			}
		}), (Stat)null, (string)null);
	}

	private void OnTermExplanationViewOpen(ETermExplanationViewType _)
	{
		MuteAutoPlay(isMute: true);
	}

	private void OnTermExplanationViewClose()
	{
		MuteAutoPlay(isMute: false);
	}

	private void OnImmersiveInputStateChange(EInputControllerMainType inputMainType, bool isWake)
	{
		if (InputManager.Instance.IsImmersiveMouseModeEnabled())
		{
			if (isWake)
			{
				ClearPendingImmersiveSleep();
			}
			else if (!IsVisible)
			{
				PendingImmersiveSleep = true;
				return;
			}
			if ((isWake || PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual) && ImmersiveInputWakeState != isWake)
			{
				ApplyImmersiveInputWakeState(isWake);
			}
		}
	}

	private void ApplyImmersiveInputWakeState(bool isWake)
	{
		ImmersiveInputWakeState = isWake;
		if (SkipComp != null)
		{
			SkipComp.UpdateImmersiveInputWakeState(ImmersiveInputWakeState);
		}
		if (ReviewComp != null)
		{
			ReviewComp.UpdateImmersiveInputWakeState(ImmersiveInputWakeState);
		}
		UpdatePlotButtonsVisibility(ImmersiveInputWakeState);
		CommonLogic?.OnImmersiveInputStateChange();
	}

	private void TrySchedulePendingImmersiveSleep()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		if (!PendingImmersiveSleep)
		{
			return;
		}
		PendingImmersiveSleep = false;
		if (PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual)
		{
			if (PendingImmersiveSleepTimerId != null && TimerSystem.Instance.Has(PendingImmersiveSleepTimerId))
			{
				TimerSystem.Instance.Remove(PendingImmersiveSleepTimerId);
			}
			PendingImmersiveSleepTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				PendingImmersiveSleepTimerId = null;
				ApplyImmersiveInputWakeState(isWake: false);
			}), 3000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void ClearPendingImmersiveSleep()
	{
		PendingImmersiveSleep = false;
		if (PendingImmersiveSleepTimerId != null && TimerSystem.Instance.Has(PendingImmersiveSleepTimerId))
		{
			TimerSystem.Instance.Remove(PendingImmersiveSleepTimerId);
		}
		PendingImmersiveSleepTimerId = null;
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			list.Add((ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null));
		}
		if (TweenAnimMap == null)
		{
			TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();
		}
		TweenAnimMap.Add(componentType, list);
	}

	private void PlayTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	public void StopTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}

	private void UpdatePlotButtonsVisibility(bool visible)
	{
		bool canPause = PlotModel.Instance.PlotConfig.CanPause;
		if (visible & canPause)
		{
			MainButtonsTweenShown = true;
			StopTweenAnim(41);
			StopTweenAnim(52);
			PlayTweenAnim(40);
			PlayTweenAnim(51);
		}
		else
		{
			MainButtonsTweenShown = false;
			StopTweenAnim(40);
			StopTweenAnim(51);
			PlayTweenAnim(41);
			PlayTweenAnim(52);
		}
		if (SkipComp != null)
		{
			bool flag = SkipComp.IsSkipButtonEnabled();
			if (visible & flag)
			{
				SkipTweenShown = true;
				StopTweenAnim(37);
				PlayTweenAnim(36);
			}
			else
			{
				SkipTweenShown = false;
				StopTweenAnim(36);
				PlayTweenAnim(37);
			}
		}
		if (ReviewComp != null)
		{
			bool flag2 = ReviewComp.IsReviewButtonEnabled();
			if (visible & flag2)
			{
				ReviewTweenShown = true;
				StopTweenAnim(39);
				PlayTweenAnim(38);
			}
			else
			{
				ReviewTweenShown = false;
				StopTweenAnim(38);
				PlayTweenAnim(39);
			}
		}
	}

	private void RestorePlotButtonsVisibility()
	{
		if (ImmersiveInputWakeState)
		{
			if (PlotModel.Instance.PlotConfig.CanPause && MainButtonsTweenShown == false)
			{
				MainButtonsTweenShown = true;
				StopTweenAnim(41);
				StopTweenAnim(52);
				PlayTweenAnim(40);
				PlayTweenAnim(51);
			}
			PlotSkipComponent? skipComp = SkipComp;
			if (skipComp != null && skipComp.IsSkipButtonEnabled() && SkipTweenShown == false)
			{
				SkipTweenShown = true;
				StopTweenAnim(37);
				PlayTweenAnim(36);
			}
			PlotReviewComponent? reviewComp = ReviewComp;
			if (reviewComp != null && reviewComp.IsReviewButtonEnabled() && ReviewTweenShown == false)
			{
				ReviewTweenShown = true;
				StopTweenAnim(39);
				PlayTweenAnim(38);
			}
		}
	}

	private void OnEnableSkipPlotRestoreTween(bool _)
	{
		RestorePlotButtonsVisibility();
	}

	private void MuteAutoPlay(bool isMute)
	{
		if (isMute)
		{
			CommonLogic.MuteTimeLimitedOption = true;
			PlotModel.Instance.PlotConfig.AutoPlayState = EAutoPlayState.Manual;
			TimerHandle? delayId = DelayId;
			if (delayId != null)
			{
				delayId.Pause();
			}
			TimerHandle? audioEndDelayId = AudioEndDelayId;
			if (audioEndDelayId != null)
			{
				audioEndDelayId.Pause();
			}
			UpdateAutoPlayButton();
			CommonLogic.OnAutoPlayStateChanged();
			return;
		}
		CommonLogic.MuteTimeLimitedOption = false;
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		plotConfig.AutoPlayState = plotConfig.AutoPlayStateCache;
		UpdateAutoPlayButton();
		CommonLogic.OnAutoPlayStateChanged();
		if (TimerSystem.Instance.Has(DelayId) && DelayId.IsPause())
		{
			TimerHandle? delayId2 = DelayId;
			if (delayId2 != null)
			{
				delayId2.Resume();
			}
		}
		if (TimerSystem.GameplayTimeInstance.Has(AudioEndDelayId) && AudioEndDelayId.IsPause())
		{
			TimerHandle? audioEndDelayId2 = AudioEndDelayId;
			if (audioEndDelayId2 != null)
			{
				audioEndDelayId2.Resume();
			}
		}
		if (plotConfig.AutoPlayState != EAutoPlayState.Manual && IsSubtitleFinishDelay)
		{
			TryAutoPlayNextTalk();
		}
	}

	private void OnShowTalkStart(ShowTalk inShowTalk)
	{
		SkipComp?.AddSummary(inShowTalk.TalkOutline);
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
		if (value != 0f)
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

	private void OnSkip()
	{
		MuteAutoPlay(isMute: false);
		ShowUiExceptPhoto();
		FlowController.Instance.BackgroundFlow("UI点击跳过(PlotView)", useFade: true, isServerEnd: false, stopAtNoSkipSetPlotMode: true);
	}

	private void UpdateByPlotConfig()
	{
		SkipComp.EnableSkipButton(enable: false);
		ClearOptions();
		RefreshButtonsByPlotConfig();
		IsShowBlackBg = true;
		((UUIItem)GetSprite(9)).SetUIActive(IsShowBlackBg);
		RestorePlotButtonsVisibility();
		UpdatePlotTextOffset();
	}

	private void RefreshButtonsByPlotConfig()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		bool canPause = PlotModel.Instance.PlotConfig.CanPause;
		UUIItem val = ((ULGUIBehaviour)GetButton(0)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(canPause);
		}
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(canPause);
		ReviewComp.EnableReviewButton(canPause);
		UUIItem val2 = ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get();
		if (val2 != null)
		{
			val2.SetUIActive(true);
		}
		UpdateAutoPlayButton();
	}

	private void UpdateSeqSubtitle(ITalkItem inPlotSubtitleInfo)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		RemoveDelayTimer();
		RemoveAudioEndDelayTimer();
		IsSubtitleFinishDelay = false;
		IsAudioFinishDelay = false;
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
			flag = ((ITalkItemSystemOption)((val is ITalkItemSystemOption) ? val : null)).OptionConfig.KeepPreTalkItem == true;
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
		UpdatePnlLayout02Offset();
		CommonLogic.ShowOptions();
	}

	private void ClearOptions()
	{
		CommonLogic.ClearOptions();
	}

	private void HideUiExceptPhoto()
	{
		UUIItem? item = GetItem(29);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(30);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void ShowUiExceptPhoto()
	{
		UUIItem? item = GetItem(29);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(30);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
	}

	private void UpdateAutoPlayButton()
	{
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(plotConfig.AutoPlayState == EAutoPlayState.Manual);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(plotConfig.AutoPlayState == EAutoPlayState.SemiAuto);
		}
		UUIItem? item3 = GetItem(16);
		if (item3 != null)
		{
			item3.SetUIActive(plotConfig.AutoPlayState == EAutoPlayState.Auto);
		}
		UpdateAutoSelectText();
	}

	private void UpdateAutoSelectText()
	{
		UUIText text = GetText(50);
		if (text != null)
		{
			PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
			bool flag = Info.Instance.IsInGamepad() && plotConfig.CanPause;
			((UUIItem)text).SetUIActive(flag);
			if (flag)
			{
				string autoSelectTextKey = GetAutoSelectTextKey(plotConfig.AutoPlayState);
				text.SetText(ConfigMultiTextLang.GetLocalTextNew(autoSelectTextKey, (string)null) ?? autoSelectTextKey, true);
			}
		}
	}

	private string GetAutoSelectTextKey(EAutoPlayState autoPlayState)
	{
		return autoPlayState switch
		{
			EAutoPlayState.Manual => "HotKeyText_HalfAutoPlot_Name", 
			EAutoPlayState.SemiAuto => "HotKeyText_AutoPlot_Name", 
			EAutoPlayState.Auto => "HotKeyText_CancelAutoPlot_Name", 
			_ => "HotKeyText_HalfAutoPlot_Name", 
		};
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
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected Obj, but got Unknown
		ClearOptions();
		EPlotLevel? subtitleLevel = PlotModel.Instance.PlotConfig.SubtitleLevel;
		UUIItem item = GetItem(45);
		UUIScrollViewComponent? scrollView = GetScrollView(27);
		object obj;
		if (scrollView == null)
		{
			obj = null;
		}
		else
		{
			UUIItem rootComponent = ((ULGUIBehaviour)scrollView).GetRootComponent();
			if (rootComponent == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)rootComponent).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass())) : null);
			}
		}
		UUISizeControlByOther val = (UUISizeControlByOther)((obj is UUISizeControlByOther) ? obj : null);
		if (subtitleLevel == EPlotLevel.LevelC && PlotModel.Instance.IsUseNewLevelBStyle())
		{
			ShowBlackBg(isShow: false, useAnim: false);
			GetItem(3).SetAlpha(1f);
			if (val != null)
			{
				val.MinHeight = 60;
			}
			if (item != null)
			{
				item.SetAnchorOffsetY(GetPnlLayout02OffsetY(Info.Instance.InputControllerMainType));
			}
		}
		else
		{
			ShowBlackBg(isShow: true);
			if (val != null)
			{
				val.MinHeight = 174;
			}
			if (item != null)
			{
				item.SetAnchorOffsetY(0f);
			}
		}
		UpdatePlotTextOffset();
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
			num = PlotModel.Instance.PlotGlobalConfig.JumpWaitTime;
			currentContent.WaitTime = num.Value;
		}
		if ((double?)num < PlotModel.Instance.PlotTemplate.MinWaitingTime)
		{
			num = (float)PlotModel.Instance.PlotTemplate.MinWaitingTime;
			currentContent.WaitTime = num.Value;
		}
		num = (float)TimeUtil.Instance.SetTimeMillisecond(num.Value);
		if (num < 20f)
		{
			SkipSubtitleTipItemActive(value: true);
			ShowWaitingPoint(enable: false);
			CanJumpToNextTalk = true;
			return;
		}
		SkipSubtitleTipItemActive(value: false);
		ShowWaitingPoint(enable: true);
		WaitingSkipTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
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
				DelayHandleSubtitleActions();
			}
			SkipSubtitleTipItemActive(value: true);
		}), num.Value, (Stat)null, (string)null, true, 1f);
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
			else
			{
				DelayHandleSubtitleActions();
			}
		}
	}

	private void DelayHandleSubtitleActions()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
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
		num *= 1000f;
		TimerHandle delayId = null;
		delayId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (DelayId == delayId)
			{
				DelayId = null;
			}
			IsSubtitleFinishDelay = true;
			TryAutoPlayNextTalk();
		}), Math.Max(CommonLogic.PlayDelayTime.GetValueOrDefault(), num), (Stat)null, (string)null, true, 1f);
		DelayId = delayId;
	}

	private void HandlePlotAudioEnd(float tailTime)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		RemoveAudioEndDelayTimer();
		if (tailTime <= 20f)
		{
			IsAudioFinishDelay = true;
			TryAutoPlayNextTalk();
			return;
		}
		AudioEndDelayId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			AudioEndDelayId = null;
			IsAudioFinishDelay = true;
			TryAutoPlayNextTalk();
		}), tailTime, (Stat)null, (string)null, true, 1f);
	}

	private void TryAutoPlayNextTalk()
	{
		if (IsSubtitleFinishDelay && IsAudioFinishDelay && PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual)
		{
			SkipSubtitleTipItemActive(value: false);
			HandleSubtitleActions();
		}
	}

	private void HandleSubtitleActions()
	{
		CanJumpToNextTalk = false;
		IsSubtitleFinishDelay = false;
		IsAudioFinishDelay = false;
		RemoveDelayTimer();
		RemoveAudioEndDelayTimer();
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
		if (PreTalkIndex < PreTalkItems.Count)
		{
			CommonLogic.ClearPlotContent();
			ITalkItem val = PreTalkItems[PreTalkIndex];
			CommonLogic.PlaySubtitle(val);
			PlaySubtitle(val);
		}
		else if (PreTalkIndex == PreTalkItems.Count)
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

	protected void OnBtnAutoClick()
	{
		EAutoPlayState eAutoPlayState = EAutoPlayState.Manual;
		switch (PlotModel.Instance.PlotConfig.AutoPlayState)
		{
		case EAutoPlayState.Manual:
			eAutoPlayState = EAutoPlayState.SemiAuto;
			break;
		case EAutoPlayState.SemiAuto:
			eAutoPlayState = EAutoPlayState.Auto;
			break;
		case EAutoPlayState.Auto:
			eAutoPlayState = EAutoPlayState.Manual;
			break;
		}
		PlotModel.Instance.PlotConfig.AutoPlayState = eAutoPlayState;
		PlotModel.Instance.PlotConfig.AutoPlayStateCache = eAutoPlayState;
		if (eAutoPlayState != EAutoPlayState.Manual && IsSubtitleFinishDelay)
		{
			TryAutoPlayNextTalk();
		}
		CommonLogic.OnAutoPlayStateChanged();
		UpdateAutoPlayButton();
	}

	private void OnSkipPop()
	{
		MuteAutoPlay(isMute: true);
		HideUiExceptPhoto();
	}

	private void OnSkipCancel()
	{
		MuteAutoPlay(isMute: false);
		ShowUiExceptPhoto();
	}

	private void OnBtnHideClick()
	{
		HideUiExceptPhoto();
		IsVisible = false;
		MuteAutoPlay(isMute: true);
	}

	private void OnBtnReviewClick()
	{
		if (FlowController.Instance.OpenPlotReviewView())
		{
			HideUiExceptPhoto();
			MuteAutoPlay(isMute: true);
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
			MuteAutoPlay(isMute: false);
			RestorePlotButtonsVisibility();
		}
	}

	private void SkipSubtitleTipItemActive(bool value)
	{
		PlotModel.Instance.CanClick = value;
		bool flag = PlotModel.Instance.IsNewSubtitleStyleActive();
		UUIItem? skipSubtitleTipItem = SkipSubtitleTipItem;
		if (skipSubtitleTipItem != null)
		{
			skipSubtitleTipItem.SetUIActive(value && !flag);
		}
		UUIItem? skipSubtitleTipItemNew = SkipSubtitleTipItemNew;
		if (skipSubtitleTipItemNew != null)
		{
			skipSubtitleTipItemNew.SetUIActive(value & flag);
		}
		EventSystem.Instance.Emit(EEventName.NavigationRefreshPlotNextPage, value);
	}

	private void ShowWaitingPoint(bool enable)
	{
		bool uIActive = enable && !PlotModel.Instance.IsNewSubtitleStyleActive();
		GetItem(20).SetUIActive(uIActive);
	}

	private void OnMovieModeAspectOffsetChanged(IMovieModeAspectOffset _)
	{
		UpdatePlotTextOffset();
	}

	private void OnMovieModeAspectOffsetChanged(bool _, IMovieModeAspectOffset? __)
	{
		UpdatePlotTextOffset();
	}

	private void UpdatePlotTextOffset()
	{
		UUIItem item = GetItem(3);
		if (item != null)
		{
			bool flag = PlotModel.Instance.IsNewSubtitleStyleActive() && MovieModeController.Instance.IsHorizontalBlackBarsVisible();
			item.SetAnchorOffsetY(PlotTextInitialAnchorY + (flag ? (-28f) : 0f));
		}
	}

	private void RemoveDelayTimer()
	{
		if (TimerSystem.Instance.Has(DelayId))
		{
			TimerSystem.Instance.Remove(DelayId);
		}
		DelayId = null;
	}

	private void RemoveAudioEndDelayTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(AudioEndDelayId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AudioEndDelayId);
		}
		AudioEndDelayId = null;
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

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		if (bPress && !IsVisible)
		{
			IsVisible = true;
			ShowUiExceptPhoto();
			MuteAutoPlay(isMute: false);
			TrySchedulePendingImmersiveSleep();
		}
	}

	private void OnTouchPlotVisible(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin && !IsVisible)
		{
			IsVisible = true;
			ShowUiExceptPhoto();
			TrySchedulePendingImmersiveSleep();
		}
	}

	private void OnPlotViewBgFadePhoto(bool isFadeIn, bool isFull, string? path, Action? callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DoOnPlotViewBgFadePhoto(isFadeIn, isFull, path, callback);
	}

	[AsyncStateMachine(typeof(_003CDoOnPlotViewBgFadePhoto_003Ed__144))]
	private UniTask DoOnPlotViewBgFadePhoto(bool isFadeIn, bool isFull, string? path, Action? callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CDoOnPlotViewBgFadePhoto_003Ed__144 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFadeIn = isFadeIn;
		obj.isFull = isFull;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoOnPlotViewBgFadePhoto_003Ed__144>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPlotViewBgFadeBlackScreen(bool isFadeIn, Action? callback)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		DoOnPlotViewBgFadeBlackScreen(isFadeIn, callback);
	}

	[AsyncStateMachine(typeof(_003CDoOnPlotViewBgFadeBlackScreen_003Ed__146))]
	private UniTask DoOnPlotViewBgFadeBlackScreen(bool isFadeIn, Action? callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDoOnPlotViewBgFadeBlackScreen_003Ed__146 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFadeIn = isFadeIn;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoOnPlotViewBgFadeBlackScreen_003Ed__146>(ref obj);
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
		RemoveAudioEndDelayTimer();
		ClearOptions();
		GetItem(3).SetUIActive(false);
		((UUIItem)GetText(4)).SetUIActive(false);
		((UUIItem)GetText(17)).SetUIActive(false);
		GetItem(11).SetUIActive(false);
	}

	public void AddScreenEffectPlotRoot()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		AUIContainerActor ScreenEffectPlotRoot = null;
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		if (((UnrealObject)instance).IsValid())
		{
			instance.GetScreenEffectPlotRoot(ref ScreenEffectPlotRoot);
			this.ScreenEffectPlotRoot = ScreenEffectPlotRoot;
			UUIItem item = GetItem(13);
			AUIContainerActor? screenEffectPlotRoot = this.ScreenEffectPlotRoot;
			if (screenEffectPlotRoot != null && ((UnrealObject)screenEffectPlotRoot).IsValid())
			{
				((AActor)this.ScreenEffectPlotRoot).K2_AttachRootComponentTo((USceneComponent)(object)item, default(FName), (EAttachLocation)0, true);
			}
		}
	}

	public void RemoveScreenEffectPlotRoot()
	{
		AUIContainerActor? screenEffectPlotRoot = ScreenEffectPlotRoot;
		if (screenEffectPlotRoot != null && ((UnrealObject)screenEffectPlotRoot).IsValid())
		{
			((AActor)ScreenEffectPlotRoot).K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
		}
		ScreenEffectPlotRoot = null;
	}

	private void AddTickPhoto()
	{
		TickPhotoFade = true;
	}

	private void RemoveTickPhoto()
	{
		TickPhotoFade = false;
	}

	private float GetCurrentPercentPhoto()
	{
		float rangePct = MathUtils.Instance.GetRangePct(0f, 1000f, FadeTimePhoto);
		if (IsAlreadyHavePhoto && IsFadeInPhoto)
		{
			((UUIItem)BgWidgetFront).SetAlpha(rangePct);
		}
		else
		{
			if (!IsFadeInPhoto && ((UUIItem)BgWidget).GetAlpha() <= 0f)
			{
				return 0f;
			}
			((UUIItem)BgWidget).SetAlpha(rangePct);
		}
		return rangePct;
	}

	private float GetCurrentPercentPhotoMiddle()
	{
		float rangePct = MathUtils.Instance.GetRangePct(0f, 1000f, FadeTimePhoto);
		if (!IsFadeInPhoto && ((UUIItem)WidgetMiddle).GetAlpha() <= 0f)
		{
			return 0f;
		}
		((UUIItem)WidgetMiddle).SetAlpha(rangePct);
		return rangePct;
	}

	private void OnFadeTickPhoto(float deltaTime)
	{
		if (FadeTimePhoto < 0f)
		{
			FadeTimePhoto = 0f;
		}
		if (FadeTimePhoto > 1000f)
		{
			FadeTimePhoto = 1000f;
		}
		if (IsFadeInPhoto)
		{
			FadeTimePhoto += deltaTime;
			if (IsFullPhoto == true)
			{
				if (GetCurrentPercentPhoto() > 1f)
				{
					RemoveTickPhoto();
					OnCloseEventPhoto();
				}
			}
			else if (GetCurrentPercentPhotoMiddle() > 1f)
			{
				RemoveTickPhoto();
				OnCloseEventPhoto();
			}
			return;
		}
		FadeTimePhoto -= deltaTime;
		if (IsFullPhoto == true)
		{
			if (GetCurrentPercentPhoto() <= 0f)
			{
				RemoveTickPhoto();
				OnCloseEventPhoto();
			}
		}
		else if (GetCurrentPercentPhotoMiddle() <= 0f)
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
					CustomPromise<bool>? plotFadeHidePromise = PlotFadeHidePromise;
					PlotFadeHidePromise = null;
					plotFadeHidePromise.SetResult(true);
				}
				else
				{
					CustomPromise<bool>? plotFadeHidePromise2 = PlotFadeHidePromise;
					PlotFadeHidePromise = null;
					plotFadeHidePromise2.SetResult(true);
				}
				IsAlreadyHavePhoto = true;
			}
			else if (!IsFadeInPhoto && PlotFadeShowPromise != null)
			{
				Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot图片FadeOut结束", default(ReadOnlySpan<(string, object)>));
				CustomPromise<bool>? plotFadeShowPromise = PlotFadeShowPromise;
				PlotFadeShowPromise = null;
				plotFadeShowPromise.SetResult(true);
				SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", BgWidget);
				IsAlreadyHavePhoto = false;
				PlotController.Instance.ResetViewControl();
			}
		}
		else if (IsFadeInPhoto && PlotFadeHidePromise != null)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot Middle图片FadeIn结束", default(ReadOnlySpan<(string, object)>));
			if (IsAlreadyHavePhoto)
			{
				CustomPromise<bool>? plotFadeHidePromise3 = PlotFadeHidePromise;
				PlotFadeHidePromise = null;
				plotFadeHidePromise3.SetResult(true);
			}
			else
			{
				CustomPromise<bool>? plotFadeHidePromise4 = PlotFadeHidePromise;
				PlotFadeHidePromise = null;
				plotFadeHidePromise4.SetResult(true);
			}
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
			CustomPromise<bool>? plotFadeShowPromise2 = PlotFadeShowPromise;
			PlotFadeShowPromise = null;
			plotFadeShowPromise2.SetResult(true);
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", WidgetMiddle);
			IsAlreadyHavePhoto = false;
			PlotController.Instance.ResetViewControl();
		}
		if (PlotViewPhotoCallback != null)
		{
			PlotViewPhotoCallback(null);
		}
	}

	[AsyncStateMachine(typeof(_003CFadeInBgPhoto_003Ed__157))]
	public UniTask FadeInBgPhoto(string? path = null, Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgPhoto_003Ed__157 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgPhoto_003Ed__157>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgPhoto_003Ed__158))]
	public UniTask FadeOutBgPhoto(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgPhoto_003Ed__158 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgPhoto_003Ed__158>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeInBgPhotoMiddle_003Ed__159))]
	public UniTask FadeInBgPhotoMiddle(string? path = null, Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgPhotoMiddle_003Ed__159 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgPhotoMiddle_003Ed__159>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgPhotoMiddle_003Ed__160))]
	public UniTask FadeOutBgPhotoMiddle(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgPhotoMiddle_003Ed__160 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgPhotoMiddle_003Ed__160>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddTickBlackScreen()
	{
		TickBlackScreenFade = true;
	}

	private void RemoveTickBlackScreen()
	{
		TickBlackScreenFade = false;
	}

	private float GetCurrentPercentBlackScreen()
	{
		float rangePct = MathUtils.Instance.GetRangePct(0f, 1000f, FadeTimeBlackScreen);
		((UUIItem)BlackBgWidget).SetAlpha(rangePct);
		return rangePct;
	}

	private void OnFadeTickBlackScreen(float deltaTime)
	{
		if (FadeTimeBlackScreen < 0f)
		{
			FadeTimeBlackScreen = 0f;
		}
		if (FadeTimeBlackScreen > 1000f)
		{
			FadeTimeBlackScreen = 1000f;
		}
		if (IsFadeInBlackScreen)
		{
			FadeTimeBlackScreen += deltaTime;
			if (GetCurrentPercentBlackScreen() > 1f)
			{
				RemoveTickBlackScreen();
				OnCloseEventBlackScreen();
			}
		}
		else
		{
			FadeTimeBlackScreen -= deltaTime;
			if (GetCurrentPercentBlackScreen() < 0f)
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
			CustomPromise<bool>? plotFadeHidePromise = PlotFadeHidePromise;
			PlotFadeHidePromise = null;
			plotFadeHidePromise.SetResult(true);
		}
		else if (!IsFadeInBlackScreen && PlotFadeShowPromise != null)
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)46, "Plot黑幕FadeOut结束", default(ReadOnlySpan<(string, object)>));
			CustomPromise<bool>? plotFadeShowPromise = PlotFadeShowPromise;
			PlotFadeShowPromise = null;
			plotFadeShowPromise.SetResult(true);
		}
		if (PlotViewBlackScreenCallback != null)
		{
			PlotViewBlackScreenCallback(null);
		}
	}

	[AsyncStateMachine(typeof(_003CFadeInBgBlackScreen_003Ed__166))]
	public UniTask FadeInBgBlackScreen(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgBlackScreen_003Ed__166 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgBlackScreen_003Ed__166>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgBlackScreen_003Ed__167))]
	public UniTask FadeOutBgBlackScreen(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgBlackScreen_003Ed__167 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgBlackScreen_003Ed__167>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenChildView_003Ed__170))]
	public UniTask OpenChildView(int id, bool isLoop)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenChildView_003Ed__170 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.isLoop = isLoop;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenChildView_003Ed__170>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseChildView_003Ed__171))]
	public UniTask CloseChildView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseChildView_003Ed__171 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseChildView_003Ed__171>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
