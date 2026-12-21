using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Sequence.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Plot.Sequence.Assistant;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PlotSubtitleView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), ISimulatePlot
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
		AutuPlaySemiAutoItem,
		AutuPlayAutoItem,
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass207_0
	{
		public Action callback;

		public UniTaskCompletionSource promise;

		internal void _003CSetBackgroundImage_003Eb__0()
		{
			callback?.Invoke();
			promise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseBackgroundUiThis_003Ed__226 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					while (plotSubtitleView.SonUiQueue != null)
					{
						Queue<PlotChildView>? sonUiQueue = plotSubtitleView.SonUiQueue;
						if (sonUiQueue == null || sonUiQueue.Size <= 0)
						{
							break;
						}
						PlotChildView plotChildView = plotSubtitleView.SonUiQueue.Pop();
						if (plotChildView != null)
						{
							list.Add(plotSubtitleView.CloseWhichBackgroundUi(plotChildView));
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseBackgroundUiThis_003Ed__226>(ref val2, ref this);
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
				plotSubtitleView.SonUiInclude = null;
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
	private struct _003CCloseWhichBackgroundUi_003Ed__227 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotChildView sonUi;

		public PlotSubtitleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ca;
				}
				if (sonUi == null)
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:CloseWhichBackgroundUi,但不存在的PlotView子界面", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					plotSubtitleView.DeleteSonViewInMap(sonUi);
					PlotChildView plotChildView = sonUi;
					if (plotChildView == null)
					{
						Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:tempSonUi为空", default(ReadOnlySpan<(string, object)>));
					}
					if (plotChildView != null)
					{
						UniTask val2 = plotChildView.CloseAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseWhichBackgroundUi_003Ed__227>(ref val, ref this);
							return;
						}
						goto IL_00ca;
					}
				}
				goto end_IL_000e;
				IL_00ca:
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
	private struct _003CFadeInBgPhoto_003Ed__215 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

		public Action callback;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PlotSubtitleView plotSubtitleView2 = _003C_003E4__this;
					Action callback = this.callback;
					plotSubtitleView.PlotFadeHidePromise = new CustomPromise<bool>();
					plotSubtitleView.IsFadeInPhoto = true;
					plotSubtitleView.FadeTimePhoto = 0f;
					if (plotSubtitleView.IsAlreadyHavePhoto)
					{
						if (!string.IsNullOrEmpty(path))
						{
							plotSubtitleView.SetTextureByPath(path, plotSubtitleView.BgWidgetFront, null, (bool _) =>
							{
								plotSubtitleView2.PlotViewPhotoCallback = (ITalkItem? val2) =>
								{
									callback?.Invoke();
								};
								plotSubtitleView2.AddTickPhoto();
							});
						}
						else
						{
							plotSubtitleView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", plotSubtitleView.BgWidgetFront, null, (bool _) =>
							{
								plotSubtitleView2.PlotViewPhotoCallback = (ITalkItem? val2) =>
								{
									callback?.Invoke();
								};
								plotSubtitleView2.AddTickPhoto();
							});
						}
					}
					else if (!string.IsNullOrEmpty(path))
					{
						plotSubtitleView.SetTextureByPath(path, plotSubtitleView.BgWidget, null, (bool _) =>
						{
							plotSubtitleView2.PlotViewPhotoCallback = (ITalkItem? val2) =>
							{
								callback?.Invoke();
							};
							plotSubtitleView2.AddTickPhoto();
						});
					}
					else
					{
						plotSubtitleView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", plotSubtitleView.BgWidget, null, (bool _) =>
						{
							plotSubtitleView2.PlotViewPhotoCallback = (ITalkItem? val2) =>
							{
								callback?.Invoke();
							};
							plotSubtitleView2.AddTickPhoto();
						});
					}
					val = plotSubtitleView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgPhoto_003Ed__215>(ref val, ref this);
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
	private struct _003CFadeInBgPhotoMiddle_003Ed__217 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

		public Action callback;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PlotSubtitleView plotSubtitleView2 = _003C_003E4__this;
					Action callback = this.callback;
					plotSubtitleView.PlotFadeHidePromise = new CustomPromise<bool>();
					plotSubtitleView.IsFadeInPhoto = true;
					plotSubtitleView.FadeTimePhoto = 0f;
					if (!string.IsNullOrEmpty(path))
					{
						plotSubtitleView.SetTextureByPath(path, plotSubtitleView.WidgetMiddle, null, (bool _) =>
						{
							UUISprite? bgWidgetMiddle = plotSubtitleView2.BgWidgetMiddle;
							if (bgWidgetMiddle != null)
							{
								((UUIItem)bgWidgetMiddle).SetUIActive(true);
							}
							plotSubtitleView2.PlotViewPhotoCallback = (ITalkItem? val2) =>
							{
								callback?.Invoke();
							};
							plotSubtitleView2.AddTickPhoto();
						});
					}
					else
					{
						Log.Instance.Warn((ELogModule)218, (ELogAuthor)46, "PlotView设置图片,但未找到Path", default(ReadOnlySpan<(string, object)>));
						plotSubtitleView.SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", plotSubtitleView.WidgetMiddle, null, (bool _) =>
						{
							plotSubtitleView2.PlotViewPhotoCallback = (ITalkItem? val2) =>
							{
								callback?.Invoke();
							};
							plotSubtitleView2.AddTickPhoto();
						});
					}
					val = plotSubtitleView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeInBgPhotoMiddle_003Ed__217>(ref val, ref this);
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
	private struct _003CFadeOutBgPhoto_003Ed__216 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public PlotSubtitleView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Action callback = this.callback;
					plotSubtitleView.FadeTimePhoto = 200f;
					plotSubtitleView.PlotViewPhotoCallback = (ITalkItem? _) =>
					{
						callback?.Invoke();
					};
					plotSubtitleView.PlotFadeShowPromise = new CustomPromise<bool>();
					plotSubtitleView.AddTickPhoto();
					val = plotSubtitleView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgPhoto_003Ed__216>(ref val, ref this);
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
	private struct _003CFadeOutBgPhotoMiddle_003Ed__218 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public PlotSubtitleView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					Action callback = this.callback;
					plotSubtitleView.FadeTimePhoto = 200f;
					plotSubtitleView.PlotViewPhotoCallback = (ITalkItem? _) =>
					{
						callback?.Invoke();
					};
					plotSubtitleView.PlotFadeShowPromise = new CustomPromise<bool>();
					plotSubtitleView.AddTickPhoto();
					val = plotSubtitleView.PlotFadeShowPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CFadeOutBgPhotoMiddle_003Ed__218>(ref val, ref this);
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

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
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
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
				UiParam obj = plotSubtitleView.OpenParam as UiParam;
				if (obj == null || obj.DisableAnim != true)
				{
					UniTask val2 = plotSubtitleView.PlaySequenceAsync("Close01", blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__88>(ref val, ref this);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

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
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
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
				UiParam obj = plotSubtitleView.OpenParam as UiParam;
				if (obj == null || obj.DisableAnim != true)
				{
					UniTask val2 = plotSubtitleView.PlaySequenceAsync("Start01", blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__86>(ref val, ref this);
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
	private struct _003COnPlotViewBgFadePhoto_003Ed__208 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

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
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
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
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					plotSubtitleView.ClearOptions();
					plotSubtitleView.IsFadeInPhoto = isFadeIn;
					plotSubtitleView.IsFullPhoto = isFull;
					if (!isFadeIn)
					{
						plotSubtitleView.IsFullPhoto = true;
						val2 = plotSubtitleView.FadeOutBgPhoto();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlotViewBgFadePhoto_003Ed__208>(ref val, ref this);
							return;
						}
						goto IL_00b6;
					}
					if (!isFull)
					{
						val2 = plotSubtitleView.FadeInBgPhotoMiddle(path, callback);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlotViewBgFadePhoto_003Ed__208>(ref val, ref this);
							return;
						}
						goto IL_01a9;
					}
					val2 = plotSubtitleView.FadeInBgPhoto(path, callback);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlotViewBgFadePhoto_003Ed__208>(ref val, ref this);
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
					goto IL_01a9;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0121:
					val.GetResult();
					callback?.Invoke();
					goto end_IL_000e;
					IL_01a9:
					val.GetResult();
					goto end_IL_000e;
					IL_00b6:
					val.GetResult();
					plotSubtitleView.IsFullPhoto = false;
					val2 = plotSubtitleView.FadeOutBgPhotoMiddle();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlotViewBgFadePhoto_003Ed__208>(ref val, ref this);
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
	private struct _003COpenBackgroundUi_003Ed__223 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string uiName;

		public PlotSubtitleView _003C_003E4__this;

		public bool useFullscreenAdaptAnchor;

		public string spineName;

		public bool needLoop;

		private PlotChildView _003CsonView_003E5__2;

		private PlotChildView _003CnewSon_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list;
				List<UniTask> list2;
				switch (num)
				{
				default:
					if (!(uiName == ""))
					{
						UUIItem sonUiParentForBackgroundUi = plotSubtitleView.GetSonUiParentForBackgroundUi(useFullscreenAdaptAnchor);
						_003CsonView_003E5__2 = plotSubtitleView.FindSonViewInMap(uiName);
						if (_003CsonView_003E5__2 == null)
						{
							_003CnewSon_003E5__3 = new PlotChildView();
							plotSubtitleView.SonUiQueue?.Push(_003CnewSon_003E5__3);
							val2 = _003CnewSon_003E5__3.OpenAsync(sonUiParentForBackgroundUi, uiName, spineName, needLoop);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUi_003Ed__223>(ref val, ref this);
								return;
							}
							goto IL_0117;
						}
						plotSubtitleView.SonUiQueue?.Push(_003CsonView_003E5__2);
						val2 = _003CsonView_003E5__2.OpenAsync(sonUiParentForBackgroundUi, uiName, spineName, needLoop, onlyOpen: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUi_003Ed__223>(ref val, ref this);
							return;
						}
						goto IL_026c;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:尝试打开预览图但uiName为空", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ce;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026c;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0320;
					}
					IL_026c:
					val.GetResult();
					plotSubtitleView.SonUiInclude = _003CsonView_003E5__2;
					list = new List<UniTask>();
					while (plotSubtitleView.SonUiQueue != null)
					{
						Queue<PlotChildView>? sonUiQueue = plotSubtitleView.SonUiQueue;
						if (sonUiQueue == null || sonUiQueue.Size <= 1)
						{
							break;
						}
						PlotChildView plotChildView = plotSubtitleView.SonUiQueue.Pop();
						if (plotChildView != null)
						{
							list.Add(plotSubtitleView.CloseWhichBackgroundUi(plotChildView));
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUi_003Ed__223>(ref val, ref this);
						return;
					}
					goto IL_0320;
					IL_01ce:
					val.GetResult();
					_003CnewSon_003E5__3 = null;
					break;
					IL_0117:
					val.GetResult();
					plotSubtitleView.SonUiInclude = _003CnewSon_003E5__3;
					list2 = new List<UniTask>();
					while (plotSubtitleView.SonUiQueue != null)
					{
						Queue<PlotChildView>? sonUiQueue2 = plotSubtitleView.SonUiQueue;
						if (sonUiQueue2 == null || sonUiQueue2.Size <= 1)
						{
							break;
						}
						PlotChildView plotChildView2 = plotSubtitleView.SonUiQueue.Pop();
						if (plotChildView2 != null)
						{
							list2.Add(plotSubtitleView.CloseWhichBackgroundUi(plotChildView2));
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUi_003Ed__223>(ref val, ref this);
						return;
					}
					goto IL_01ce;
					IL_0320:
					val.GetResult();
					break;
				}
				plotSubtitleView.DoSpineQueue();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsonView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsonView_003E5__2 = null;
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
	private struct _003COpenBackgroundUiForSeekSpine_003Ed__224 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string uiName;

		public PlotSubtitleView _003C_003E4__this;

		public bool useFullscreenAdaptAnchor;

		public TArray<SpineThingsInfo> spineArray;

		private PlotChildView _003CsonView_003E5__2;

		private PlotChildView _003CnewSon_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list;
				List<UniTask> list2;
				switch (num)
				{
				default:
					if (!(uiName == ""))
					{
						UUIItem sonUiParentForBackgroundUi = plotSubtitleView.GetSonUiParentForBackgroundUi(useFullscreenAdaptAnchor);
						_003CsonView_003E5__2 = plotSubtitleView.FindSonViewInMap(uiName);
						if (_003CsonView_003E5__2 == null)
						{
							_003CnewSon_003E5__3 = new PlotChildView();
							plotSubtitleView.SonUiQueue?.Push(_003CnewSon_003E5__3);
							val2 = _003CnewSon_003E5__3.OpenAsyncInArray(sonUiParentForBackgroundUi, uiName, spineArray);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUiForSeekSpine_003Ed__224>(ref val, ref this);
								return;
							}
							goto IL_0111;
						}
						plotSubtitleView.SonUiQueue?.Push(_003CsonView_003E5__2);
						val2 = _003CsonView_003E5__2.OpenAsyncInArray(sonUiParentForBackgroundUi, uiName, spineArray, onlyOpen: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUiForSeekSpine_003Ed__224>(ref val, ref this);
							return;
						}
						goto IL_0260;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:尝试打开预览图但uiName为空", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c8;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0260;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0314;
					}
					IL_0260:
					val.GetResult();
					plotSubtitleView.SonUiInclude = _003CsonView_003E5__2;
					list = new List<UniTask>();
					while (plotSubtitleView.SonUiQueue != null)
					{
						Queue<PlotChildView>? sonUiQueue = plotSubtitleView.SonUiQueue;
						if (sonUiQueue == null || sonUiQueue.Size <= 1)
						{
							break;
						}
						PlotChildView plotChildView = plotSubtitleView.SonUiQueue.Pop();
						if (plotChildView != null)
						{
							list.Add(plotSubtitleView.CloseWhichBackgroundUi(plotChildView));
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUiForSeekSpine_003Ed__224>(ref val, ref this);
						return;
					}
					goto IL_0314;
					IL_01c8:
					val.GetResult();
					_003CnewSon_003E5__3 = null;
					break;
					IL_0111:
					val.GetResult();
					plotSubtitleView.SonUiInclude = _003CnewSon_003E5__3;
					list2 = new List<UniTask>();
					while (plotSubtitleView.SonUiQueue != null)
					{
						Queue<PlotChildView>? sonUiQueue2 = plotSubtitleView.SonUiQueue;
						if (sonUiQueue2 == null || sonUiQueue2.Size <= 1)
						{
							break;
						}
						PlotChildView plotChildView2 = plotSubtitleView.SonUiQueue.Pop();
						if (plotChildView2 != null)
						{
							list2.Add(plotSubtitleView.CloseWhichBackgroundUi(plotChildView2));
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenBackgroundUiForSeekSpine_003Ed__224>(ref val, ref this);
						return;
					}
					goto IL_01c8;
					IL_0314:
					val.GetResult();
					break;
				}
				plotSubtitleView.DoSpineQueue();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsonView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsonView_003E5__2 = null;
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
	private struct _003CPlayUiLevelSeq_003Ed__225 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

		public string seqName;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c6;
				}
				if (plotSubtitleView.SonUiInclude == null)
				{
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:不存在的PlotView子界面", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					if (seqName != null)
					{
						val = plotSubtitleView.SonUiInclude.PlayUiLevelSequence(seqName).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUiLevelSeq_003Ed__225>(ref val, ref this);
							return;
						}
						goto IL_00c6;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:名字为空", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_00c6:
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
	private struct _003CPrePreloadOpenBackgroundUi_003Ed__222 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

		public List<string> uiNameArray;

		public bool useFullscreenAdaptAnchor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				}
				if (!plotSubtitleView.HasChildViewPreloaded)
				{
					plotSubtitleView.HasChildViewPreloaded = true;
					if (uiNameArray.Count <= 0)
					{
						Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:Preload数组数量为空", default(ReadOnlySpan<(string, object)>));
					}
					UUIItem sonUiParentForBackgroundUi = plotSubtitleView.GetSonUiParentForBackgroundUi(useFullscreenAdaptAnchor);
					plotSubtitleView.SonUiIncludeMap = new Dictionary<string, PlotChildView>();
					List<UniTask> list = new List<UniTask>();
					List<string>.Enumerator enumerator = uiNameArray.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							PlotChildView plotChildView = new PlotChildView();
							plotSubtitleView.SonUiIncludeMap[current] = plotChildView;
							list.Add(plotChildView.PreOpenAsync(sonUiParentForBackgroundUi, current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrePreloadOpenBackgroundUi_003Ed__222>(ref val, ref this);
						return;
					}
					goto IL_0124;
				}
				goto end_IL_000e;
				IL_0124:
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
	private struct _003CPreloadOpenBackgroundUi_003Ed__221 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

		public TArray<string> uiNameArray;

		public bool useFullscreenAdaptAnchor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0118;
				}
				if (!plotSubtitleView.HasChildViewPreloaded)
				{
					plotSubtitleView.HasChildViewPreloaded = true;
					if (uiNameArray.Num() <= 0)
					{
						Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:Preload数组数量为空", default(ReadOnlySpan<(string, object)>));
					}
					UUIItem sonUiParentForBackgroundUi = plotSubtitleView.GetSonUiParentForBackgroundUi(useFullscreenAdaptAnchor);
					plotSubtitleView.SonUiIncludeMap = new Dictionary<string, PlotChildView>();
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < uiNameArray.Num(); i++)
					{
						string text = uiNameArray.Get(i);
						PlotChildView plotChildView = new PlotChildView();
						plotSubtitleView.SonUiIncludeMap[text] = plotChildView;
						list.Add(plotChildView.PreOpenAsync(sonUiParentForBackgroundUi, text));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadOpenBackgroundUi_003Ed__221>(ref val, ref this);
						return;
					}
					goto IL_0118;
				}
				goto end_IL_000e;
				IL_0118:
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
	private struct _003CRemovePhotoAtOnce_003Ed__219 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotSubtitleView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				plotSubtitleView.RemoveTickPhoto();
				plotSubtitleView.FadeTimePhoto = 0f;
				plotSubtitleView.OnFadeTickPhoto(0f);
				plotSubtitleView.PlotViewPhotoCallback = null;
				if (plotSubtitleView.PlotFadeHidePromise != null)
				{
					val = plotSubtitleView.PlotFadeHidePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRemovePhotoAtOnce_003Ed__219>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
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
	private struct _003CSetBackgroundImage_003Ed__207 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action callback;

		public ITalkBackground backgroundConfig;

		public PlotSubtitleView _003C_003E4__this;

		private _003C_003Ec__DisplayClass207_0 _003C_003E8__1;

		private ITalkBackground _003Cconfig_003E5__2;

		private Action _003CsetResult_003E5__3;

		private Awaiter _003C_003Eu__1;

		private ITalkBackgroundImage _003Cimage_003E5__4;

		private ITalkBackgroundIcon _003Cicon_003E5__5;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0497: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0525: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0532: Unknown result type (might be due to invalid IL or missing references)
			//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_05af: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Expected Obj, but got Unknown
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Expected I4, but got Unknown
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_057c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0592: Unknown result type (might be due to invalid IL or missing references)
			//IL_0594: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotSubtitleView plotSubtitleView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				ITalkBackgroundImage val3;
				ITalkBackground val4;
				ITalkBackgroundIcon val5;
				ITalkBackground val6;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass207_0();
					_003C_003E8__1.callback = callback;
					_003Cconfig_003E5__2 = backgroundConfig;
					if (_003Cconfig_003E5__2 == null)
					{
						if (plotSubtitleView.NowBackgroundConfig == (Nullable)0)
						{
							val2 = plotSubtitleView.RemovePhotoAtOnce();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
								return;
							}
							goto IL_00e7;
						}
						goto IL_00ee;
					}
					_003C_003E8__1.promise = new UniTaskCompletionSource();
					_003CsetResult_003E5__3 = () =>
					{
						_003C_003E8__1.callback?.Invoke();
						_003C_003E8__1.promise.TrySetResult();
					};
					plotSubtitleView.NowBackgroundConfig = _003Cconfig_003E5__2.Type;
					ETalkBackgroundType type = _003Cconfig_003E5__2.Type;
					switch ((int)type)
					{
					case 0:
						break;
					case 1:
						goto IL_01e9;
					case 3:
						goto IL_02dd;
					case 2:
						goto IL_03d1;
					default:
						goto IL_054a;
					}
					val2 = plotSubtitleView.OnPlotViewBgFadePhoto(isFadeIn: false, isFull: true, null, _003CsetResult_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
						return;
					}
					goto IL_01dd;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01dd;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0255;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d1;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0349;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c5;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_042c;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04b3;
				case 8:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0541;
				case 9:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0255:
					val.GetResult();
					val3 = _003Cimage_003E5__4;
					val2 = plotSubtitleView.OnPlotViewBgFadePhoto(isFadeIn: true, isFull: true, (val3 != null) ? val3.ImageAsset : null, _003CsetResult_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
						return;
					}
					goto IL_02d1;
					IL_0541:
					val.GetResult();
					goto IL_0555;
					IL_02dd:
					val4 = _003Cconfig_003E5__2;
					_003Cicon_003E5__5 = (ITalkBackgroundIcon)(object)((val4 is ITalkBackgroundIcon) ? val4 : null);
					val2 = plotSubtitleView.RemovePhotoAtOnce();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
						return;
					}
					goto IL_0349;
					IL_00e7:
					val.GetResult();
					goto IL_00ee;
					IL_00ee:
					plotSubtitleView.NowBackgroundConfig = null;
					_003C_003E8__1.callback?.Invoke();
					goto end_IL_000e;
					IL_02d1:
					val.GetResult();
					goto IL_0555;
					IL_0349:
					val.GetResult();
					val5 = _003Cicon_003E5__5;
					val2 = plotSubtitleView.OnPlotViewBgFadePhoto(isFadeIn: true, isFull: false, (val5 != null) ? val5.ImageAsset : null, _003CsetResult_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
						return;
					}
					goto IL_03c5;
					IL_054a:
					_003CsetResult_003E5__3();
					goto IL_0555;
					IL_03d1:
					val2 = plotSubtitleView.RemovePhotoAtOnce();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
						return;
					}
					goto IL_042c;
					IL_0555:
					_003Cimage_003E5__4 = null;
					_003Cicon_003E5__5 = null;
					val2 = _003C_003E8__1.promise.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
						return;
					}
					break;
					IL_042c:
					val.GetResult();
					if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
					{
						val2 = plotSubtitleView.OnPlotViewBgFadePhoto(isFadeIn: true, isFull: true, ((ITalkBackgroundImageByMcGender)_003Cconfig_003E5__2).ImageAssetMale, _003CsetResult_003E5__3);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
							return;
						}
						goto IL_04b3;
					}
					if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female)
					{
						val2 = plotSubtitleView.OnPlotViewBgFadePhoto(isFadeIn: true, isFull: true, ((ITalkBackgroundImageByMcGender)_003Cconfig_003E5__2).ImageAssetFemale, _003CsetResult_003E5__3);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
							return;
						}
						goto IL_0541;
					}
					goto IL_0555;
					IL_03c5:
					val.GetResult();
					goto IL_0555;
					IL_01dd:
					val.GetResult();
					goto IL_0555;
					IL_04b3:
					val.GetResult();
					goto IL_0555;
					IL_01e9:
					val6 = _003Cconfig_003E5__2;
					_003Cimage_003E5__4 = (ITalkBackgroundImage)(object)((val6 is ITalkBackgroundImage) ? val6 : null);
					val2 = plotSubtitleView.RemovePhotoAtOnce();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBackgroundImage_003Ed__207>(ref val, ref this);
						return;
					}
					goto IL_0255;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cconfig_003E5__2 = null;
				_003CsetResult_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cconfig_003E5__2 = null;
			_003CsetResult_003E5__3 = null;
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

	private string? SubtitleKey = "";

	public readonly List<string> OptionKeys = new List<string>();

	public readonly List<int> OsList = new List<int>();

	private string? AudioKey = "";

	private SubtitleInfo? SubtitleInfo;

	private ULGUIPlayTweenComponent? SubtitleAnimation;

	private UUIEffectTextAnimation? SubtitleAnimDataComp;

	private bool IsCurSubtitlePaused;

	private readonly PlayResult NormalPlayEventResult = new PlayResult();

	private readonly PlayResult IndependentPlayEventResult = new PlayResult();

	private double AudioStartTime;

	private float Duration;

	private TimerHandle? AudioDelayTimerId;

	private Nullable AudioConfig;

	private UUIItem? SkipSubtitleTipItem;

	private UUIItem? SkipSubtitleTipItemNew;

	private float PlotTextInitialAnchorY;

	private TimerHandle? WaitingSkipTimerId;

	public int HoverIndex;

	private AUIContainerActor? ScreenEffectPlotRoot;

	private GenericLayout<PlotOptionItem, object?>? OptionLayout;

	private bool IsOptionShow;

	private PlotSkipComponent? SkipComp;

	private PlotReviewComponent? ReviewComp;

	private bool IsVisible = true;

	private bool ImmersiveInputWakeState = true;

	private bool? MainButtonsTweenShown;

	private bool? SkipTweenShown;

	private bool? ReviewTweenShown;

	private bool PendingImmersiveSleep;

	private TimerHandle? PendingImmersiveSleepTimerId;

	private TimerHandle? SizeChangedTimerId;

	private Dictionary<int, List<ULGUIPlayTweenComponent>>? TweenAnimMap;

	private PlotOptionItem? SelectedPlotOptionItem;

	private EPlotLevel? Level;

	private EPlotLevel? SubtitleLevel;

	public List<PlotOption> CurOption = new List<PlotOption>();

	private float FadeTimePhoto;

	private bool IsFadeInPhoto;

	private bool TickPhotoFade;

	private bool IsAlreadyHavePhoto;

	private bool? IsFullPhoto;

	private bool IsBlackBgShow;

	private bool CanShowAutoButtonByPlotConfig = true;

	private bool CanShowHideButtonByPlotConfig = true;

	private bool CanShowReviewButtonByPlotConfig = true;

	private readonly Dictionary<string, bool> DisableInteractSources = new Dictionary<string, bool>();

	private readonly HashSet<string> DisableSkipSources = new HashSet<string>();

	private UUITexture? BgWidget;

	private UUITexture? BgWidgetFront;

	private UUITexture? WidgetMiddle;

	private UUISprite? BgWidgetMiddle;

	private CustomPromise<bool>? PlotFadeShowPromise;

	private CustomPromise<bool>? PlotFadeHidePromise;

	private Action<ITalkItem?>? PlotViewPhotoCallback;

	private Nullable NowBackgroundConfig;

	private UUIItem? SonUi;

	private UUIItem? FullscreenAdaptAnchor;

	public PlotChildView? SonUiInclude;

	private Dictionary<string, PlotChildView>? SonUiIncludeMap;

	private TimerHandle? BlockOptionTimer;

	private Queue<SpineQueueInfo>? SpineQueue;

	private Queue<PlotChildView>? SonUiQueue;

	private UUISliderComponent? OptionLimitBar;

	private UUISliderComponent? AutoSelectTimeBar;

	private readonly PlotAutoSelectOptionComponent AutoSelectOptionComponent = new PlotAutoSelectOptionComponent();

	private readonly PlotAudioDelegate AudioDelegate = new PlotAudioDelegate();

	private TimerHandle? AudioPlayTimer;

	private TimerHandle? DelayAutoPlayTimer;

	private float TextScrollViewPrefabHeight;

	private TimerHandle? ScrollStartTimer;

	public bool HasChildViewPreloaded;

	private bool MuteTimeLimitedOption;

	private float ScrollTotalTime;

	private float CurrentAnimTime;

	private TimerHandle? TextScrollAnimTimer;

	private TimerHandle? DelayTextScrollAnimTimer;

	private IPostAkEventType? LastEndEvent;

	private bool TickIconAlpha;

	private BP_KuroMasterSeqEvent_C? EventObject;

	public PlotOptionItem[]? Options => (OptionLayout?.GetLayoutItemList())?.ToArray();

	public ITalkItem? CurrentSubtitle => SubtitleInfo?.CurrentConfig;

	private void ShowBlackBg(bool isShow, bool useAnim = true)
	{
		if (isShow == IsBlackBgShow)
		{
			return;
		}
		IsBlackBgShow = isShow;
		if (isShow)
		{
			((UUIItem)GetSprite(9)).SetUIActive(true);
			if (useAnim)
			{
				UiViewSequence.StopSequenceByKey("PlotClose");
				PlaySequence("PlotStart");
			}
		}
		else if (useAnim)
		{
			UiViewSequence.StopSequenceByKey("PlotStart");
			PlaySequence("PlotClose");
		}
		else
		{
			((UUIItem)GetSprite(9)).SetUIActive(false);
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
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnSubtitleSkipClick));
		num++;
		span2[num] = (0, new Action(OnBtnAutoClick));
		num++;
		span2[num] = (18, new Action(OnBtnHideClick));
		num++;
		span2[num] = (33, new Action(OnBtnReviewClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		SkipComp = new PlotSkipComponent(GetButton(2), OnSkip, OnSkipPop, null, OnSkipCancel);
		SkipComp.EnableSkipButton(enable: false);
		UUIText? text = GetText(42);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		((ULGUIBehaviour)GetButton(33)).RootUIComp.Get().SetUIActive(false);
		ReviewComp = new PlotReviewComponent(GetButton(33), OnBtnReviewClick);
		ReviewComp.EnableReviewButton(enable: false);
		((UUIItem)GetSprite(21)).SetAlpha(0f);
		SubtitleInfo = new SubtitleInfo();
		UUILayoutBase? layoutBase = GetLayoutBase(7);
		Func<PlotOptionItem> gridProxyCreateFunction = InitOptionItem;
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		OptionLayout = new GenericLayout<PlotOptionItem, object>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		OptionLayout.SetActive(bActive: false);
		UUIItem? item = GetItem(45);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		IsOptionShow = false;
		UActorComponent componentByClass = ((UActorComponent)GetItem(8)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		SubtitleAnimation = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)GetItem(8)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		SubtitleAnimDataComp = (UUIEffectTextAnimation?)(object)((componentByClass2 is UUIEffectTextAnimation) ? componentByClass2 : null);
		GetItem(6).SetUIActive(false);
		GetItem(24).SetUIActive(false);
		OptionLimitBar = GetSlider(34);
		AutoSelectTimeBar = GetSlider(49);
		((ULGUIBehaviour)AutoSelectTimeBar).GetRootComponent().SetUIActive(false);
		AutoSelectOptionComponent.Init(new PlotAutoSelectOptionComponentContext
		{
			OptionLimitBar = OptionLimitBar,
			AutoSelectTimeBar = AutoSelectTimeBar,
			ImportantList = GetItem(44),
			ImportantOptionTipsIcon = GetTexture(47),
			ImportantOptionTipsText = GetText(48),
			GetCurrentContentDelegate = () => CurrentSubtitle,
			GetSelectedOptionDelegate = () => SelectedPlotOptionItem,
			GetOptionItemsDelegate = () => Options,
			GetAudioRemainingTimeDelegate = GetCurrentAudioRemainingTime,
			SelectOptionByIndexDelegate = SelectOptionByIndex,
			SetTextureByPathDelegate = (string path, UUITexture texture) =>
			{
				SetTextureByPath(path, texture);
			},
			RefreshAutoPlayButtonDelegate = () =>
			{
				UpdateAutoPlayButton();
			}
		});
		IsBlackBgShow = false;
		((UUIItem)GetSprite(9)).SetUIActive(false);
		SkipSubtitleTipItem = GetItem(19);
		SkipSubtitleTipItemNew = GetItem(53);
		PlotTextInitialAnchorY = GetItem(3).GetAnchorOffsetY();
		UActorComponent componentByClass3 = ((UActorComponent)((ULGUIBehaviour)GetButton(1)).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		((componentByClass3 is UUIDraggableComponent) ? componentByClass3 : null).SetActive(false, false);
		SkipSubtitleTipItemActive(value: false);
		ShowWaitingPoint(enable: false);
		UpdateByPlotConfig();
		IsCurSubtitlePaused = false;
		AddScreenEffectPlotRoot();
		IsVisible = true;
		AudioDelegate.Init(CallBackDuration);
		UiViewSequence.AddSequenceFinishEvent("ChoiceClose", OptionsLayoutHide);
		UUIScrollViewComponent scrollView = GetScrollView(27);
		if (scrollView != null)
		{
			scrollView.SetCanScroll(false);
		}
		if (scrollView != null)
		{
			scrollView.SetRayCastTargetForScrollView(false);
		}
		float? num;
		if (scrollView == null)
		{
			num = null;
		}
		else
		{
			UUIItem val = ((ULGUIBehaviour)scrollView).RootUIComp.Get();
			num = ((val != null) ? new float?(val.GetHeight()) : ((float?)null));
		}
		TextScrollViewPrefabHeight = num ?? 174f;
		FadeTimePhoto = 0f;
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
		SonUi = GetItem(31);
		FullscreenAdaptAnchor = GetItem(43);
		GetItem(32).SetUIActive(false);
		InitTweenAnim(36);
		InitTweenAnim(37);
		InitTweenAnim(38);
		InitTweenAnim(39);
		InitTweenAnim(40);
		InitTweenAnim(41);
		InitTweenAnim(51);
		InitTweenAnim(52);
		UiParam obj = OpenParam as UiParam;
		if (obj != null && obj.HideAllUi == true)
		{
			OnBtnHideClick();
		}
		SonUiQueue?.Clear();
		SonUiQueue = new Queue<PlotChildView>(4);
		SpineQueue?.Clear();
		SpineQueue = new Queue<SpineQueueInfo>(4);
	}

	private void OptionsLayoutHide(string _)
	{
		if (!IsOptionShow)
		{
			OptionLayout.SetActive(bActive: false);
			UUIItem? item = GetItem(45);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			((ULGUIBehaviour)OptionLimitBar).GetRootComponent().SetUIActive(false);
			((ULGUIBehaviour)AutoSelectTimeBar).GetRootComponent().SetUIActive(false);
		}
	}

	protected void ResetSubtitle()
	{
		UUIScrollViewComponent? scrollView = GetScrollView(27);
		if (scrollView != null)
		{
			scrollView.SetScrollProgress(0f);
		}
		TimerHandle? scrollStartTimer = ScrollStartTimer;
		if (scrollStartTimer != null)
		{
			scrollStartTimer.Remove();
		}
		ScrollStartTimer = null;
		RemoveTextAnimTimer();
		GetText(4).SetText("", true);
		((UUIItem)GetText(4)).SetUIActive(false);
		GetText(17).SetText("", true);
		((UUIItem)GetText(17)).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		GetText(5).SetText("", true);
		GetText(12).SetText("", true);
		((UUIItem)GetText(5)).SetUIActive(false);
		((UUIItem)GetText(12)).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		RefreshButtonsByPlotConfig();
		if (DisableInteractSources.Count > 0)
		{
			ApplyInteractPlotState();
		}
		RestorePlotButtonsVisibility();
		UpdatePlotTextOffset();
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: true);
		SkipComp?.EnableSkipButton(FlowController.Instance.IsSkipEnabled());
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__86))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__86 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__86>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: false);
		TimerHandle? blockOptionTimer = BlockOptionTimer;
		if (blockOptionTimer != null)
		{
			blockOptionTimer.Remove();
		}
		BlockOptionTimer = null;
		GetItem(32).SetUIActive(false);
		AutoSelectOptionComponent.Clear();
		ClearPendingImmersiveSleep();
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__88))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__88 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__88>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		PlotModel.Instance.OptionEnable = true;
		ClearPendingImmersiveSleep();
		ClearSizeChangedTimer();
		AudioDelegate.Clear();
		SkipComp?.OnClear();
		SkipComp = null;
		ReviewComp?.OnClear();
		ReviewComp = null;
		PlotFadeShowPromise = null;
		PlotFadeHidePromise = null;
		SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", BgWidget);
		SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", BgWidgetFront);
		SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", WidgetMiddle);
		IsAlreadyHavePhoto = false;
		FadeTimePhoto = 0f;
		RemoveTickPhoto();
		RemoveScreenEffectPlotRoot();
		TimerHandle? scrollStartTimer = ScrollStartTimer;
		if (scrollStartTimer != null)
		{
			scrollStartTimer.Remove();
		}
		ScrollStartTimer = null;
		RemoveTextAnimTimer();
		AutoSelectOptionComponent.Clear();
		CloseTransitionView();
		HandleAkEvent(isStart: false);
		StopCurSubtitleAudio();
		RemoveAutoPlayDelay();
		StopIndependentAudio();
		StopWaitingSkipTimer();
		SonUiIncludeMap?.Clear();
		SonUiIncludeMap = null;
		SonUiInclude = null;
		SpineQueue?.Clear();
		SpineQueue = null;
		SonUiQueue?.Clear();
		SonUiQueue = null;
		SonUi = null;
	}

	private PlotOptionItem InitOptionItem()
	{
		PlotOptionItem plotOptionItem = new PlotOptionItem(this);
		plotOptionItem.BindOnHover(OnPlotOptionItemHover);
		return plotOptionItem;
	}

	private void OnPlotOptionItemHover(PlotOptionItem plotOptionItem)
	{
		SelectedPlotOptionItem?.SetSelectedDisplay(value: false);
		SelectedPlotOptionItem = plotOptionItem;
		plotOptionItem.SetSelectedDisplay(value: true);
		AutoSelectOptionComponent.OnSelectedOptionChanged();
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
		if (SubtitleLevel == EPlotLevel.LevelB)
		{
			TermExplanationController.Instance.SetEnableHyperLink(GetText(5), !enable);
		}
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
			bool flag = PlotModel.Instance.IsNewSubtitleStyleActive() && (SequenceModel.Instance.IsConstrainAspectActive || MovieModeController.Instance.IsHorizontalBlackBarsVisible());
			item.SetAnchorOffsetY(PlotTextInitialAnchorY + (flag ? (-28f) : 0f));
		}
	}

	private void UpdateByPlotConfig()
	{
		RefreshButtonsByPlotConfig();
		ClearOptions();
		ResetSubtitle();
		DisableInteractSources.Clear();
		DisableSkipSources.Clear();
		RestorePlotButtonsVisibility();
		UpdatePlotTextOffset();
	}

	private void RefreshButtonsByPlotConfig()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		CanShowReviewButtonByPlotConfig = (CanShowHideButtonByPlotConfig = (CanShowAutoButtonByPlotConfig = plotConfig.CanPause));
		SubtitleLevel = plotConfig.SubtitleLevel;
		Level = plotConfig.PlotLevel;
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(CanShowAutoButtonByPlotConfig);
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(CanShowHideButtonByPlotConfig);
		ReviewComp.EnableReviewButton(CanShowReviewButtonByPlotConfig);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(SubtitleLevel == EPlotLevel.LevelB);
		UpdateAutoPlayButton();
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
			bool flag = Info.Instance.IsInGamepad() && plotConfig.CanPause && DisableInteractSources.Count == 0;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PlotConfigChanged, (Action)OnPlotConfigChanged);
		EventSystem.Instance.Add(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Add<bool>(EEventName.HidePlotUi, HideAll);
		EventSystem.Instance.Add<bool, FKey>(EEventName.OnInputAnyKey, OnInputAnyKey);
		EventSystem.Instance.Add<bool>(EEventName.PlotDoingTextShow, ShowDoingText);
		EventSystem.Instance.Add<ShowTalk>(EEventName.PlotStartShowTalk, OnShowTalkStart);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<ETermExplanationViewType>(EEventName.OnTermExplanationViewOpening, OnTermExplanationViewOpen);
		EventSystem.Instance.Add(EEventName.OnTermExplanationViewClosed, (Action)OnTermExplanationViewClose);
		EventSystem.Instance.Add<float>(EEventName.PlotSequencePlay, OnSequenceStart);
		EventSystem.Instance.Add<bool, bool?, string>(EEventName.EnableInteractPlot, OnEnableInteractPlot);
		EventSystem.Instance.Add<bool, string>(EEventName.EnableSkipPlotByReason, OnEnableSkipPlotByReason);
		EventSystem.Instance.Add<EInputControllerMainType, bool>(EEventName.OnImmersiveInputStateChange, OnImmersiveInputStateChange);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnSizeChanged);
		EventSystem.Instance.Add<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnMovieModeAspectOffsetChanged);
		EventSystem.Instance.Add<bool, IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetApply, OnMovieModeAspectOffsetChanged);
		SequenceController.Instance.Event.Add(ESequenceEventName.UpdateSeqSubtitle, (Delegate)new Action<PlotSubtitleConfig>(UpdateSeqSubtitle));
		SequenceController.Instance.Event.Add(ESequenceEventName.HandlePlotOptionSelected, (Delegate)new Action<int>(HandleSelectedPlotOption));
		SequenceController.Instance.Event.Add(ESequenceEventName.HandleSeqSubtitleEnd, (Delegate)new Action<int, bool>(HandleSeqSubtitleEnd));
		SequenceController.Instance.Event.Add(ESequenceEventName.HandleSubSequenceStop, (Delegate)new Action(HandleSubSequenceStop));
		SequenceController.Instance.Event.Add(ESequenceEventName.HandleIndependentSeqAudio, (Delegate)new Action<bool, string, float>(HandleIndependentSeqAudio));
		SkipComp.AddEventListener();
		EventSystem.Instance.Add<bool>(EEventName.EnableSkipPlot, OnEnableSkipPlotRestoreTween);
		InputDistributeController.Instance.BindTouch(0, OnTouchPlotVisible);
		UUIItem item = GetItem(3);
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(5), ETermExplanationViewType.Center, ETermExplanationReportType.Plot, ETermExplanationViewAttachDirection.Up, item, () =>
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("TermClickTip");
		});
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.PlotConfigChanged, (Action)OnPlotConfigChanged);
		EventSystem.Instance.Remove(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Remove<bool>(EEventName.HidePlotUi, HideAll);
		EventSystem.Instance.Remove<bool, FKey>(EEventName.OnInputAnyKey, OnInputAnyKey);
		EventSystem.Instance.Remove<bool>(EEventName.PlotDoingTextShow, ShowDoingText);
		EventSystem.Instance.Remove<ShowTalk>(EEventName.PlotStartShowTalk, OnShowTalkStart);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove<ETermExplanationViewType>(EEventName.OnTermExplanationViewOpening, OnTermExplanationViewOpen);
		EventSystem.Instance.Remove(EEventName.OnTermExplanationViewClosed, (Action)OnTermExplanationViewClose);
		EventSystem.Instance.Remove<float>(EEventName.PlotSequencePlay, OnSequenceStart);
		EventSystem.Instance.Remove<bool, bool?, string>(EEventName.EnableInteractPlot, OnEnableInteractPlot);
		EventSystem.Instance.Remove<bool, string>(EEventName.EnableSkipPlotByReason, OnEnableSkipPlotByReason);
		EventSystem.Instance.Remove<EInputControllerMainType, bool>(EEventName.OnImmersiveInputStateChange, OnImmersiveInputStateChange);
		EventSystem.Instance.Remove<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnSizeChanged);
		EventSystem.Instance.Remove<IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetUpdate, OnMovieModeAspectOffsetChanged);
		EventSystem.Instance.Remove<bool, IMovieModeAspectOffset>(EEventName.MovieModeAspectOffsetApply, OnMovieModeAspectOffsetChanged);
		ClearSizeChangedTimer();
		SequenceController.Instance.Event.Remove(ESequenceEventName.UpdateSeqSubtitle, (Delegate)new Action<PlotSubtitleConfig>(UpdateSeqSubtitle));
		SequenceController.Instance.Event.Remove(ESequenceEventName.HandlePlotOptionSelected, (Delegate)new Action<int>(HandleSelectedPlotOption));
		SequenceController.Instance.Event.Remove(ESequenceEventName.HandleSeqSubtitleEnd, (Delegate)new Action<int, bool>(HandleSeqSubtitleEnd));
		SequenceController.Instance.Event.Remove(ESequenceEventName.HandleSubSequenceStop, (Delegate)new Action(HandleSubSequenceStop));
		SequenceController.Instance.Event.Remove(ESequenceEventName.HandleIndependentSeqAudio, (Delegate)new Action<bool, string, float>(HandleIndependentSeqAudio));
		SkipComp.RemoveEventListener();
		EventSystem.Instance.Remove<bool>(EEventName.EnableSkipPlot, OnEnableSkipPlotRestoreTween);
		InputDistributeController.Instance.UnBindTouch(0, OnTouchPlotVisible);
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(5));
	}

	private void OnSizeChanged()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (IsDestroyOrDestroying)
		{
			return;
		}
		UUIItem rootItem = RootItem;
		ULGUICanvas val = ((rootItem != null && ((UnrealObject)rootItem).IsValid()) ? rootItem.GetRenderCanvas() : null);
		if (val == null)
		{
			return;
		}
		ClearSizeChangedTimer();
		val.bPostTickUpdate = true;
		SizeChangedTimerId = TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			SizeChangedTimerId = null;
			if (!IsDestroyOrDestroying)
			{
				UUIItem rootItem2 = RootItem;
				ULGUICanvas val2 = ((rootItem2 != null && ((UnrealObject)rootItem2).IsValid()) ? rootItem2.GetRenderCanvas() : null);
				if (val2 != null)
				{
					val2.bPostTickUpdate = false;
				}
			}
		}), (Stat)null, (string)null);
	}

	private void ClearSizeChangedTimer()
	{
		TimerHandle? sizeChangedTimerId = SizeChangedTimerId;
		if (sizeChangedTimerId != null)
		{
			sizeChangedTimerId.Remove();
		}
		SizeChangedTimerId = null;
		UUIItem rootItem = RootItem;
		ULGUICanvas val = ((rootItem != null && ((UnrealObject)rootItem).IsValid()) ? rootItem.GetRenderCanvas() : null);
		if (val != null)
		{
			val.bPostTickUpdate = false;
		}
	}

	private void OnEnableInteractPlot(bool enable, bool? includeSubtitleButton, string? reason)
	{
		bool value = includeSubtitleButton ?? true;
		string key = (string.IsNullOrEmpty(reason) ? "Default" : reason);
		if (enable)
		{
			DisableInteractSources.Remove(key);
		}
		else
		{
			DisableInteractSources[key] = value;
		}
		ApplyInteractPlotState();
	}

	private void OnEnableSkipPlotByReason(bool enable, string reason)
	{
		string item = (string.IsNullOrEmpty(reason) ? "Default" : reason);
		if (enable)
		{
			DisableSkipSources.Remove(item);
		}
		else
		{
			DisableSkipSources.Add(item);
		}
		ApplySkipButtonState();
	}

	private void ApplySkipButtonState()
	{
		SkipComp.EnableSkipButton(DisableInteractSources.Count == 0 && DisableSkipSources.Count == 0);
		RestorePlotButtonsVisibility();
	}

	private void ApplyInteractPlotState()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DisableInteractSources.Count > 0;
		bool flag2 = false;
		foreach (KeyValuePair<string, bool> disableInteractSource in DisableInteractSources)
		{
			if (disableInteractSource.Value)
			{
				flag2 = true;
				break;
			}
		}
		bool flag3 = !flag;
		MuteAutoPlay(!flag3);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(flag3 && CanShowAutoButtonByPlotConfig);
		UUIText? text = GetText(50);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag3 && Info.Instance.IsInGamepad() && CanShowAutoButtonByPlotConfig);
		}
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(flag3 && CanShowHideButtonByPlotConfig);
		ReviewComp.EnableReviewButton(flag3 && CanShowReviewButtonByPlotConfig);
		SkipComp.EnableSkipButton(flag3 && DisableSkipSources.Count == 0);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(!flag2);
		RestorePlotButtonsVisibility();
	}

	private void OnSequenceStart(float viewBlendDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		float num = viewBlendDuration * 1000f;
		if (num > 20f && num < 180000f)
		{
			((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(false);
			ReviewComp.EnableReviewButton(enable: false);
			((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				UpdateByPlotConfig();
			}), num, (Stat)null, (string)null, true, 1f);
		}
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
		AutoSelectOptionComponent.OnImmersiveInputStateChange();
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UpdateAutoSelectText();
		if (SubtitleLevel == EPlotLevel.LevelB && PlotModel.Instance.IsUseNewLevelBStyle())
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

	private void OnEnableSkipPlotRestoreTween(bool _)
	{
		RestorePlotButtonsVisibility();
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
		TweenAnimMap[componentType] = list;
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

	private void MuteAutoPlay(bool isMute)
	{
		if (isMute)
		{
			MuteTimeLimitedOption = true;
			PlotModel.Instance.PlotConfig.AutoPlayState = EAutoPlayState.Manual;
			UpdateAutoPlayButton();
			AutoSelectOptionComponent.OnAutoPlayStateChanged();
			return;
		}
		MuteTimeLimitedOption = false;
		PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
		plotConfig.AutoPlayState = plotConfig.AutoPlayStateCache;
		UpdateAutoPlayButton();
		AutoSelectOptionComponent.OnAutoPlayStateChanged();
		if (plotConfig.AutoPlayState != EAutoPlayState.Manual && SequenceModel.Instance.IsPlaying && SequenceModel.Instance.IsPaused == true && (!SubtitleInfo.HasSubtitle() || !SubtitleInfo.HasOption))
		{
			ResumeSequence();
		}
	}

	private void OnShowTalkStart(ShowTalk inShowTalk)
	{
		ShowBlackBg(isShow: false, useAnim: false);
		SkipComp?.AddSummary(inShowTalk.TalkOutline);
	}

	private void OnPlotConfigChanged()
	{
		UpdateByPlotConfig();
	}

	private void OnSkip()
	{
		MuteAutoPlay(isMute: false);
		ShowUiExceptPhoto();
		FlowController.Instance.BackgroundFlow("UI点击跳过(PlotSubtitleView)", useFade: true, isServerEnd: false, stopAtNoSkipSetPlotMode: true);
	}

	private void ShowDoingText(bool bShow)
	{
		GetItem(24).SetUIActive(bShow);
	}

	protected void OnBtnSubtitleSkipClick()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		if (SubtitleLevel != EPlotLevel.LevelB || !SubtitleInfo.HasSubtitle())
		{
			return;
		}
		ITalkItem? currentSubtitle = CurrentSubtitle;
		if ((currentSubtitle != null && (int)currentSubtitle.Type.GetValueOrDefault() == 2) || SubtitleInfo.ShowOption || SubtitleInfo.Skip)
		{
			return;
		}
		if (IsCurSubtitlePaused)
		{
			ResumeSequence();
			AudioSystem.Instance.PostEvent("play_ui_ia_spl_plot_next");
		}
		else if (!(SubtitleInfo.EnableSkipTime > TimeUtil.Instance.GetServerTimeStamp()))
		{
			if (!SubtitleInfo.ShowAllText && SubtitleAnimDataComp.GetSelectorOffset() != 0f)
			{
				TryShowAllText();
				return;
			}
			TryJumpToNextSubtitleOrPlot();
			AudioSystem.Instance.PostEvent("play_ui_ia_spl_plot_next");
		}
	}

	private void TryShowAllText()
	{
		TimerHandle? scrollStartTimer = ScrollStartTimer;
		if (scrollStartTimer != null)
		{
			scrollStartTimer.Remove();
		}
		ScrollStartTimer = null;
		RemoveTextAnimTimer();
		UUIScrollViewComponent? scrollView = GetScrollView(27);
		if (scrollView != null)
		{
			scrollView.SetScrollProgress(1f);
		}
		SubtitleAnimation.Stop();
		SubtitleAnimDataComp.SetSelectorOffset(0f);
		SubtitleInfo.EnableSkipTime = TimeUtil.Instance.GetServerTimeStamp() + 100.0;
		SubtitleInfo.ShowAllText = true;
		if (SubtitleInfo.HasOption)
		{
			ShowOption();
		}
	}

	private void TryJumpToNextSubtitleOrPlot()
	{
		if (SubtitleInfo.HasOption)
		{
			if (!SubtitleInfo.ShowOption)
			{
				ShowOption();
			}
		}
		else
		{
			SequenceController.Instance.FinishSubtitle(CurrentSubtitle.Id);
		}
	}

	protected void OnBtnAutoClick()
	{
		bool flag = false;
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
		bool flag2 = eAutoPlayState != EAutoPlayState.Manual;
		UpdateAutoPlayButton();
		AutoSelectOptionComponent.OnAutoPlayStateChanged();
		if (flag2)
		{
			flag = true;
		}
		if (flag && SequenceModel.Instance.IsPlaying && SequenceModel.Instance.IsPaused == true && (!SubtitleInfo.HasSubtitle() || !SubtitleInfo.HasOption))
		{
			ResumeSequence();
		}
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
			MuteAutoPlay(isMute: false);
			ShowUiExceptPhoto();
			RestorePlotButtonsVisibility();
		}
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

	private void PlaySubtitle()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		SubtitleInfo? subtitleInfo = SubtitleInfo;
		Nullable val;
		if (subtitleInfo == null)
		{
			val = null;
		}
		else
		{
			ITalkItem? currentConfig = subtitleInfo.CurrentConfig;
			val = ((currentConfig != null) ? currentConfig.Type : ((Nullable)null));
		}
		switch (val)
		{
		case (ETalkItemType)0L:
		case (ETalkItemType)2L:
			ResetSubtitle();
			SkipSubtitleTipItemActive(value: false);
			ShowWaitingPoint(enable: false);
			SubtitleInfo.ShowAllText = true;
			break;
		case (ETalkItemType)1L:
			ShowTransitionView();
			break;
		default:
			HandleNormalSubtitle();
			HandleSubtitleAudio(AudioKey, SubtitleInfo.CurrentDelayTime, SubtitleInfo.CurrentAudioTransitionDuration);
			HandleSkipWaiting();
			break;
		}
	}

	private void HideSubtitle()
	{
		ResetSubtitle();
		StopCurSubtitleAudio();
		SkipSubtitleTipItemActive(value: false);
		ShowWaitingPoint(enable: false);
		StopWaitingSkipTimer();
		SubtitleInfo.Clear();
	}

	private void ShowOption()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		SubtitleInfo? subtitleInfo = SubtitleInfo;
		if (subtitleInfo == null || !subtitleInfo.HasOption)
		{
			return;
		}
		UUIItem item = GetItem(45);
		if (SubtitleLevel == EPlotLevel.LevelB && PlotModel.Instance.IsUseNewLevelBStyle())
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
		if ((int)CurrentSubtitle.Type.GetValueOrDefault() == 3)
		{
			PlotController.Instance.ShowSystemOption(CurrentSubtitle, (int index, List<ActionInfo> _) =>
			{
				ITalkItem currentSubtitle = CurrentSubtitle;
				if (currentSubtitle != null)
				{
					SequenceController.Instance.SelectOption(index, currentSubtitle.Id);
				}
			});
			SubtitleInfo.ShowOption = true;
			HandleSkipWaiting();
			return;
		}
		PlotModel.Instance.OptionEnable = true;
		SubtitleInfo.ShowOption = true;
		SetOptionsShow(value: true);
		CurOption = FilterOption(CurrentSubtitle.Options);
		OptionLayout.RefreshByData(new List<object>(CurOption), () =>
		{
			HandleOptionState();
			AutoSelectOptionComponent.OnOptionsShow();
		});
		HandleSkipWaiting();
	}

	private List<PlotOption> FilterOption(List<ITalkOption> options)
	{
		List<PlotOption> list = new List<PlotOption>();
		for (int i = 0; i < options.Count; i++)
		{
			ITalkOption val = options[i];
			bool flag = PlotModel.Instance.CheckOptionCondition(val, i, CurrentSubtitle);
			if (flag || val.OptionLockTip != null)
			{
				PlotOption item = new PlotOption
				{
					Config = val,
					ConditionCheck = flag,
					OnClick = OnOptionSelected
				};
				list.Add(item);
			}
		}
		return list;
	}

	private void OnOptionSelected()
	{
		AutoSelectOptionComponent.OnOptionSelected();
	}

	private void SelectOptionByIndex(int optionIndex)
	{
		SequenceController.Instance.SelectOption(optionIndex, CurrentSubtitle.Id);
	}

	private void HideOption()
	{
		ClearOptions();
	}

	private void HandleOptionState()
	{
		SelectedPlotOptionItem?.SetSelectedDisplay(value: false);
		SelectedPlotOptionItem = PlotAutoSelectOptionComponent.GetDefaultSelectedOptionItem(GetDisplayOptionItems(), CurrentSubtitle);
		if (SelectedPlotOptionItem != null)
		{
			SelectedPlotOptionItem.SetSelectedDisplay(value: true);
			AutoSelectOptionComponent.OnSelectedOptionChanged();
			UiNavigationNewController.Instance.SetNavigationFocusForView(((ULGUIBehaviour)SelectedPlotOptionItem.GetToggleItem()).GetRootComponent(), checkDirty: true);
		}
	}

	private PlotOptionItem[] GetDisplayOptionItems()
	{
		List<PlotOptionItem> list = new List<PlotOptionItem>();
		int displayGridEndIndex = OptionLayout.GetDisplayGridEndIndex();
		for (int i = 0; i <= displayGridEndIndex; i++)
		{
			PlotOptionItem layoutItemByIndex = OptionLayout.GetLayoutItemByIndex(i);
			if (layoutItemByIndex != null)
			{
				list.Add(layoutItemByIndex);
			}
		}
		return list.ToArray();
	}

	private void HideAll(bool isHidden)
	{
		RootItem.SetUIActive(!isHidden);
	}

	private void ClearPlotSubtitle()
	{
		CheckAndCloseTransitionView();
		SubtitleInfo? subtitleInfo = SubtitleInfo;
		if (subtitleInfo != null && subtitleInfo.HasSubtitle())
		{
			HideSeqSubtitleInternal();
		}
		else
		{
			ResetSubtitle();
			HideOption();
			SkipSubtitleTipItemActive(value: false);
			ShowWaitingPoint(enable: false);
			StopWaitingSkipTimer();
		}
		StopCurSubtitleAudio();
		StopIndependentAudio();
		RemoveAutoPlayDelay();
	}

	private void HandleSubtitleAudio(string? audioId, float audioDelay, float audioTransitionDuration)
	{
		if (!StringUtils.IsEmpty(audioId))
		{
			Nullable audioConfig = (StringUtils.IsEmpty(audioId) ? ((Nullable)null) : ConfigPlotAudioById.GetConfig(audioId, true));
			if (audioConfig.HasValue)
			{
				AudioConfig = audioConfig;
				AudioStartTime = TimeUtil.Instance.GetServerTimeStamp() + (double)audioDelay;
				CheckAndPlayAudio();
			}
		}
	}

	private void HandleSkipWaiting()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		StopWaitingSkipTimer();
		if (SubtitleLevel != EPlotLevel.LevelB || !SubtitleInfo.HasSubtitle())
		{
			SkipSubtitleTipItemActive(value: false);
			ShowWaitingPoint(enable: false);
			return;
		}
		if (SubtitleInfo.ShowOption)
		{
			SkipSubtitleTipItemActive(value: false);
			ShowWaitingPoint(enable: false);
			return;
		}
		double num = SubtitleInfo.EnableSkipTime - TimeUtil.Instance.GetServerTimeStamp();
		if (num < 20.0)
		{
			SkipSubtitleTipItemActive(value: true);
			ShowWaitingPoint(enable: false);
			return;
		}
		SkipSubtitleTipItemActive(value: false);
		ShowWaitingPoint(enable: true);
		WaitingSkipTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SkipSubtitleTipItemActive(value: true);
			ShowWaitingPoint(enable: false);
			WaitingSkipTimerId = null;
		}), (float)num, (Stat)null, (string)null, true, 1f);
	}

	private void StopWaitingSkipTimer()
	{
		if (WaitingSkipTimerId != null)
		{
			if (TimerSystem.Instance.Has(WaitingSkipTimerId))
			{
				TimerSystem.Instance.Remove(WaitingSkipTimerId);
			}
			WaitingSkipTimerId = null;
		}
	}

	private void CheckAndPlayAudio()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		if (!AudioConfig.HasValue)
		{
			return;
		}
		double num = AudioStartTime - TimeUtil.Instance.GetServerTimeStamp();
		if (num < 20.0)
		{
			PlayAudioNow();
			return;
		}
		AudioDelayTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (AudioConfig.HasValue)
			{
				PlayAudioNow();
			}
		}), (float)num, (Stat)null, (string)null, true, 1f);
	}

	private void PlayAudioNow()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		PlotAudio value = AudioConfig.Value;
		Nullable config = ConfigExternalSourceSettingById.GetConfig(value.ExternalSourceSetting, true);
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(AudioConfig.Value);
		AudioDelegate.Enable();
		value = AudioConfig.Value;
		float duration;
		if (value.TailTime >= 0)
		{
			value = AudioConfig.Value;
			duration = value.TailTime;
		}
		else
		{
			duration = PlotModel.Instance.PlotGlobalConfig.AudioEndDelay;
		}
		Duration = duration;
		AudioController instance = AudioController.Instance;
		ExternalSourceSetting value2 = config.Value;
		string subtitleEvent = value2.SubtitleEvent;
		value2 = config.Value;
		instance.PostEventByExternalSourcesByUi(subtitleEvent, externalSourcesMediaName, value2.SubtitleSrc, NormalPlayEventResult, (Action)null, (int?)8, AudioDelegate.AudioDelegate);
	}

	private void CallBackDuration(float duration)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Duration += duration;
		AudioPlayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnAudioEnd();
		}), Duration, (Stat)null, (string)null, true, 1f);
	}

	private void OnAudioEnd()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		AudioPlayTimer = null;
		SubtitleInfo? subtitleInfo = SubtitleInfo;
		if (subtitleInfo == null || !subtitleInfo.HasSubtitle())
		{
			return;
		}
		if (!SubtitleInfo.ShowOption && SubtitleInfo.NeedDelay && SubtitleInfo.StartFinish)
		{
			SubtitleInfo.NeedDelay = false;
			DelayAutoPlayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OnAutoPlayDelayEnd();
			}), SubtitleInfo.CurrentAutoPlayDelayTime, (Stat)null, (string)null, true, 1f);
		}
		else if (IsCurSubtitlePaused && !SubtitleInfo.ShowOption && IsCurSubtitleAutoPlay())
		{
			ResumeSequence();
		}
	}

	private void OnAutoPlayDelayEnd()
	{
		DelayAutoPlayTimer = null;
		if (IsCurSubtitlePaused)
		{
			ResumeSequence();
		}
	}

	private void StopCurSubtitleAudio()
	{
		if (AudioConfig.HasValue)
		{
			SequenceController.Instance.StopMouthAnim();
			TimerHandle? audioPlayTimer = AudioPlayTimer;
			if (audioPlayTimer != null)
			{
				audioPlayTimer.Remove();
			}
			AudioPlayTimer = null;
			AudioStartTime = 0.0;
			Duration = 0f;
			AudioDelegate.Disable();
			AudioController.Instance.StopEvent(NormalPlayEventResult, true, (int?)100);
			RemoveAudioDelayTimer();
			AudioConfig = null;
			RemoveAutoPlayDelay();
		}
	}

	private float GetCurrentAudioRemainingTime()
	{
		if (!AudioConfig.HasValue)
		{
			return 0f;
		}
		if (AudioPlayTimer != null && TimerSystem.Instance.Has(AudioPlayTimer))
		{
			float nextRemainTime = TimerSystem.Instance.GetNextRemainTime(AudioPlayTimer);
			if (nextRemainTime >= 0f)
			{
				return nextRemainTime;
			}
		}
		if (AudioDelayTimerId != null && TimerSystem.Instance.Has(AudioDelayTimerId))
		{
			float nextRemainTime2 = TimerSystem.Instance.GetNextRemainTime(AudioDelayTimerId);
			if (nextRemainTime2 >= 0f)
			{
				return nextRemainTime2;
			}
		}
		if (AudioStartTime > 0.0 && Duration > 0f)
		{
			return Math.Max(0f, (float)(AudioStartTime + (double)Duration - TimeUtil.Instance.GetServerTimeStamp()));
		}
		return 0f;
	}

	private void RemoveAudioDelayTimer()
	{
		if (AudioDelayTimerId != null)
		{
			if (TimerSystem.Instance.Has(AudioDelayTimerId))
			{
				TimerSystem.Instance.Remove(AudioDelayTimerId);
			}
			AudioDelayTimerId = null;
		}
	}

	private void RemoveAutoPlayDelay()
	{
		if (DelayAutoPlayTimer != null)
		{
			if (TimerSystem.Instance.Has(DelayAutoPlayTimer))
			{
				TimerSystem.Instance.Remove(DelayAutoPlayTimer);
			}
			DelayAutoPlayTimer = null;
		}
	}

	private void HandleNormalSubtitle()
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected Obj, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		ITalkItem currentConfig = SubtitleInfo.CurrentConfig;
		if (SubtitleLevel == EPlotLevel.LevelA)
		{
			string text = PublicUtil.Instance.GetFlowConfigLocalText(SubtitleKey);
			if (StringUtils.IsEmpty(text))
			{
				FlowController.Instance.LogError("字幕为空", ("id", (object)SubtitleKey));
				text = SubtitleKey;
			}
			text = ParseSubtitle(text);
			GetText(12).SetGameRichText(true);
			GetText(12).SetText(text, true);
			((UUIItem)GetText(12)).SetUIActive(true);
			GetItem(3).SetAlpha(1f);
			goto IL_03c5;
		}
		UUIText text2 = GetText(4);
		UUIText text3 = GetText(17);
		UUIItem item = GetItem(11);
		UUIItem item2 = GetItem(45);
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
		if (SubtitleLevel == EPlotLevel.LevelB && PlotModel.Instance.IsUseNewLevelBStyle())
		{
			ShowBlackBg(isShow: false, useAnim: false);
			GetItem(3).SetAlpha(1f);
			((UUIItem)text2).SetUIActive(false);
			((UUIItem)text3).SetUIActive(false);
			item.SetUIActive(false);
			if (val != null)
			{
				val.MinHeight = 60;
			}
			if (item2 != null)
			{
				item2.SetAnchorOffsetY(GetPnlLayout02OffsetY(Info.Instance.InputControllerMainType));
			}
		}
		else
		{
			ShowBlackBg(isShow: true);
			if (val != null)
			{
				val.MinHeight = 174;
			}
			if (item2 != null)
			{
				item2.SetAnchorOffsetY(0f);
			}
			ITalkItem obj2 = ((currentConfig is ITalkItemDialog) ? currentConfig : null);
			if (obj2 != null)
			{
				ITalkItemStyle style = ((ITalkItemDialog)obj2).Style;
				if (((style != null) ? new Nullable(style.Type) : ((Nullable)null)) == (Nullable)0)
				{
					((UUIItem)text2).SetUIActive(false);
					((UUIItem)text3).SetUIActive(false);
					item.SetUIActive(false);
					goto IL_02f1;
				}
			}
			Nullable config = ConfigSpeakerById.GetConfig(currentConfig.WhoId.Value, true);
			object obj3;
			Speaker value;
			if (!config.HasValue)
			{
				obj3 = null;
			}
			else
			{
				PublicUtil instance = PublicUtil.Instance;
				value = config.Value;
				obj3 = instance.GetConfigTextByTable(ETableText.SpeakerName, value.Id);
			}
			string text4 = (string)obj3;
			object obj4;
			if (!config.HasValue)
			{
				obj4 = null;
			}
			else
			{
				PublicUtil instance2 = PublicUtil.Instance;
				value = config.Value;
				obj4 = instance2.GetConfigTextByTable(ETableText.SpeakerTitle, value.Id);
			}
			string text5 = (string)obj4;
			item.SetUIActive(true);
			if (!StringUtils.IsEmpty(text4))
			{
				((UUIItem)text2).SetUIActive(true);
				text2.SetText(text4, true);
			}
			else
			{
				((UUIItem)text2).SetUIActive(false);
			}
			if (!StringUtils.IsEmpty(text5))
			{
				((UUIItem)text3).SetUIActive(true);
				text3.SetText(text5, true);
			}
			else
			{
				((UUIItem)text3).SetUIActive(false);
			}
		}
		goto IL_02f1;
		IL_02f1:
		string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(SubtitleKey);
		flowConfigLocalText = ParseSubtitle(flowConfigLocalText);
		GetText(5).SetGameRichText(true);
		GetText(5).SetText(flowConfigLocalText, true);
		((UUIItem)GetText(5)).SetUIActive(true);
		int displayCharLength = GetText(5).GetDisplayCharLength();
		if (SubtitleAnimation != null)
		{
			float duration = (float)displayCharLength / PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedSeq;
			SubtitleAnimDataComp.SetSelectorOffset(1f);
			SubtitleAnimation.GetPlayTween().duration = duration;
			SubtitleAnimation.Play();
		}
		TimerHandle? scrollStartTimer = ScrollStartTimer;
		if (scrollStartTimer != null)
		{
			scrollStartTimer.Remove();
		}
		ScrollStartTimer = null;
		ScrollStartTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			ScrollStartTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float num) =>
			{
				HandlePlotContentScroll();
			}), (Stat)null, (string)null);
		}), (Stat)null, (string)null);
		goto IL_03c5;
		IL_03c5:
		UpdatePlotTextOffset();
	}

	private void HandlePlotContentScroll()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		ScrollStartTimer = null;
		RemoveTextAnimTimer();
		UUIScrollViewComponent scrollView = GetScrollView(27);
		UUIItem item = GetItem(28);
		if (scrollView == null)
		{
			return;
		}
		UUIText text = GetText(5);
		float y = text.GetTextRenderSize().Y;
		UUIItem val = ((ULGUIBehaviour)scrollView).RootUIComp.Get();
		float num = ((val != null) ? val.GetHeight() : TextScrollViewPrefabHeight);
		if (item != null)
		{
			item.SetHeight(num + 265f);
		}
		if (!(y <= num))
		{
			float textAnimSpeed = GetTextAnimSpeed();
			int num2 = ConfigCommonParamById.GetIntConfig("PlotAutoScrollDelayCharNum") ?? 25;
			int displayCharLength = text.GetDisplayCharLength();
			if (displayCharLength <= num2)
			{
				num2 = text.GetRenderLineCharNum(0);
			}
			num2 = Math.Min(num2, Math.Max(displayCharLength - 1, 1));
			float num3 = (float)num2 / textAnimSpeed * 1000f;
			int num4 = Math.Max(displayCharLength - num2, 1);
			ScrollTotalTime = (float)num4 / textAnimSpeed * 1000f;
			DelayTextScrollAnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				StartAutoScrollAnim();
			}), num3, (Stat)null, (string)null, true, 1f);
		}
	}

	private float GetTextAnimSpeed()
	{
		if (Level == EPlotLevel.LevelC)
		{
			return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelC;
		}
		return PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelD;
	}

	private void StartAutoScrollAnim()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		CurrentAnimTime = 0f;
		int intervalTime = 100;
		TextScrollAnimTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			float num = CurrentAnimTime / ScrollTotalTime;
			UUIScrollViewComponent? scrollView = GetScrollView(27);
			if (scrollView != null)
			{
				scrollView.SetScrollProgress(num);
			}
			if (num >= 1f && TimerSystem.GameplayTimeInstance.Has(TextScrollAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Remove(TextScrollAnimTimer);
			}
			CurrentAnimTime += (float)intervalTime;
		}), (float)intervalTime, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTextAnimTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TextScrollAnimTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(TextScrollAnimTimer);
		}
		if (TimerSystem.GameplayTimeInstance.Has(DelayTextScrollAnimTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayTextScrollAnimTimer);
		}
		TextScrollAnimTimer = null;
		DelayTextScrollAnimTimer = null;
	}

	private void UpdateSeqSubtitle(PlotSubtitleConfig inPlotSubtitleInfo)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (SubtitleInfo.HasSubtitle())
		{
			FlowController instance = FlowController.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("curId", SubtitleInfo.CurrentConfig.Id);
			buffer[1] = ("newId", inPlotSubtitleInfo.Subtitles.Id);
			instance.LogError("剧情Seq字幕重复触发", buffer);
			return;
		}
		CheckAndCloseTransitionView();
		SubtitleInfo.Clear();
		SubtitleInfo.SetCurrentSubtitle(inPlotSubtitleInfo);
		object backgroundConfig;
		if (inPlotSubtitleInfo == null)
		{
			backgroundConfig = null;
		}
		else
		{
			ITalkItem? subtitles = inPlotSubtitleInfo.Subtitles;
			backgroundConfig = ((subtitles != null) ? subtitles.BackgroundConfig : null);
		}
		UniTaskExtensions.Forget(SetBackgroundImage((ITalkBackground?)backgroundConfig, ShowSeqSubtitleInternal));
	}

	private void ShowSeqSubtitleInternal()
	{
		SetSubtitleKey();
		SetOptions();
		SetAudioKeys();
		HandleAkEvent(isStart: true);
		PlaySubtitle();
	}

	private void HandleAkEvent(bool isStart)
	{
		if (isStart)
		{
			PlayAkEvent(SubtitleInfo.CurrentConfig.TalkAkEvent);
			LastEndEvent = SubtitleInfo.CurrentConfig.TalkEndAkEvent;
		}
		else
		{
			PlayAkEvent(LastEndEvent);
			LastEndEvent = null;
		}
	}

	private void HideSeqSubtitleInternal()
	{
		if (SubtitleLevel == EPlotLevel.LevelB && NeedSwitchTalker())
		{
			ShowBlackBg(isShow: false);
		}
		HandleAkEvent(isStart: false);
		HideSubtitle();
		HideOption();
	}

	private bool NeedSwitchTalker()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		ITalkItem nextTalkItem = FlowController.Instance.FlowSequence.GetNextTalkItem();
		if (nextTalkItem == null || (nextTalkItem != null && (int)nextTalkItem.Type.GetValueOrDefault() == 1))
		{
			return true;
		}
		ITalkItem? currentSubtitle = CurrentSubtitle;
		return ((currentSubtitle != null) ? currentSubtitle.WhoId : ((int?)null)) != ((nextTalkItem != null) ? nextTalkItem.WhoId : ((int?)null));
	}

	private void ShowTransitionView()
	{
		string text = null;
		string subtitleKey = SubtitleKey;
		if (subtitleKey != "")
		{
			text = PublicUtil.Instance.GetFlowConfigLocalText(subtitleKey);
			text = ParseSubtitle(text);
		}
		else
		{
			FlowController.Instance.LogError("该字幕没配置对白", ("id", (object)SubtitleInfo.CurrentConfig.Id));
		}
		PlotCenterText centerText = PlotModel.Instance.CenterText;
		centerText.Text = text;
		centerText.AutoClose = false;
		SubtitleInfo? subtitleInfo = SubtitleInfo;
		object talkAkEvent;
		if (subtitleInfo == null)
		{
			talkAkEvent = null;
		}
		else
		{
			ITalkItem? currentConfig = subtitleInfo.CurrentConfig;
			talkAkEvent = ((currentConfig != null) ? currentConfig.TalkAkEvent : null);
		}
		centerText.TalkAkEvent = (IPostAkEventType?)talkAkEvent;
		SubtitleInfo? subtitleInfo2 = SubtitleInfo;
		object universalTone;
		if (subtitleInfo2 == null)
		{
			universalTone = null;
		}
		else
		{
			ITalkItem? currentConfig2 = subtitleInfo2.CurrentConfig;
			universalTone = ((currentConfig2 != null) ? currentConfig2.UniversalTone : null);
		}
		centerText.UniversalTone = (IUniversalTone?)universalTone;
		PlotController.Instance.HandleShowCenterText(isPopView: true);
		Log.Instance.Info((ELogModule)115, (ELogAuthor)36, "Sequence黑幕监听日志-打开黑幕", new ReadOnlySpan<(string, object)>(("subtitleKey", (object)SubtitleKey)));
	}

	private bool CheckAndCloseTransitionView()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (SubtitleInfo.HasSubtitle() && (int)SubtitleInfo.CurrentConfig.Type.GetValueOrDefault() == 2)
		{
			CloseTransitionView();
			Log.Instance.Info((ELogModule)115, (ELogAuthor)36, "Sequence黑幕监听日志-关闭黑幕", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		return false;
	}

	private void CloseTransitionView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PlotTransitionViewPop))
		{
			UiManager.Instance.CloseView(EUiViewName.PlotTransitionViewPop);
		}
	}

	private void HandleSelectedPlotOption(int inOptionIndex)
	{
		bool skip = SubtitleInfo.Skip;
		HideOption();
		HideSeqSubtitleInternal();
		if (skip)
		{
			JumpSequence();
		}
		else if (IsCurSubtitlePaused)
		{
			ResumeSequence();
		}
	}

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		UiParam obj = OpenParam as UiParam;
		if ((obj == null || obj.HideAllUi != true) && bPress && !IsVisible)
		{
			IsVisible = true;
			ShowUiExceptPhoto();
			MuteAutoPlay(isMute: false);
		}
	}

	private void OnTouchPlotVisible(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		UiParam obj = OpenParam as UiParam;
		if ((obj == null || obj.HideAllUi != true) && touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin && !IsVisible)
		{
			IsVisible = true;
			ShowUiExceptPhoto();
		}
	}

	private void HandleSeqSubtitleEnd(int id, bool isSkip)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		SubtitleInfo.StartFinish = true;
		if (!SubtitleInfo.HasSubtitle() || CurrentSubtitle.Id != id)
		{
			return;
		}
		if (isSkip)
		{
			if (SubtitleInfo.HasOption)
			{
				SubtitleInfo.Skip = true;
				return;
			}
			HideSeqSubtitleInternal();
			JumpSequence();
			return;
		}
		if (SubtitleInfo.ShowOption)
		{
			PauseSequence();
			return;
		}
		if (SubtitleInfo.HasOption)
		{
			ShowOption();
			PauseSequence();
			return;
		}
		if (Level == EPlotLevel.LevelB && SubtitleInfo.NeedDelay && (int)SubtitleInfo.CurrentConfig.Type.GetValueOrDefault() != 2)
		{
			PauseSequence();
			RemoveAutoPlayDelay();
			DelayAutoPlayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				OnAutoPlayDelayEnd();
			}), SubtitleInfo.CurrentAutoPlayDelayTime, (Stat)null, (string)null, true, 1f);
			return;
		}
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if (Level == EPlotLevel.LevelB && (!IsCurSubtitleAutoPlay() || AudioPlayTimer != null) && SubtitleInfo.EnableSkipTime <= serverTimeStamp)
		{
			PauseSequence();
			return;
		}
		CheckAndCloseTransitionView();
		HideSeqSubtitleInternal();
	}

	private void HandleSubSequenceStop()
	{
		if (SubtitleInfo.HasSubtitle())
		{
			CheckAndCloseTransitionView();
			HideSeqSubtitleInternal();
			StopCurSubtitleAudio();
			StopIndependentAudio();
		}
	}

	private void HandleIndependentSeqAudio(bool isShow, string audioKey, float audioTransitionDuration)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (isShow)
		{
			Nullable config = ConfigPlotAudioById.GetConfig(audioKey, true);
			if (!config.HasValue)
			{
				FlowController.Instance.LogError("读取语音配置为空", ("audioKey", (object)audioKey));
				return;
			}
			PlotAudio value = config.Value;
			Nullable config2 = ConfigExternalSourceSettingById.GetConfig(value.ExternalSourceSetting, true);
			string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config.Value);
			AudioController instance = AudioController.Instance;
			ExternalSourceSetting value2 = config2.Value;
			string subtitleEvent = value2.SubtitleEvent;
			value2 = config2.Value;
			instance.PostEventByExternalSourcesByUi(subtitleEvent, externalSourcesMediaName, value2.SubtitleSrc, IndependentPlayEventResult, (Action)null, (int?)0, (FOnAkPostEventCallback)null);
		}
		else
		{
			StopIndependentAudio();
		}
	}

	private void StopIndependentAudio()
	{
		AudioController.Instance.StopEvent(IndependentPlayEventResult, true, (int?)null);
	}

	private void JumpSequence()
	{
		SubtitleInfo.Skip = true;
		SequenceController.Instance.JumpToNextSubtitleOrChildSeq();
	}

	private void PauseSequence(string reason = "Subtitle")
	{
		IsCurSubtitlePaused = true;
		SequenceController.Instance.PauseSequence(reason);
	}

	private void ResumeSequence(string reason = "Subtitle")
	{
		SequenceController.Instance.ResumeSequence(reason);
		IsCurSubtitlePaused = false;
		HideSeqSubtitleInternal();
	}

	private void PlayAkEvent(IPostAkEventType? config)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (config == null)
		{
			return;
		}
		string text = "";
		EPostAkEvent type = config.Type;
		switch ((int)type)
		{
		case 1:
			text = ((IPostAkEventTargeted)config).AkEvent;
			break;
		case 0:
			text = ((IPostAkEventGlobal)config).AkEvent;
			break;
		case 2:
			text = ((IPostAkEventMap)config).AkEvent;
			break;
		case 3:
			text = ((IPostAkEventMusicSubtitle)config).AkEvent;
			break;
		}
		text = AudioSystem.Instance.parseAudioEventPath(text);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if ((int)config.Type == 0)
		{
			AudioSystem.Instance.PostEvent(text);
		}
		else
		{
			if ((int)config.Type != 1)
			{
				return;
			}
			int entityId = ((IPostAkEventTargeted)config).EntityId;
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				return;
			}
			AActor val = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else
			{
				AudioSystem.Instance.PostEvent(text, val, (Nullable)null);
			}
		}
	}

	private void SetSubtitleKey()
	{
		SubtitleKey = SubtitleInfo.CurrentConfig.TidTalk;
	}

	private void SetOptions()
	{
		OptionKeys.Clear();
		OsList.Clear();
		if (SubtitleInfo.CurrentConfig.Options == null)
		{
			return;
		}
		foreach (ITalkOption option in SubtitleInfo.CurrentConfig.Options)
		{
			OptionKeys.Add((option.TidTalkOption != null) ? option.TidTalkOption : "");
			OsList.Add(option.Icon.HasValue ? option.Icon.Value : 0);
		}
	}

	private void SetAudioKeys()
	{
		ITalkItem? currentConfig = SubtitleInfo.CurrentConfig;
		AudioKey = ((currentConfig != null && currentConfig.PlayVoice == true) ? SubtitleInfo.CurrentConfig.TidTalk : null);
	}

	private void ClearOptions()
	{
		CurOption.Clear();
		SetOptionsShow(value: false);
		SelectedPlotOptionItem?.SetSelectedDisplay(value: false);
		SelectedPlotOptionItem = null;
		if (SubtitleInfo != null)
		{
			SubtitleInfo.ShowOption = false;
		}
		AutoSelectOptionComponent.Clear();
	}

	public void SetOptionsShow(bool value)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		if (value == IsOptionShow)
		{
			return;
		}
		IsOptionShow = value;
		if (value)
		{
			OptionLayout.SetActive(bActive: true);
			UUIItem? item = GetItem(45);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UiViewSequence.PlaySequence("ChoiceStart");
			GetItem(32).SetUIActive(true);
			BlockOptionTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				GetItem(32).SetUIActive(false);
				BlockOptionTimer = null;
			}), PlotModel.Instance.PlotGlobalConfig.ProtectOptionTime, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			UiViewSequence.PlaySequence("ChoiceClose");
			GetItem(32).SetUIActive(false);
			TimerHandle? blockOptionTimer = BlockOptionTimer;
			if (blockOptionTimer != null)
			{
				blockOptionTimer.Remove();
			}
			BlockOptionTimer = null;
		}
	}

	public string? ParseSubtitle(string? inText)
	{
		if (string.IsNullOrEmpty(inText))
		{
			return "";
		}
		return PlotModel.Instance.PlotTextReplacer.Replace(inText);
	}

	private bool IsCurSubtitleAutoPlay()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (SubtitleInfo.HasSubtitle() && (int)SubtitleInfo.CurrentConfig.Type.GetValueOrDefault() == 2)
		{
			return true;
		}
		if (SubtitleLevel == EPlotLevel.LevelA)
		{
			return true;
		}
		return PlotModel.Instance.PlotConfig.AutoPlayState != EAutoPlayState.Manual;
	}

	public void AddScreenEffectPlotRoot()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		BP_ScreenEffectSystem_C instance = ScreenEffectSystem.GetInstance();
		if (instance != null && ((UnrealObject)instance).IsValid())
		{
			AUIContainerActor ScreenEffectPlotRoot = null;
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

	public PlotOptionItem[] GetOptionList()
	{
		return OptionLayout.GetLayoutItemList().ToArray();
	}

	protected override void OnTick(float delta)
	{
		if (TickPhotoFade)
		{
			OnFadeTickPhoto(delta);
		}
		if (TickIconAlpha)
		{
			((UUIItem)WidgetMiddle).SetAlpha(EventObject.Icon透明度);
			((UUIItem)BgWidgetMiddle).SetAlpha(EventObject.Icon遮罩透明度);
		}
		AutoSelectOptionComponent.OnTick(delta, MuteTimeLimitedOption);
	}

	public void SimulateClickSubtitle()
	{
	}

	public void SimulateClickOption()
	{
	}

	[AsyncStateMachine(typeof(_003CSetBackgroundImage_003Ed__207))]
	private UniTask SetBackgroundImage(ITalkBackground? backgroundConfig, Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetBackgroundImage_003Ed__207 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.backgroundConfig = backgroundConfig;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetBackgroundImage_003Ed__207>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlotViewBgFadePhoto_003Ed__208))]
	private UniTask OnPlotViewBgFadePhoto(bool isFadeIn, bool isFull, string? path = null, Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlotViewBgFadePhoto_003Ed__208 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isFadeIn = isFadeIn;
		obj.isFull = isFull;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlotViewBgFadePhoto_003Ed__208>(ref obj);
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

	private float GetCurrentPercentPhoto()
	{
		float rangePct = MathUtils.Instance.GetRangePct(0f, 200f, FadeTimePhoto);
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
		float rangePct = MathUtils.Instance.GetRangePct(0f, 200f, FadeTimePhoto);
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
		if (FadeTimePhoto > 200f)
		{
			FadeTimePhoto = 200f;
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
		}
		PlotViewPhotoCallback?.Invoke(null);
	}

	[AsyncStateMachine(typeof(_003CFadeInBgPhoto_003Ed__215))]
	public UniTask FadeInBgPhoto(string? path = null, Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgPhoto_003Ed__215 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgPhoto_003Ed__215>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgPhoto_003Ed__216))]
	public UniTask FadeOutBgPhoto(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgPhoto_003Ed__216 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgPhoto_003Ed__216>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeInBgPhotoMiddle_003Ed__217))]
	public UniTask FadeInBgPhotoMiddle(string? path = null, Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeInBgPhotoMiddle_003Ed__217 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeInBgPhotoMiddle_003Ed__217>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFadeOutBgPhotoMiddle_003Ed__218))]
	public UniTask FadeOutBgPhotoMiddle(Action? callback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFadeOutBgPhotoMiddle_003Ed__218 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFadeOutBgPhotoMiddle_003Ed__218>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRemovePhotoAtOnce_003Ed__219))]
	public UniTask RemovePhotoAtOnce()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemovePhotoAtOnce_003Ed__219 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemovePhotoAtOnce_003Ed__219>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem GetSonUiParentForBackgroundUi(bool useFullscreenAdaptAnchor = false)
	{
		if (!useFullscreenAdaptAnchor)
		{
			return SonUi;
		}
		return FullscreenAdaptAnchor;
	}

	[AsyncStateMachine(typeof(_003CPreloadOpenBackgroundUi_003Ed__221))]
	public UniTask PreloadOpenBackgroundUi(TArray<string> uiNameArray, bool useFullscreenAdaptAnchor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadOpenBackgroundUi_003Ed__221 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiNameArray = uiNameArray;
		obj.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadOpenBackgroundUi_003Ed__221>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrePreloadOpenBackgroundUi_003Ed__222))]
	public UniTask PrePreloadOpenBackgroundUi(List<string> uiNameArray, bool useFullscreenAdaptAnchor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrePreloadOpenBackgroundUi_003Ed__222 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiNameArray = uiNameArray;
		obj.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrePreloadOpenBackgroundUi_003Ed__222>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBackgroundUi_003Ed__223))]
	public UniTask OpenBackgroundUi(string uiName, string spineName, bool needLoop = true, bool useFullscreenAdaptAnchor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBackgroundUi_003Ed__223 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiName = uiName;
		obj.spineName = spineName;
		obj.needLoop = needLoop;
		obj.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBackgroundUi_003Ed__223>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBackgroundUiForSeekSpine_003Ed__224))]
	public UniTask OpenBackgroundUiForSeekSpine(string uiName, TArray<SpineThingsInfo> spineArray, bool useFullscreenAdaptAnchor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBackgroundUiForSeekSpine_003Ed__224 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiName = uiName;
		obj.spineArray = spineArray;
		obj.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBackgroundUiForSeekSpine_003Ed__224>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayUiLevelSeq_003Ed__225))]
	public UniTask PlayUiLevelSeq(string seqName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUiLevelSeq_003Ed__225 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.seqName = seqName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUiLevelSeq_003Ed__225>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseBackgroundUiThis_003Ed__226))]
	public UniTask CloseBackgroundUiThis()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseBackgroundUiThis_003Ed__226 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseBackgroundUiThis_003Ed__226>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseWhichBackgroundUi_003Ed__227))]
	public UniTask CloseWhichBackgroundUi(PlotChildView sonUi)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseWhichBackgroundUi_003Ed__227 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sonUi = sonUi;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseWhichBackgroundUi_003Ed__227>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseSpineAnimation(string? str, float blendOutTime = 0f)
	{
		if (!string.IsNullOrEmpty(str))
		{
			if (SonUiInclude == null)
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:不存在的PlotView子界面，关闭失败", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				SonUiInclude.CloseSpineAnimation(str, blendOutTime);
			}
		}
	}

	public bool PlaySonUiSpine(string? spineName, bool needLoop = true, bool freeze = false, float duration = 0f)
	{
		if (string.IsNullOrEmpty(spineName))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:SpineName为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (SonUiInclude == null)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:不存在的PlotView子界面,已加入队列", default(ReadOnlySpan<(string, object)>));
			SpineQueueInfo spineQueueInfo = new SpineQueueInfo();
			spineQueueInfo.Name = spineName;
			spineQueueInfo.NeedLoop = needLoop;
			spineQueueInfo.Freeze = freeze;
			spineQueueInfo.MixDuration = 0f;
			SpineQueue?.Push(spineQueueInfo);
			return false;
		}
		return SonUiInclude.PlaySpineAnimation(spineName, needLoop, freeze, duration);
	}

	public void PlaySonUiSpineInArray(TArray<SpineThingsInfo> spineArray)
	{
		if (spineArray.Num() <= 0)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:spineArray为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (SonUiInclude == null)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:不存在的PlotView子界面,已加入队列", default(ReadOnlySpan<(string, object)>));
			for (int i = 0; i < spineArray.Num(); i++)
			{
				SpineThingsInfo spineThingsInfo = spineArray.Get(i);
				SpineQueueInfo spineQueueInfo = new SpineQueueInfo();
				spineQueueInfo.Name = spineThingsInfo.Name;
				spineQueueInfo.NeedLoop = spineThingsInfo.NeedLoop;
				SpineQueue?.Push(spineQueueInfo);
			}
		}
		else
		{
			for (int j = 0; j < spineArray.Num(); j++)
			{
				SonUiInclude.PlaySpineAnimation(spineArray.Get(j).Name, spineArray.Get(j).NeedLoop);
			}
		}
	}

	public void UpdateSpineForQte(float percentage)
	{
		if (SonUiInclude != null)
		{
			SonUiInclude.UpdateFrozenSpine(percentage);
		}
	}

	public void UpdateSpineForQteByName(string spineName, float percentage)
	{
		if (SonUiInclude != null)
		{
			SonUiInclude.UpdateFrozenSpineByName(spineName, percentage);
		}
	}

	public void ManualUpdateNiagara(List<string>? niagaraParamNames, float value)
	{
		if (niagaraParamNames != null && niagaraParamNames.Count != 0)
		{
			if (SonUiInclude == null)
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)46, "Ui预览图:不存在的PlotView子界面,已加入队列", default(ReadOnlySpan<(string, object)>));
			}
			SonUiInclude?.ManualUpdateNiagara(niagaraParamNames, value);
		}
	}

	public void RestoreFreezeSpine(string spineName, bool isLoop = false)
	{
		if (SonUiInclude == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)46, "Ui预览图:不存在的PlotView子界面,已加入队列", default(ReadOnlySpan<(string, object)>));
		}
		SonUiInclude?.RestoreFreezeSpine(spineName, isLoop);
	}

	public bool RegisterCallback(Action<string>? callback)
	{
		if (SonUiInclude == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)46, "Ui预览图:不存在的PlotView子界面", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SonUiInclude.FiniteSpineEndCallback = callback;
		return true;
	}

	private void DoSpineQueue()
	{
		if (SpineQueue == null || SonUiInclude == null)
		{
			return;
		}
		while (SpineQueue.Size > 0)
		{
			SpineQueueInfo front = SpineQueue.Front;
			if (front == null)
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:Queue播放但Spine队列异常", default(ReadOnlySpan<(string, object)>));
				break;
			}
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:Queue播放", new ReadOnlySpan<(string, object)>(("name", (object)front)));
			SonUiInclude.PlaySpineAnimation(front.Name, front.NeedLoop.Value, front.Freeze, front.MixDuration);
			SpineQueue.Pop();
		}
	}

	private PlotChildView? FindSonViewInMap(string str)
	{
		if (SonUiIncludeMap == null)
		{
			return null;
		}
		if (SonUiIncludeMap.TryGetValue(str, out PlotChildView value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", str);
			buffer[1] = ("son", value);
			instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:FindSonViewInMap 找到对应的预制体", (ReadOnlySpan<(string, object)>)buffer);
			return value;
		}
		return null;
	}

	private void DeleteSonViewInMap(PlotChildView childView)
	{
		if (SonUiIncludeMap == null)
		{
			return;
		}
		string text = null;
		foreach (KeyValuePair<string, PlotChildView> item in SonUiIncludeMap)
		{
			if (childView == item.Value)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("key", item.Key);
				buffer[1] = ("son", item.Value);
				instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:DeleteSonViewInMap 找到对应的预制体", (ReadOnlySpan<(string, object)>)buffer);
				text = item.Key;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			SonUiIncludeMap.Remove(text);
		}
	}

	public void SetIconBySequence(bool bShow, UTexture2D texture, BP_KuroMasterSeqEvent_C obj)
	{
		if (bShow)
		{
			TickIconAlpha = true;
			EventObject = obj;
			UUITexture? widgetMiddle = WidgetMiddle;
			if (widgetMiddle != null)
			{
				((UUITextureBase)widgetMiddle).SetTexture((UTexture)(object)texture);
			}
			UUITexture? widgetMiddle2 = WidgetMiddle;
			if (widgetMiddle2 != null)
			{
				((UUIItem)widgetMiddle2).SetUIActive(true);
			}
			UUISprite? bgWidgetMiddle = BgWidgetMiddle;
			if (bgWidgetMiddle != null)
			{
				((UUIItem)bgWidgetMiddle).SetUIActive(true);
			}
		}
		else
		{
			TickIconAlpha = false;
			EventObject = null;
			SetTextureByPath("/Game/Aki/UI/UIResources/Common/Image/T_CommonDefault_UI.T_CommonDefault_UI", WidgetMiddle);
			UUITexture? widgetMiddle3 = WidgetMiddle;
			if (widgetMiddle3 != null)
			{
				((UUIItem)widgetMiddle3).SetUIActive(false);
			}
			UUISprite? bgWidgetMiddle2 = BgWidgetMiddle;
			if (bgWidgetMiddle2 != null)
			{
				((UUIItem)bgWidgetMiddle2).SetUIActive(false);
			}
		}
	}

	private void TickDebugInfo()
	{
		bool shouldShowDebugInfoOnView = PlotModel.Instance.ShouldShowDebugInfoOnView;
		UUIText text = GetText(42);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(shouldShowDebugInfoOnView);
			if (shouldShowDebugInfoOnView)
			{
				string currentSequenceDebugInfo = SequenceController.Instance.GetCurrentSequenceDebugInfo();
				text.SetText(currentSequenceDebugInfo, true);
			}
		}
	}
}
