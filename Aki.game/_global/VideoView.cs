using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VideoView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseMeInternalAsync_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoView _003C_003E4__this;

		private bool? _003CbRemain_003E5__2;

		private bool _003CneedWaitNextFrame_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Expected Obj, but got Unknown
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Expected Obj, but got Unknown
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoView videoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e8;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0288;
				}
				UniTask val2;
				if (!videoView.IsClosingInternal)
				{
					videoView.IsClosingInternal = true;
					IVideoParamHub videoParamHub = videoView.OpenParam as IVideoParamHub;
					_003CbRemain_003E5__2 = videoParamHub?.RemainViewWhenEnd;
					Log.Instance.Info((ELogModule)136, (ELogAuthor)39, "开始关闭VideoView", new ReadOnlySpan<(string, object)>(("bRemain", (object)_003CbRemain_003E5__2)));
					if (videoView.PlayStateTimeCheckHandle != null)
					{
						Log.Instance.Info((ELogModule)136, (ELogAuthor)39, "MediaPlayer还在倒计时检查状态中,提前移除TimeTimer", default(ReadOnlySpan<(string, object)>));
						videoView.PlayStateTimeCheckHandle.Remove();
						videoView.PlayStateTimeCheckHandle = null;
					}
					if (videoView.PlayStateFrameCheckHandle != null)
					{
						Log.Instance.Info((ELogModule)136, (ELogAuthor)39, "MediaPlayer还在倒计时检查状态中,提前移除FrameTimer", default(ReadOnlySpan<(string, object)>));
						videoView.PlayStateFrameCheckHandle.Remove();
						videoView.PlayStateFrameCheckHandle = null;
					}
					if (videoView.PlayLerpHandle != null)
					{
						videoView.PlayLerpHandle.Remove();
						videoView.PlayLerpHandle = null;
					}
					if (_003CbRemain_003E5__2 != true && videoView.TryGetEndFadeInScreenType(videoParamHub, out var screenType))
					{
						videoView.RunningState = false;
						PlotModel.Instance.IsFadeIn = true;
						PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
						_003CneedWaitNextFrame_003E5__3 = !videoView.HasSeamlessReleasedTimeDilation;
						val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "VideoView_OpenBlackScreen", 0, screenType);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseMeInternalAsync_003Ed__85>(ref val, ref this);
							return;
						}
						goto IL_01e8;
					}
					goto IL_02a4;
				}
				goto end_IL_000e;
				IL_0288:
				val.GetResult();
				goto IL_028f;
				IL_01e8:
				val.GetResult();
				if (_003CneedWaitNextFrame_003E5__3)
				{
					UniTaskCompletionSource nextFrameTcs = new UniTaskCompletionSource();
					TimerSystem.RealTimeInstance.Next((TTimerAction)((float _) =>
					{
						nextFrameTcs.TrySetResult();
					}), (Stat)null, (string)null);
					val2 = nextFrameTcs.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseMeInternalAsync_003Ed__85>(ref val, ref this);
						return;
					}
					goto IL_0288;
				}
				goto IL_028f;
				IL_02a4:
				if (!videoView.HasTriggerBlendOut)
				{
					videoView.RenderSetup(isApply: false);
					videoView.TryExecuteBlendAnim();
				}
				videoView.SetBackgroundColorOut();
				if (_003CbRemain_003E5__2 == true)
				{
					videoView.CleanVideo();
					videoView.IsNoPauseSeqTransition = false;
					VideoLauncher.RemoveNoPauseSeqWaitTag();
					videoView.ReleaseSeamlessEndTimeDilationTag();
					((videoView.OpenParam as IVideoParamHub)?.VideoCloseCb)?.Invoke();
				}
				else
				{
					if (!videoView.IsViewClosed)
					{
						videoView.CloseMe();
					}
					videoView.IsViewClosed = true;
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.CG);
				}
				goto end_IL_000e;
				IL_028f:
				if (!videoView.IsDestroyOrDestroying && !videoView.IsViewClosed)
				{
					goto IL_02a4;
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
	private struct _003COnBeforeStartAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoView _003C_003E4__this;

		private IVideoParamHub _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoView videoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (videoView.TryInitializeCgTexture())
				{
					_003Cparam_003E5__2 = videoView.OpenParam as IVideoParamHub;
					UniTask val2 = videoView.PrepareVisualResourcesAsync(_003Cparam_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
				videoView.InitializeSkip();
				UMediaTexture mediaTexture = videoView.InitializeMediaPlayer();
				videoView.ClearCaptionLines();
				videoView.ApplyPlaybackConfig(_003Cparam_003E5__2);
				videoView.ApplyBackgroundColor(mediaTexture, _003Cparam_003E5__2);
				videoView.InitializeAspectTransition();
				videoView.ResetPlaybackState();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoView videoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				if (!(videoView.BlackBorderFadeOutTime <= 0f) && videoView.HasTriggerBlendOut)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					PlotModel.Instance.PlotAspectTransformView.ManualBlendOut(videoView.BlackBorderFadeOutTime, videoView.BlendOutRatio, () =>
					{
						promise.TrySetResult();
					});
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoView videoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				VideoView videoView2 = _003C_003E4__this;
				if (videoView.HasChangeColor)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					videoView.SetUiActive(visibility: false);
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						videoView2.SetUiActive(visibility: true);
						promise.TrySetResult();
					}), 100f, (Stat)null, (string)null, true, 1f);
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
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
	private struct _003CPrepareVisualResourcesAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IVideoParamHub param;

		public VideoView _003C_003E4__this;

		private UniTask _003CreplaceMaterialTask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoView videoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0147;
					}
					float num2 = (param?.Mp4FadeOutTime).GetValueOrDefault() * 1000f;
					float num3 = (param?.BlackBorderFadeOutTime).GetValueOrDefault() * 1000f;
					_003CreplaceMaterialTask_003E5__2 = videoView.LoadReplaceMaterialAsync(param);
					if (!(num2 > 0f) && !(num3 > 0f))
					{
						goto IL_00f3;
					}
					UniTask val2 = PlotController.Instance.CreateAspectTransformView();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareVisualResourcesAsync_003Ed__61>(ref val, ref this);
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
				goto IL_00f3;
				IL_0147:
				val.GetResult();
				goto end_IL_000e;
				IL_00f3:
				val = _003CreplaceMaterialTask_003E5__2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareVisualResourcesAsync_003Ed__61>(ref val, ref this);
					return;
				}
				goto IL_0147;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CreplaceMaterialTask_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CreplaceMaterialTask_003E5__2 = default;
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

	private const string SeamlessEndTimeDilationTag = "VideoView.SeamlessEnd";

	private const string SubtitleVoiceEvent = "play_external_vo_video_subtitle_level_b";

	private const string SubtitleVoiceExternalSourceName = "vo_video_subtitle_level_b";

	private const int VIDEO_SOUND_SYNC_MIN_DELAY_MS = 200;

	private UUITexture? CgTexture;

	private UMediaPlayer? MediaPlayer;

	private UUIButtonComponent? SkipButton;

	private PlotSkipComponent? SkipComp;

	private int LoadHandle = -1;

	private string? VideoName;

	private FTimespan? VideoPauseTime;

	private float SourceLength;

	private bool RunningState;

	private bool IsPlayToEnd;

	private bool HasHandledVideoEnd;

	private bool IsViewClosed = true;

	private bool IsClosingInternal;

	private List<VideoSubtitle>? CaptionDataList;

	private List<VideoQteConfig>? QteDataList;

	private readonly EVideoView[] CaptionLineComponents = new EVideoView[2]
	{
		EVideoView.CaptionText,
		EVideoView.CaptionText2
	};

	private readonly VideoSubtitle?[] CaptionLines = new VideoSubtitle[2];

	private readonly HashSet<CommonQteContextBase> CurrentQte = new HashSet<CommonQteContextBase>();

	private TimerHandle? CaptionTimerId;

	private List<VideoSoundPlay> VideoSoundPlays = new List<VideoSoundPlay>();

	private List<PendingVideoSound> PendingVideoSounds = new List<PendingVideoSound>();

	private readonly List<int> SubtitleVoicePlays = new List<int>();

	private TimerHandle? PlayStateTimeCheckHandle;

	private TimerHandle? PlayStateFrameCheckHandle;

	private TimerHandle? PlayLerpHandle;

	private TimerHandle? SeamlessEndDelayHandle;

	private float LerpFullTime = 4000f;

	private float LerpWaitTime = 1000f;

	private float LerpNowTime;

	private bool IsLerp;

	private float NowAspect;

	private float LastAspect;

	private Nullable BackgroundColor = (EMovieBackgroundType)1;

	protected float Mp4FadeOutTime;

	protected float Mp4FadeInTime;

	protected float BlackBorderFadeOutTime;

	private float BlendOutRatio;

	private bool HasTriggerBlendOut;

	private bool HasChangeColor;

	private bool HasSeamlessReleasedTimeDilation;

	private bool IsNoPauseSeqTransition;

	public void SetSkipButtonVisible(bool visible)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (SkipComp != null)
		{
			SkipComp.EnableSkipButton(visible);
			return;
		}
		UUIButtonComponent? skipButton = SkipButton;
		if (skipButton != null)
		{
			((ULGUIBehaviour)skipButton).RootUIComp.Get().SetUIActive(visible);
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__48))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? rootItem = GetRootItem();
		ULGUICanvas val = ((rootItem != null) ? rootItem.GetRenderCanvas() : null);
		if (val != null && val != val.GetRootCanvas())
		{
			val.bPostTickUpdate = true;
		}
	}

	protected override void OnAddEventListener()
	{
		Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ResumeVideo);
		Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)0, (Action)PauseVideo);
		EventSystem.Instance.Add<IVideoParamHub>(EEventName.PlayVideo, OnPlayVideo);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnUiViewPortSizeChanged);
		EventSystem.Instance.Add(EEventName.PlotSequenceEnd, (Action)OnPlotSequenceEnd);
		EventSystem.Instance.Add(EEventName.PlotSequenceEnded, (Action)OnPlotSequenceEnded);
	}

	protected override void OnBeforeShow()
	{
		if (IsNoPauseSeqTransition)
		{
			if (!SequenceModel.Instance.IsPlaying)
			{
				Mp4FadeInTime = 0f;
				IsNoPauseSeqTransition = false;
				VideoLauncher.RemoveNoPauseSeqWaitTag();
			}
			else
			{
				CancelPerformanceLimit();
			}
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__52))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		GetRootItem().SetAlpha((float)((!IsNoPauseSeqTransition && !(Mp4FadeInTime > 0f)) ? 1 : 0));
		EventSystem.Instance.Emit(EEventName.VideoViewShow);
		LoadModeManager.Instance.SetLoadModeByReason((ELoadMode)4, (ELoadModeReason)2);
		IsViewClosed = false;
		OnShowVideo();
	}

	protected override void OnTick(float delta)
	{
		if (RunningState)
		{
			TickPlayback();
		}
		TickAspectTransition(delta);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.VideoViewHide, IsPlayToEnd);
		foreach (CommonQteContextBase item in CurrentQte)
		{
			CommonQteController.Instance.StopQte(item.HandleId);
		}
		CurrentQte.Clear();
		LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)2);
		SetSkipButtonVisible(visible: false);
		GameModeModel.Instance.Mp4FadeInScreenColor = null;
		GameModeModel.Instance.Mp4FadeOutScreenColor = null;
		BackgroundColor = null;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__56))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRemoveEventListener()
	{
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)ResumeVideo);
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)0, (Action)PauseVideo);
		EventSystem.Instance.Remove<IVideoParamHub>(EEventName.PlayVideo, OnPlayVideo);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnUiViewPortSizeChanged);
		EventSystem.Instance.Remove(EEventName.PlotSequenceEnd, (Action)OnPlotSequenceEnd);
		EventSystem.Instance.Remove(EEventName.PlotSequenceEnded, (Action)OnPlotSequenceEnded);
	}

	protected override void OnBeforeDestroy()
	{
		if (!IsViewClosed)
		{
			RenderSetup(isApply: false);
			TryExecuteBlendAnim();
		}
		CleanVideo();
		((OpenParam as IVideoParamHub)?.VideoCloseCb)?.Invoke();
	}

	protected override void OnAfterDestroy()
	{
		if (HasTriggerBlendOut)
		{
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("VideoView.TriggerBlendOut");
		}
		IsNoPauseSeqTransition = false;
		VideoLauncher.RemoveNoPauseSeqWaitTag();
		ReleaseSeamlessEndTimeDilationTag();
	}

	private bool TryInitializeCgTexture()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetButton(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
		CgTexture = (UUITexture?)(object)((componentByClass is UUITexture) ? componentByClass : null);
		if (CgTexture != null)
		{
			return true;
		}
		Log.Instance.Error((ELogModule)136, (ELogAuthor)39, "获取CgTexture异常！！", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	[AsyncStateMachine(typeof(_003CPrepareVisualResourcesAsync_003Ed__61))]
	private UniTask PrepareVisualResourcesAsync(IVideoParamHub? param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareVisualResourcesAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareVisualResourcesAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask LoadReplaceMaterialAsync(IVideoParamHub? param)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		string replaceMaterialPath = VideoUtils.GetReplaceMaterialPath(param?.ProgramSpecialConfigs, param?.ProgramSpecialConfig);
		if (string.IsNullOrEmpty(replaceMaterialPath))
		{
			return UniTask.CompletedTask;
		}
		UniTaskCompletionSource promise = new UniTaskCompletionSource();
		PlotAssetManager plotAssetManager = PreloadModelNew.Instance?.PlotAssetManager;
		if (plotAssetManager != null)
		{
			plotAssetManager.GetAsset<UMaterialInterface>(replaceMaterialPath, (Action<UMaterialInterface?, string>)((UMaterialInterface? material, string _) =>
			{
				OnReplaceMaterialLoaded(material, promise);
			}));
		}
		else
		{
			ResourceSystem.Instance.LoadAsync<UMaterialInterface>(replaceMaterialPath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
			{
				OnReplaceMaterialLoaded(material, promise);
			}), (EResourceLoadPriority)102, MemoryTag);
		}
		return promise.Task;
	}

	private void OnReplaceMaterialLoaded(UMaterialInterface? material, UniTaskCompletionSource promise)
	{
		if (ObjectUtils.IsValid((UObject)(object)CgTexture) && ObjectUtils.IsValid((UObject)(object)material))
		{
			((UUIBatchGeometryRenderable)CgTexture).SetCustomUIMaterial(material);
		}
		promise.TrySetResult();
	}

	private void InitializeSkip()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ClearSkip();
		SkipButton = GetButton(1);
		((ULGUIBehaviour)SkipButton).RootUIComp.Get().SetUIActive(false);
		IVideoParamHub obj = OpenParam as IVideoParamHub;
		if (obj != null && obj.SkipType == EVideoSkipType.Normal)
		{
			InitializeNormalSkip();
		}
		else
		{
			InitializePlotSkip();
		}
	}

	private void InitializeNormalSkip()
	{
		SkipButton.OnClickCallBack.Bind((Action)OnSkipCg);
		SetSkipButtonVisible(visible: false);
	}

	private void InitializePlotSkip()
	{
		SkipComp = new PlotSkipComponent(SkipButton, OnSkipCg, null, this);
		SkipComp.AddEventListener();
		SetSkipButtonVisible(visible: false);
	}

	private UMediaTexture InitializeMediaPlayer()
	{
		UTexture texture = ((UUITextureBase)CgTexture).GetTexture();
		UMediaTexture val = (UMediaTexture)(object)((texture is UMediaTexture) ? texture : null);
		val.AutoClear = false;
		MediaPlayer = ((val != null) ? val.GetMediaPlayer() : null);
		if (MediaPlayer == null)
		{
			Log.Instance.Error((ELogModule)136, (ELogAuthor)39, "获取MediaPlayer异常！！", default(ReadOnlySpan<(string, object)>));
		}
		return val;
	}

	private void ApplyPlaybackConfig(IVideoParamHub? param)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		BackgroundColor = null;
		IsNoPauseSeqTransition = VideoLauncher.HasNoPauseSeqTimeDilationTag && VideoUtils.HasNoPauseSeq(param?.ProgramSpecialConfigs);
		Mp4FadeOutTime = (param?.Mp4FadeOutTime).GetValueOrDefault() * 1000f;
		Mp4FadeInTime = (param?.Mp4FadeInTime).GetValueOrDefault() * 1000f;
		BlackBorderFadeOutTime = (param?.BlackBorderFadeOutTime).GetValueOrDefault() * 1000f;
		if (param?.Mp4BlendAnim != null)
		{
			PlotBlendController instance = PlotBlendController.Instance;
			SetBlendAnim? mp4BlendAnim = param.Mp4BlendAnim;
			VideoData videoDataConf = param.VideoDataConf;
			instance.SetupInfo(mp4BlendAnim, videoDataConf.CgName);
		}
	}

	private void ApplyBackgroundColor(UMediaTexture mediaTexture, IVideoParamHub? param)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		if (GameModeModel.Instance.Mp4FadeInScreenColor.HasValue)
		{
			BackgroundColor = GameModeModel.Instance.Mp4FadeInScreenColor;
		}
		else
		{
			Nullable val;
			if (param == null)
			{
				val = null;
			}
			else
			{
				IMovieBackgroundFadeData? backgroundColor = param.BackgroundColor;
				val = ((backgroundColor != null) ? new Nullable(backgroundColor.FadeInBackgroundType) : ((Nullable)null));
			}
			BackgroundColor = (EMovieBackgroundType)(((Nullable)val) ?? 1);
		}
		Nullable val2 = null;
		Nullable backgroundColor2 = BackgroundColor;
		if (backgroundColor2.HasValue)
		{
			EMovieBackgroundType valueOrDefault = backgroundColor2.GetValueOrDefault();
			if ((int)valueOrDefault == 0)
			{
				val2 = new FLinearColor(1f, 1f, 1f, 1f);
				goto IL_00d2;
			}
			if ((int)valueOrDefault == 1)
			{
			}
		}
		val2 = new FLinearColor(0f, 0f, 0f, 1f);
		goto IL_00d2;
		IL_00d2:
		HasChangeColor = !((object)mediaTexture.ClearColor/*cast due to constrained. prefix*/).Equals((object?)val2);
		mediaTexture.ClearColor = val2.Value;
	}

	private void InitializeAspectTransition()
	{
		float num = UiLayer.Instance.UiRootItem.GetWidth() / UiLayer.Instance.UiRootItem.GetHeight();
		if (PlotModel.Instance.LastPlotAspect != -1f && num > 1f)
		{
			LastAspect = PlotModel.Instance.LastPlotAspect;
			if ((double)LastAspect < 2.3)
			{
				LastAspect = num;
			}
			SetAspect(LastAspect);
		}
		LerpFullTime = ConfigCommonParamById.GetIntConfig("VideoViewLerpFullTime") ?? 4000;
		LerpWaitTime = ConfigCommonParamById.GetIntConfig("VideoViewLerpWaitTime") ?? 1000;
	}

	private void ResetPlaybackState()
	{
		GetRootItem().SetAlpha((float)((!IsNoPauseSeqTransition && !(Mp4FadeInTime > 0f)) ? 1 : 0));
		CurrentQte.Clear();
		HasTriggerBlendOut = false;
		HasHandledVideoEnd = false;
		IsClosingInternal = false;
		RemoveSeamlessEndDelayHandle();
	}

	private void SetAspect(float videoAspect)
	{
		float num = UiLayer.Instance.UiRootItem.GetWidth() / UiLayer.Instance.UiRootItem.GetHeight();
		if (videoAspect < num)
		{
			float width = UiLayer.Instance.UiRootItem.GetHeight() * videoAspect;
			((UUIItem)CgTexture).SetWidth(width);
			((UUIItem)CgTexture).SetHeight(UiLayer.Instance.UiRootItem.GetHeight());
		}
		else if (videoAspect > num)
		{
			float height = UiLayer.Instance.UiRootItem.GetWidth() / videoAspect;
			((UUIItem)CgTexture).SetHeight(height);
			((UUIItem)CgTexture).SetWidth(UiLayer.Instance.UiRootItem.GetWidth());
		}
		else
		{
			((UUIItem)CgTexture).SetWidth(UiLayer.Instance.UiRootItem.GetWidth());
			((UUIItem)CgTexture).SetHeight(UiLayer.Instance.UiRootItem.GetHeight());
		}
	}

	private void CleanVideo()
	{
		ClearPlaybackResources();
		ClearAudio();
		ClearCaptionLines();
		ClearSkip();
	}

	private void ClearPlaybackResources()
	{
		if (CaptionTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CaptionTimerId);
			CaptionTimerId = null;
		}
		if (LoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadHandle);
			LoadHandle = -1;
		}
		VideoName = null;
		UnbindMediaPlayerDelegates();
		if (ObjectUtils.IsValid((UObject)(object)CgTexture))
		{
			UTexture texture = ((UUITextureBase)CgTexture).GetTexture();
			((UMediaTexture)((texture is UMediaTexture) ? texture : null)).AutoClear = true;
		}
		UMediaPlayer? mediaPlayer = MediaPlayer;
		if (mediaPlayer != null)
		{
			mediaPlayer.Close();
		}
		MediaPlayer = null;
		CaptionDataList = null;
		VideoPauseTime = null;
		RunningState = false;
		RemoveSeamlessEndDelayHandle();
	}

	private void UnbindMediaPlayerDelegates()
	{
		UMediaPlayer? mediaPlayer = MediaPlayer;
		if (mediaPlayer != null)
		{
			mediaPlayer.OnEndReached.Remove((Action)OnVideoEnd);
		}
		UMediaPlayer? mediaPlayer2 = MediaPlayer;
		if (mediaPlayer2 != null)
		{
			mediaPlayer2.OnMediaOpened.Remove((Action<string>)OnMediaOpen);
		}
		UMediaPlayer? mediaPlayer3 = MediaPlayer;
		if (mediaPlayer3 != null)
		{
			mediaPlayer3.OnMediaOpenFailed.Remove((Action<string>)OnVideoOpenFailed);
		}
	}

	private bool TryUnbindIfInvalid(string source)
	{
		if (!IsDestroyOrDestroying && ObjectUtils.IsValid((UObject)(object)CgTexture))
		{
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("source", source);
		buffer[1] = ("视频名称", VideoName);
		buffer[2] = ("IsDestroyOrDestroying", IsDestroyOrDestroying);
		instance.Warn((ELogModule)136, (ELogAuthor)75, "失效的VideoView收到MediaPlayer回调,自解绑", (ReadOnlySpan<(string, object)>)buffer);
		UnbindMediaPlayerDelegates();
		VideoName = null;
		RunningState = false;
		return true;
	}

	private void ClearAudio()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPlayToEnd)
		{
			foreach (VideoSoundPlay videoSoundPlay in VideoSoundPlays)
			{
				AudioSystem.Instance.ExecuteAction(videoSoundPlay.Handle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
			StopAllSubtitleVoices();
		}
		VideoSoundPlays.Clear();
		PendingVideoSounds.Clear();
		SubtitleVoicePlays.Clear();
		AudioSystem.Instance.SetState("plot_video", "none", true);
	}

	private void ClearSkip()
	{
		SetSkipButtonVisible(visible: false);
		SkipComp?.OnClear();
		SkipComp?.RemoveEventListener();
		UUIButtonComponent? skipButton = SkipButton;
		if (skipButton != null)
		{
			((FScriptDelegate)skipButton.OnClickCallBack).Unbind();
		}
		SkipComp = null;
		SkipButton = null;
	}

	private void OnSkipCg()
	{
		if (OpenParam is IVideoParamHub { SkipType: EVideoSkipType.Normal, SkipCallback: var skipCallback })
		{
			skipCallback?.Invoke();
		}
		else
		{
			FlowController.Instance.BackgroundFlow("UI点击跳过(VideoView)");
		}
	}

	private void OnPlayVideo(IVideoParamHub param)
	{
		OpenParam = param;
		InitializeSkip();
		UMediaTexture mediaTexture = InitializeMediaPlayer();
		ClearCaptionLines();
		ApplyPlaybackConfig(param);
		ApplyBackgroundColor(mediaTexture, param);
		InitializeAspectTransition();
		ResetPlaybackState();
		IsViewClosed = false;
		OnShowVideo();
	}

	private void OnUiViewPortSizeChanged()
	{
		if (RunningState && !IsViewClosed && MediaPlayer != null && CgTexture != null && VideoName != null)
		{
			SizeSelfAdaption();
			BlendOutRatio = ((UUIItem)CgTexture).GetWidth() / ((UUIItem)CgTexture).GetHeight();
		}
	}

	private void ResumeVideo()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		RunningState = true;
		if ((UnrealScriptStructProxy)(object)VideoPauseTime != (UnrealScriptStructProxy)null)
		{
			if ((int)Info.Instance.PlatformType != 2 && (int)Info.Instance.PlatformType != 10 && (int)Info.Instance.PlatformType != 8)
			{
				UMediaPlayer? mediaPlayer = MediaPlayer;
				if (mediaPlayer != null)
				{
					mediaPlayer.Seek(ref VideoPauseTime);
				}
			}
			UMediaPlayer? mediaPlayer2 = MediaPlayer;
			if (mediaPlayer2 != null)
			{
				mediaPlayer2.Play();
			}
			VideoPauseTime = null;
		}
		if (VideoName != null && !((UnrealScriptStructProxy)(object)VideoPauseTime == (UnrealScriptStructProxy)null))
		{
			Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[VideoView] ResumeVideo 当前只绑定返回应用，全部音频已在CPP的返回应用时处理，跳过此处的音频 Resume", default(ReadOnlySpan<(string, object)>));
			if (CaptionTimerId != null && TimerSystem.GameplayTimeInstance.IsPause(CaptionTimerId))
			{
				TimerSystem.GameplayTimeInstance.Resume(CaptionTimerId);
			}
		}
	}

	private void PauseVideo()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		UMediaPlayer? mediaPlayer = MediaPlayer;
		VideoPauseTime = ((mediaPlayer != null) ? mediaPlayer.GetTime() : null);
		RunningState = false;
		if ((int)Info.Instance.PlatformType != 2 && (int)Info.Instance.PlatformType != 10 && (int)Info.Instance.PlatformType != 8)
		{
			UMediaPlayer? mediaPlayer2 = MediaPlayer;
			if (mediaPlayer2 != null)
			{
				mediaPlayer2.Pause();
			}
		}
		if (!string.IsNullOrEmpty(VideoName) && VideoSoundPlays.Count != 0)
		{
			Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[VideoView] PauseVideo 当前只绑定切换后台，全部音频已在CPP的切换后台时处理，跳过此处的音频 Pause", default(ReadOnlySpan<(string, object)>));
			if (CaptionTimerId != null && !TimerSystem.GameplayTimeInstance.IsPause(CaptionTimerId))
			{
				TimerSystem.GameplayTimeInstance.Pause(CaptionTimerId, (string)null);
			}
		}
	}

	private void CloseMeInternal()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CloseMeInternalAsync());
	}

	[AsyncStateMachine(typeof(_003CCloseMeInternalAsync_003Ed__85))]
	private UniTask CloseMeInternalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseMeInternalAsync_003Ed__85 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseMeInternalAsync_003Ed__85>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryGetEndFadeInScreenType(IVideoParamHub? param, out EFadeInScreenShowType screenType)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		screenType = (EFadeInScreenShowType)1;
		if (!HasTriggerBlendOut)
		{
			FlowContext? currentContext = FlowController.Instance.GetCurrentContext();
			if (currentContext == null || !currentContext.IsBackground)
			{
				object obj;
				if (param == null)
				{
					obj = null;
				}
				else
				{
					IPlayMovieEndFadeInScreen? endFadeInScreen = param.EndFadeInScreen;
					obj = ((endFadeInScreen != null) ? endFadeInScreen.FadeInConfig : null);
				}
				IPlayMovieEndFadeInScreenBlack val = (IPlayMovieEndFadeInScreenBlack)obj;
				if (val == null)
				{
					return false;
				}
				if ((int)((IPlayMovieEndFadeInScreenBase)val).Type == 0)
				{
					screenType = (EFadeInScreenShowType)(int)val.ScreenType;
					return true;
				}
				Log.Instance.Error((ELogModule)136, (ELogAuthor)119, "PlayMovie EndFadeInScreen 配置类型不支持", new ReadOnlySpan<(string, object)>(("type", (object)((IPlayMovieEndFadeInScreenBase)val).Type)));
				return false;
			}
		}
		return false;
	}

	private void HandleVideoEnd(string source, float? playTime = null)
	{
		if (!HasHandledVideoEnd)
		{
			HasHandledVideoEnd = true;
			IsPlayToEnd = true;
			UMediaPlayer? mediaPlayer = MediaPlayer;
			if (mediaPlayer != null)
			{
				mediaPlayer.OnEndReached.Remove((Action)OnVideoEnd);
			}
			CloseMeInternal();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("视频名称", VideoName);
			buffer[1] = ("source", source);
			buffer[2] = ("playTime", playTime);
			instance.Info((ELogModule)136, (ELogAuthor)28, "视频播放结束", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnVideoEnd()
	{
		if (!TryUnbindIfInvalid("OnEndReached"))
		{
			IVideoParamHub obj = OpenParam as IVideoParamHub;
			if (obj != null && obj.SeamlessEndOnTick == true)
			{
				DelaySeamlessEndAfterTimeDilationRelease("OnEndReachedDelayFrame");
			}
			else
			{
				HandleVideoEnd("OnEndReached");
			}
		}
	}

	private void OnVideoOpenFailed(string _)
	{
		if (!TryUnbindIfInvalid("OnMediaOpenFailed"))
		{
			Log.Instance.Error((ELogModule)136, (ELogAuthor)39, "视频文件打开失败,可能需要修复修复系统文件", default(ReadOnlySpan<(string, object)>));
			CloseMeInternal();
		}
	}

	private void OnShowVideo()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		if (VideoName != null)
		{
			Log.Instance.Error((ELogModule)136, (ELogAuthor)39, "必须等上个视频放完才能放下一个", default(ReadOnlySpan<(string, object)>));
			CloseMeInternal();
			return;
		}
		if (OpenParam == null)
		{
			Log.Instance.Error((ELogModule)136, (ELogAuthor)39, "事件被错误触发了", new ReadOnlySpan<(string, object)>(("名称", (object)EEventName.ShowVideo)));
			CloseMeInternal();
			return;
		}
		VideoData videoData = (OpenParam as IVideoParamHub).VideoDataConf;
		float aspect = videoData.Aspect;
		float num = UiLayer.Instance.UiRootItem.GetWidth() / UiLayer.Instance.UiRootItem.GetHeight();
		float lastPlotAspect = PlotModel.Instance.LastPlotAspect;
		int lastPlotColor = PlotModel.Instance.LastPlotColor;
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.FlowAdaptation);
		if (num > 1f && lastPlotAspect != -1f && (double)aspect > 2.3 != (double)lastPlotAspect > 2.3 && lastPlotColor == 0 && BackgroundColor == (Nullable)0 && currentValue.HasValue)
		{
			NowAspect = aspect;
			if ((double)NowAspect < 2.3)
			{
				NowAspect = num;
			}
			IsLerp = true;
			LerpNowTime = 0f;
			PlayLerpHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				PlayLerpHandle = null;
				PlayVideo(videoData);
			}), LerpFullTime, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			PlayVideo(videoData);
		}
	}

	private void PlayVideo(VideoData videoData)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.NeedOpenBlackScreenWhenTeleportDungeon)
		{
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "PlayVideo_" + videoData.CgName, null, 1f, (object)(EFadeInScreenShowType)((GameModeModel.Instance.Mp4FadeOutScreenColor != (Nullable)0) ? 1 : 0), false, false, null, true);
		}
		RenderSetup(isApply: true);
		IsLerp = false;
		TTimerAction val2 = default;
		LoadHandle = ResourceSystem.Instance.LoadAsync<UMediaSource>(videoData.CgFile, (Action<UMediaSource, string>)((UMediaSource? mediaSource, string _) =>
		{
			//IL_0452: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Expected Obj, but got Unknown
			//IL_041a: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0422: Expected Obj, but got Unknown
			//IL_0427: Expected Obj, but got Unknown
			LoadHandle = -1;
			if (mediaSource == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("配置名称", videoData.CgName);
				buffer2[1] = ("视频路径", videoData.CgFile);
				instance2.Error((ELogModule)136, (ELogAuthor)39, "mediaSource加载失败", (ReadOnlySpan<(string, object)>)buffer2);
				CloseMeInternal();
			}
			else
			{
				VideoName = videoData.CgName;
				ClearCaptionLines();
				IVideoParamHub obj = OpenParam as IVideoParamHub;
				bool flag = !GameModeModel.Instance.PlayTravelMp4 && (PlotModel.Instance.IsGmCanSkip || videoData.CanSkip);
				if (obj != null && obj.SkipType == EVideoSkipType.Normal)
				{
					SetSkipButtonVisible(flag);
				}
				else
				{
					FlowController.Instance.EnableSkip(flag);
				}
				CaptionDataList = new List<VideoSubtitle>(VideoConfig.Instance.GetVideoCaptions(VideoName, LanguageSystem.Instance.PackageAudio));
				CaptionDataList.Sort((VideoSubtitle a, VideoSubtitle b) => b.ShowMoment.CompareTo(a.ShowMoment));
				QteDataList = new List<VideoQteConfig>(VideoConfig.Instance.GetVideoQte(VideoName, LanguageSystem.Instance.PackageAudio));
				QteDataList.Sort((VideoQteConfig a, VideoQteConfig b) => b.ShowMoment.CompareTo(a.ShowMoment));
				UnbindMediaPlayerDelegates();
				MediaPlayer.OnEndReached.Add((Action)OnVideoEnd);
				MediaPlayer.OnMediaOpened.Add((Action<string>)OnMediaOpen);
				MediaPlayer.OnMediaOpenFailed.Add((Action<string>)OnVideoOpenFailed);
				bool flag2 = PreloadModelNew.Instance.PlotAssetManager.HasPreloadVideo(videoData.CgFile);
				if (flag2)
				{
					if (MediaPlayer.Play())
					{
						OnMediaOpen(null);
					}
					else
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("配置名称", videoData.CgName);
						buffer3[1] = ("视频路径", videoData.CgFile);
						instance3.Warn((ELogModule)136, (ELogAuthor)39, "预加载的视频播放失败，等待Open回调", (ReadOnlySpan<(string, object)>)buffer3);
					}
				}
				else
				{
					MediaPlayer.PlayOnOpen = false;
					if (!MediaPlayer.OpenSource(mediaSource))
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
						buffer4[0] = ("配置名称", videoData.CgName);
						buffer4[1] = ("视频路径", videoData.CgFile);
						buffer4[2] = ("hasPreload", flag2);
						instance4.Error((ELogModule)136, (ELogAuthor)39, "打开视频失败", (ReadOnlySpan<(string, object)>)buffer4);
						CloseMeInternal();
						return;
					}
				}
				AudioSystem.Instance.SetState("plot_video", "playing", true);
				EventSystem.Instance.Emit(EEventName.VideoStart, VideoName);
				int frameTime = Time.Instance.Frame;
				VideoView videoView = this;
				TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
				TTimerAction val = val2;
				if (val == null)
				{
					val2 = (float num) =>
					{
						TimerHandle? playStateTimeCheckHandle = PlayStateTimeCheckHandle;
						if (playStateTimeCheckHandle != null)
						{
							playStateTimeCheckHandle.Remove();
						}
						PlayStateTimeCheckHandle = null;
						if (MediaPlayer == null)
						{
							Log.Instance.Warn((ELogModule)136, (ELogAuthor)39, "MediaPlayer已经没有了", default(ReadOnlySpan<(string, object)>));
						}
						else if (MediaPlayer.IsPlaying() || MediaPlayer.IsPaused())
						{
							if (PlayStateFrameCheckHandle == null)
							{
								SetBackgroundColorOut();
							}
						}
						else if (PlayStateFrameCheckHandle == null)
						{
							Log instance5 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
							buffer5[0] = ("配置名称", videoData.CgName);
							buffer5[1] = ("视频路径", videoData.CgFile);
							instance5.Warn((ELogModule)136, (ELogAuthor)46, "MediaPlayer加载了5秒超时，强制关闭CG界面", (ReadOnlySpan<(string, object)>)buffer5);
							CloseMeInternal();
						}
					};
					TTimerAction val3 = val2;
					val2 = val2;
					val = val3;
				}
				videoView.PlayStateTimeCheckHandle = gameplayTimeInstance.Delay(val, 5000f, (Stat)null, (string)null, true, 1f);
				PlayStateFrameCheckHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float num) =>
				{
					if (Time.Instance.Frame - frameTime >= 30)
					{
						TimerHandle? playStateFrameCheckHandle = PlayStateFrameCheckHandle;
						if (playStateFrameCheckHandle != null)
						{
							playStateFrameCheckHandle.Remove();
						}
						PlayStateFrameCheckHandle = null;
						if (MediaPlayer == null)
						{
							Log.Instance.Warn((ELogModule)136, (ELogAuthor)39, "MediaPlayer已经没有了", default(ReadOnlySpan<(string, object)>));
						}
						else if (MediaPlayer.IsPlaying() || MediaPlayer.IsPaused())
						{
							if (PlayStateTimeCheckHandle == null)
							{
								SetBackgroundColorOut();
							}
						}
						else if (PlayStateTimeCheckHandle == null)
						{
							Log instance5 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
							buffer5[0] = ("配置名称", videoData.CgName);
							buffer5[1] = ("视频路径", videoData.CgFile);
							instance5.Warn((ELogModule)136, (ELogAuthor)46, "MediaPlayer加载了5秒超时，强制关闭CG界面", (ReadOnlySpan<(string, object)>)buffer5);
							CloseMeInternal();
						}
					}
				}), 1000f, 1f, (Stat)null, (string)null, true);
			}
		}), 100, "js_undefined");
		if (LoadHandle < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("配置名称", videoData.CgName);
			buffer[1] = ("视频路径", videoData.CgFile);
			instance.Error((ELogModule)136, (ELogAuthor)39, "mediaSource加载失败", (ReadOnlySpan<(string, object)>)buffer);
			CloseMeInternal();
		}
	}

	private void OnMediaOpen(string? _)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (TryUnbindIfInvalid("OnMediaOpened"))
		{
			return;
		}
		VideoSoundPlays.Clear();
		PendingVideoSounds.Clear();
		SubtitleVoicePlays.Clear();
		if (VideoName != null)
		{
			foreach (VideoSound videoSound in VideoConfig.Instance.GetVideoSounds(VideoName))
			{
				VideoSound current = videoSound;
				if (current.StartMoment == 0f)
				{
					PlayVideoSound(current);
				}
				else
				{
					PendingVideoSounds.Add(new PendingVideoSound(current, current.StartMoment * 1000f));
				}
			}
			PendingVideoSounds.Sort((PendingVideoSound a, PendingVideoSound b) => (b.StartMomentMs - a.StartMomentMs > 0.0) ? 1 : (-1));
		}
		SizeSelfAdaption();
		SourceLength = UKismetMathLibrary.GetTotalMilliseconds(MediaPlayer.GetDuration());
		BlendOutRatio = ((UUIItem)CgTexture).GetWidth() / ((UUIItem)CgTexture).GetHeight();
		RunningState = true;
		MediaPlayer.Play();
		UpdateNoPauseSeqFadeInTime();
		TickPlayback();
		Log.Instance.Info((ELogModule)136, (ELogAuthor)28, "监听到Open回调，视频播放开始", new ReadOnlySpan<(string, object)>(("视频名称", (object)VideoName)));
	}

	private void UpdateNoPauseSeqFadeInTime()
	{
		if (!IsNoPauseSeqTransition)
		{
			return;
		}
		SequenceModel instance = SequenceModel.Instance;
		ALevelSequenceActor? curLevelSeqActor = instance.CurLevelSeqActor;
		ULevelSequencePlayer val = ((curLevelSeqActor != null) ? curLevelSeqActor.SequencePlayer : null);
		if (instance.State != CSharpScript.Game.Module.Plot.Sequence.ESequenceState.Playing || val == null || !instance.CurEndFrame.HasValue || !instance.CurFrameRate.HasValue || instance.CurFrameRate.Value <= 0f)
		{
			Mp4FadeInTime = 0f;
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAlpha(1f);
			}
			return;
		}
		int value = ((UMovieSceneSequencePlayer)val).GetCurrentTime().Time.FrameNumber.Value;
		int num = instance.CurEndFrame.Value - value;
		float num2 = ((instance.PlayRate > 0f) ? instance.PlayRate : 1f);
		if (num <= 0)
		{
			Mp4FadeInTime = 0f;
			UUIItem? rootItem2 = GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetAlpha(1f);
			}
		}
		else
		{
			Mp4FadeInTime = (float)num / (instance.CurFrameRate.Value * num2) * 1000f;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("视频名称", VideoName);
			buffer[1] = ("curFrame", value);
			buffer[2] = ("endFrame", instance.CurEndFrame.Value);
			buffer[3] = ("fadeInMs", Mp4FadeInTime);
			instance2.Info((ELogModule)136, (ELogAuthor)119, "NoPauseSeq动态对齐视频淡入时长", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void PlayVideoSound(VideoSound soundConf)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		string eventName = AudioSystem.Instance.parseAudioEventPath(soundConf.EventPath);
		if (string.IsNullOrEmpty(eventName))
		{
			return;
		}
		int startMomentMs = ((!(soundConf.StartMoment < 0f)) ? ((int)(soundConf.StartMoment * 1000f)) : 0);
		bool hasSynced = false;
		int handle = 0;
		handle = AudioSystem.Instance.PostEvent(eventName, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)8,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				if (!(((int)callbackType != 3) | hasSynced))
				{
					hasSynced = true;
					SyncVideoSoundOnce(eventName, handle, startMomentMs, ((UAkDurationCallbackInfo)callbackInfo).Duration);
				}
			}
		});
		if (handle != 0)
		{
			int num = ((soundConf.EndMoment < 0f) ? (-1) : ((int)(soundConf.EndMoment * 1000f)));
			VideoSoundPlays.Add(new VideoSoundPlay(handle, num));
			VideoSoundPlays.Sort((VideoSoundPlay a, VideoSoundPlay b) => (b.EndMomentMs - a.EndMomentMs > 0.0) ? 1 : (-1));
		}
	}

	private void SyncVideoSoundOnce(string eventName, int handle, int startMomentMs, float audioDurationMs)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!IsViewClosed && RunningState && MediaPlayer != null)
		{
			float totalMilliseconds = UKismetMathLibrary.GetTotalMilliseconds(MediaPlayer.GetTime());
			float num = totalMilliseconds - (float)startMomentMs;
			if (!(num < 200f) && (!(audioDurationMs > 0f) || !(num >= audioDurationMs)))
			{
				AudioSystem.Instance.SeekOnEvent(eventName, (int)num, (Nullable)new SeekOnEventArgs
				{
					Handle = handle
				});
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("eventName", eventName);
				buffer[1] = ("delayMs", num);
				buffer[2] = ("playTime", totalMilliseconds);
				instance.Info((ELogModule)136, (ELogAuthor)27, "视频主音轨起播延迟，已Seek对齐", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void TryPlaySubtitleVoice(VideoSubtitle caption)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		if (!caption.IsPlaySubtitleVoice)
		{
			return;
		}
		Nullable config = ConfigPlotAudioById.GetConfig(caption.CaptionText, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("captionId", caption.CaptionId);
			buffer[1] = ("captionText", caption.CaptionText);
			instance.Warn((ELogModule)136, (ELogAuthor)75, "字幕跟随语音找不到剧情语音配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config.Value);
		int handle = 0;
		handle = AudioSystem.Instance.PostEvent("play_external_vo_video_subtitle_level_b", (AActor)null, (Nullable)new PostEventArgs
		{
			ExternalSourceName = "vo_video_subtitle_level_b",
			ExternalSourceMediaName = externalSourcesMediaName,
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0)
				{
					int num = SubtitleVoicePlays.IndexOf(handle);
					if (num >= 0)
					{
						SubtitleVoicePlays.RemoveAt(num);
					}
				}
			}
		});
		if (handle != 0)
		{
			SubtitleVoicePlays.Add(handle);
		}
	}

	private void StopAllSubtitleVoices()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		foreach (int subtitleVoicePlay in SubtitleVoicePlays)
		{
			AudioSystem.Instance.ExecuteAction(subtitleVoicePlay, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
		SubtitleVoicePlays.Clear();
	}

	private void SizeSelfAdaption()
	{
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		float videoTrackAspectRatio = MediaPlayer.GetVideoTrackAspectRatio(0, 0);
		float num = UiLayer.Instance.UiRootItem.GetWidth() / UiLayer.Instance.UiRootItem.GetHeight();
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.FlowAdaptation);
		if (videoTrackAspectRatio < num)
		{
			float height = UiLayer.Instance.UiRootItem.GetWidth() / videoTrackAspectRatio;
			((UUIItem)CgTexture).SetHeight(height);
			((UUIItem)CgTexture).SetWidth(UiLayer.Instance.UiRootItem.GetWidth());
			if ((double)num > 2.38 && currentValue.HasValue)
			{
				float width = UiLayer.Instance.UiRootItem.GetHeight() * videoTrackAspectRatio;
				((UUIItem)CgTexture).SetWidth(width);
				((UUIItem)CgTexture).SetHeight(UiLayer.Instance.UiRootItem.GetHeight());
			}
		}
		else if (videoTrackAspectRatio > num)
		{
			float width2 = UiLayer.Instance.UiRootItem.GetHeight() * videoTrackAspectRatio;
			((UUIItem)CgTexture).SetWidth(width2);
			((UUIItem)CgTexture).SetHeight(UiLayer.Instance.UiRootItem.GetHeight());
		}
		else
		{
			((UUIItem)CgTexture).SetWidth(UiLayer.Instance.UiRootItem.GetWidth());
			((UUIItem)CgTexture).SetHeight(UiLayer.Instance.UiRootItem.GetHeight());
		}
		if ((double)videoTrackAspectRatio > 2.3 && currentValue.HasValue)
		{
			if (videoTrackAspectRatio < num)
			{
				float width3 = UiLayer.Instance.UiRootItem.GetHeight() * videoTrackAspectRatio;
				((UUIItem)CgTexture).SetWidth(width3);
				((UUIItem)CgTexture).SetHeight(UiLayer.Instance.UiRootItem.GetHeight());
			}
			else if (videoTrackAspectRatio > num)
			{
				float height2 = UiLayer.Instance.UiRootItem.GetWidth() / videoTrackAspectRatio;
				((UUIItem)CgTexture).SetHeight(height2);
				((UUIItem)CgTexture).SetWidth(UiLayer.Instance.UiRootItem.GetWidth());
			}
		}
		PlotModel.Instance.LastPlotAspect = videoTrackAspectRatio;
		if (currentValue.HasValue)
		{
			BlackScreenFadeController.Instance.ChangeAspect(PlotModel.Instance.LastPlotAspect, true);
		}
		PlotModel.Instance.LastPlotColor = ((BackgroundColor != (Nullable)0) ? 1 : 0);
	}

	private void ClearCaptionLines()
	{
		for (int i = 0; i < CaptionLines.Length; i++)
		{
			CaptionLines[i] = null;
			UUIText? text = GetText((int)CaptionLineComponents[i]);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
	}

	private void ShowCaptionTick(float playTime)
	{
		for (int i = 0; i < CaptionLines.Length; i++)
		{
			VideoSubtitle videoSubtitle = CaptionLines[i];
			if (videoSubtitle != null)
			{
				float num = (float)(videoSubtitle.ShowMoment + videoSubtitle.Duration) * VideoUtils.MillisecondPerFrame;
				if (playTime > num)
				{
					CaptionLines[i] = null;
					((UUIItem)GetText((int)CaptionLineComponents[i])).SetUIActive(false);
				}
			}
		}
		if (CaptionDataList == null || CaptionDataList.Count == 0)
		{
			return;
		}
		while (CaptionDataList.Count > 0)
		{
			VideoSubtitle videoSubtitle2 = CaptionDataList[CaptionDataList.Count - 1];
			float num2 = (float)(videoSubtitle2.ShowMoment + videoSubtitle2.Duration) * VideoUtils.MillisecondPerFrame;
			if (playTime > num2)
			{
				CaptionDataList.RemoveAt(CaptionDataList.Count - 1);
				continue;
			}
			float num3 = (float)videoSubtitle2.ShowMoment * VideoUtils.MillisecondPerFrame;
			if (!(playTime < num3))
			{
				int num4 = Array.IndexOf(CaptionLines, null);
				if (num4 < 0)
				{
					num4 = ((CaptionLines[0].ShowMoment > CaptionLines[1].ShowMoment) ? 1 : 0);
				}
				CaptionDataList.RemoveAt(CaptionDataList.Count - 1);
				CaptionLines[num4] = videoSubtitle2;
				UUIText? text = GetText((int)CaptionLineComponents[num4]);
				string videoCaptionText = VideoConfig.Instance.GetVideoCaptionText(videoSubtitle2);
				((UUIItem)text).SetUIActive(true);
				text.SetText(videoCaptionText, true);
				TryPlaySubtitleVoice(videoSubtitle2);
				continue;
			}
			break;
		}
	}

	private void ShowQte(float playTime)
	{
		if (QteDataList == null || QteDataList.Count == 0)
		{
			return;
		}
		while (QteDataList.Count > 0)
		{
			VideoQteConfig videoQteConfig = QteDataList[QteDataList.Count - 1];
			float num = (float)videoQteConfig.ShowMoment * VideoUtils.MillisecondPerFrame;
			if (playTime >= num)
			{
				CommonQteContextBase commonQteContextBase = CommonQteController.Instance.StartQte(videoQteConfig.QteId, OnQteEnd, OnQteEnd, EQteSource.CG);
				if (commonQteContextBase != null)
				{
					CurrentQte.Add(commonQteContextBase);
					float timeDilation = commonQteContextBase.Config.BaseConfig.TimeDilation;
					MediaPlayer.SetRate(timeDilation);
				}
				QteDataList.RemoveAt(QteDataList.Count - 1);
				continue;
			}
			break;
		}
	}

	private void OnQteEnd(CommonQteContextBase? context = null)
	{
		UMediaPlayer? mediaPlayer = MediaPlayer;
		if (mediaPlayer != null)
		{
			mediaPlayer.SetRate(1f);
		}
		if (context != null)
		{
			CurrentQte.Remove(context);
		}
	}

	private void SetBackgroundColorOut()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.Mp4FadeOutScreenColor.HasValue)
		{
			BackgroundColor = GameModeModel.Instance.Mp4FadeOutScreenColor;
		}
		else
		{
			IVideoParamHub obj = OpenParam as IVideoParamHub;
			Nullable backgroundColor;
			if (obj == null)
			{
				backgroundColor = null;
			}
			else
			{
				IMovieBackgroundFadeData? backgroundColor2 = obj.BackgroundColor;
				backgroundColor = ((backgroundColor2 != null) ? new Nullable(backgroundColor2.FadeOutBackgroundType) : ((Nullable)null));
			}
			BackgroundColor = backgroundColor;
		}
		Nullable val = null;
		bool flag = true;
		Nullable backgroundColor3 = BackgroundColor;
		if (!backgroundColor3.HasValue)
		{
			goto IL_00f5;
		}
		EMovieBackgroundType valueOrDefault = backgroundColor3.GetValueOrDefault();
		if ((int)valueOrDefault != 0)
		{
			if ((int)valueOrDefault != 1)
			{
				goto IL_00f5;
			}
			val = new FLinearColor(0f, 0f, 0f, 1f);
			flag = LevelLoadingController.Instance.CameraFade.SetColor((EFadeInScreenShowType)1);
		}
		else
		{
			val = new FLinearColor(1f, 1f, 1f, 1f);
			flag = LevelLoadingController.Instance.CameraFade.SetColor((EFadeInScreenShowType)0);
		}
		goto IL_0115;
		IL_0115:
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)136, (ELogAuthor)27, "[VideoView] 当前未开启黑幕界面，继承颜色失败", default(ReadOnlySpan<(string, object)>));
		}
		UTexture texture = ((UUITextureBase)CgTexture).GetTexture();
		((UMediaTexture)((texture is UMediaTexture) ? texture : null)).ClearColor = val.Value;
		return;
		IL_00f5:
		val = new FLinearColor(0f, 0f, 0f, 1f);
		goto IL_0115;
	}

	private void DelaySeamlessEndAfterTimeDilationRelease(string endSource)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		if (!HasHandledVideoEnd)
		{
			RunningState = false;
			UMediaPlayer? mediaPlayer = MediaPlayer;
			if (mediaPlayer != null)
			{
				mediaPlayer.OnEndReached.Remove((Action)OnVideoEnd);
			}
			UiTimeDilation.Instance.AddWaitSetTimeDilationTag("VideoView.SeamlessEnd");
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("source", endSource);
			buffer[1] = ("sourceLength", SourceLength);
			instance.Info((ELogModule)136, (ELogAuthor)27, "无缝视频结束时补偿恢复时停", (ReadOnlySpan<(string, object)>)buffer);
			HasSeamlessReleasedTimeDilation = true;
			SeamlessEndDelayHandle = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				SeamlessEndDelayHandle = null;
				HandleVideoEnd(endSource, 0f);
			}), (Stat)null, (string)null);
		}
	}

	private void RemoveSeamlessEndDelayHandle()
	{
		if (SeamlessEndDelayHandle != null && TimerSystem.GameplayTimeInstance.Has(SeamlessEndDelayHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(SeamlessEndDelayHandle);
		}
		SeamlessEndDelayHandle = null;
	}

	private void ReleaseSeamlessEndTimeDilationTag()
	{
		if (HasSeamlessReleasedTimeDilation)
		{
			HasSeamlessReleasedTimeDilation = false;
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("VideoView.SeamlessEnd");
		}
	}

	private void TickPlayback()
	{
		float totalMilliseconds = UKismetMathLibrary.GetTotalMilliseconds(MediaPlayer.GetTime());
		ShowCaptionTick(totalMilliseconds);
		ShowQte(totalMilliseconds);
		TickVideoSounds(totalMilliseconds);
		TickVideoFade(totalMilliseconds);
		VideoLauncher.OnCheckFrameEvent((int)totalMilliseconds);
	}

	private void TickVideoSounds(float playTime)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		while (PendingVideoSounds.Count > 0)
		{
			PendingVideoSound pendingVideoSound = PendingVideoSounds[PendingVideoSounds.Count - 1];
			if (!((double)playTime >= pendingVideoSound.StartMomentMs))
			{
				break;
			}
			PendingVideoSounds.RemoveAt(PendingVideoSounds.Count - 1);
			PlayVideoSound(pendingVideoSound.SoundConf);
		}
		while (VideoSoundPlays.Count > 0)
		{
			List<VideoSoundPlay> videoSoundPlays = VideoSoundPlays;
			VideoSoundPlay videoSoundPlay = videoSoundPlays[videoSoundPlays.Count - 1];
			if (videoSoundPlay.EndMomentMs >= 0.0 && (double)playTime >= videoSoundPlay.EndMomentMs)
			{
				AudioSystem.Instance.ExecuteAction(videoSoundPlay.Handle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
				VideoSoundPlays.RemoveAt(VideoSoundPlays.Count - 1);
				continue;
			}
			break;
		}
	}

	private void TickVideoFade(float playTime)
	{
		if (!(Mp4FadeInTime <= 0f) || !(Mp4FadeOutTime <= 0f))
		{
			float num = ((Mp4FadeInTime > 0f) ? Math.Clamp(playTime / Mp4FadeInTime, 0f, 1f) : 1f);
			if (Mp4FadeOutTime > 0f && SourceLength - playTime <= Mp4FadeOutTime)
			{
				TriggerBlendOut();
				num = Math.Min(num, Math.Clamp((SourceLength - playTime) / Mp4FadeOutTime, 0f, 1f));
			}
			GetRootItem().SetAlpha(num);
		}
	}

	private void TickAspectTransition(float delta)
	{
		if (IsLerp)
		{
			LerpNowTime += delta;
			if (LerpNowTime > LerpWaitTime)
			{
				float rangePct = MathUtils.Instance.GetRangePct(0f, LerpFullTime - LerpWaitTime, LerpNowTime - LerpWaitTime);
				float aspect = LastAspect + (NowAspect - LastAspect) * rangePct;
				SetAspect(aspect);
			}
		}
	}

	private void TriggerBlendOut()
	{
		if (!HasTriggerBlendOut)
		{
			HasTriggerBlendOut = true;
			PlotModel.Instance.PlotAspectTransformView.SetAspectRatio(BlendOutRatio);
			GameSettingsDeviceRender.Instance.CancelAllPerformanceLimit();
			EventSystem.Instance.Emit(EEventName.VideoTriggerBlendOut, VideoName);
			RenderSetup(isApply: false);
			TryExecuteBlendAnim();
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "VideoView_TriggerBlendOut", () =>
			{
				UiTimeDilation.Instance.AddWaitSetTimeDilationTag("VideoView.TriggerBlendOut");
			}, 0f);
		}
	}

	private void TryExecuteBlendAnim()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (PlotBlendController.Instance.HasBlendInfo && OpenParam is IVideoParamHub videoParamHub && videoParamHub != null)
		{
			_ = videoParamHub.VideoDataConf;
			PlotBlendController instance = PlotBlendController.Instance;
			VideoData videoDataConf = videoParamHub.VideoDataConf;
			UniTaskExtensions.Forget<bool>(instance.TryExecuteBlend(videoDataConf.CgName));
		}
	}

	private void RenderSetup(bool isApply)
	{
		bool flag = GameSettingsManager.Instance.GetCurrentValue(EFunction.RayTracing).HasValue && GameSettingsManager.Instance.GetCurrentValue(EFunction.RayTracing) > 0;
		if (isApply)
		{
			if (flag)
			{
				GameSettingsUtils.ApplyRayTracedGI(0);
				GameSettingsUtils.ApplyRayTracedReflection(0);
				GameSettingsUtils.ApplyRayTracedShadow(0);
			}
		}
		else if (flag)
		{
			GameSettingsManager.Instance.ReApply(EFunction.RayTracedGI);
			GameSettingsManager.Instance.ReApply(EFunction.RayTracedReflection);
			GameSettingsManager.Instance.ReApply(EFunction.RayTracedShadow);
		}
	}

	private void OnPlotSequenceEnd()
	{
		if (!IsNoPauseSeqTransition)
		{
			return;
		}
		Mp4FadeInTime = 0f;
		if (!HasTriggerBlendOut)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAlpha(1f);
			}
		}
	}

	private void OnPlotSequenceEnded()
	{
		if (!IsNoPauseSeqTransition)
		{
			return;
		}
		IsNoPauseSeqTransition = false;
		VideoLauncher.RemoveNoPauseSeqWaitTag();
		if (!IsViewClosed && !HasTriggerBlendOut)
		{
			FlowContext? currentContext = FlowController.Instance.GetCurrentContext();
			if (currentContext == null || !currentContext.IsBackground)
			{
				ApplyPerformanceLimit();
			}
		}
	}
}
