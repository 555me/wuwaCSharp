using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class VideoLauncher : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowVideoCgAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Action videoCloseCb;

		public string videoName;

		public IShowVideoCgConfig config;

		private int? _003CopenedViewId_003E5__2;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_029a;
				}
				CloseCallback = videoCloseCb;
				Nullable videoData = VideoConfig.Instance.GetVideoData(videoName);
				bool? flag2 = default;
				if (!videoData.HasValue)
				{
					videoCloseCb?.Invoke();
				}
				else
				{
					Param = new VideoParamHub
					{
						VideoDataConf = videoData.Value,
						VideoCloseCb = DoCallback,
						BackgroundColor = config?.BackgroundFade,
						RemainViewWhenEnd = config?.RemainViewWhenEnd,
						ProgramSpecialConfig = config?.ProgramSpecialConfig,
						ProgramSpecialConfigs = config?.ProgramSpecialConfigs,
						Mp4FadeOutTime = config?.Mp4FadeOutTime,
						Mp4FadeInTime = config?.Mp4FadeInTime,
						BlackBorderFadeOutTime = config?.BlackBorderFadeOutTime,
						Mp4BlendAnim = config?.Mp4BlendAnim,
						EndFadeInScreen = config?.EndFadeInScreen,
						SeamlessEndOnTick = config?.SeamlessEndOnTick,
						SkipType = (config?.SkipType ?? EVideoSkipType.Plot),
						SkipCallback = config?.SkipCallback
					};
					bool flag = VideoUtils.HasNoPauseSeq(config?.ProgramSpecialConfigs);
					if (flag && !SequenceModel.Instance.IsPlaying)
					{
						Log.Instance.Warn((ELogModule)136, (ELogAuthor)119, "PlayMovie配置了NoPauseSeq，但当前不在Sequence播放态，回退普通打开", new ReadOnlySpan<(string, object)>(("视频配置", (object)videoName)));
						flag = false;
					}
					flag2 = config?.InPlot;
					Log.Instance.Info((ELogModule)136, (ELogAuthor)39, "打开视频播放界面", new ReadOnlySpan<(string, object)>(("视频配置", (object)videoName)));
					if (!UiManager.Instance.IsViewShow(EUiViewName.VideoView))
					{
						if (flag)
						{
							AddNoPauseSeqWaitTag();
						}
						_003CopenedViewId_003E5__2 = null;
						goto IL_029a;
					}
					EventSystem.Instance.Emit(EEventName.PlayVideo, Param);
				}
				goto end_IL_0007;
				IL_029a:
				try
				{
					Awaiter<int?> val;
					int? result;
					if (num != 0)
					{
						if (num != 1)
						{
							if (flag2 == true)
							{
								val = PreloadModelNew.Instance.PlotAssetManager.OpenVideoViewAsync(Param).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CShowVideoCgAsync_003Ed__16>(ref val, ref this);
									return;
								}
								goto IL_0316;
							}
							val = UiManager.Instance.OpenViewAsync(EUiViewName.VideoView, Param).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CShowVideoCgAsync_003Ed__16>(ref val, ref this);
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
						goto IL_039d;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0316;
					IL_0316:
					result = val.GetResult();
					goto IL_039d;
					IL_039d:
					_003CopenedViewId_003E5__2 = result;
				}
				finally
				{
					if (num < 0 && !_003CopenedViewId_003E5__2.HasValue)
					{
						RemoveNoPauseSeqWaitTag();
						DoCallback();
					}
				}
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

	private const string NoPauseSeqTimeDilationTag = "VideoView.NoPauseSeq";

	private static Action? CloseCallback;

	private static IVideoParamHub? Param;

	public static List<IMp4FrameEvent>? FrameEvents;

	private static Action<List<ActionInfo>>? FrameEventExecutor;

	public static bool HasNoPauseSeqTimeDilationTag { get; private set; }

	static VideoLauncher()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		HasNoPauseSeqTimeDilationTag = false;
		CloseCallback = null;
		Param = null;
		FrameEvents = null;
		FrameEventExecutor = null;
	}

	public static void ResetStaticDefaultValue()
	{
		HasNoPauseSeqTimeDilationTag = false;
		CloseCallback = null;
		Param = null;
		FrameEvents = null;
		FrameEventExecutor = null;
	}

	private static void AddNoPauseSeqWaitTag()
	{
		if (!HasNoPauseSeqTimeDilationTag)
		{
			HasNoPauseSeqTimeDilationTag = true;
			UiTimeDilation.Instance.AddWaitSetTimeDilationTag("VideoView.NoPauseSeq");
		}
	}

	public static void RemoveNoPauseSeqWaitTag()
	{
		if (HasNoPauseSeqTimeDilationTag)
		{
			HasNoPauseSeqTimeDilationTag = false;
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("VideoView.NoPauseSeq");
		}
	}

	private static void DoCallback()
	{
		if (CloseCallback != null)
		{
			Action? closeCallback = CloseCallback;
			CloseCallback = null;
			closeCallback();
		}
	}

	public static void ShowVideoCg(string? videoName, Action? videoCloseCb = null, IShowVideoCgConfig? config = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(videoName))
		{
			videoCloseCb?.Invoke();
		}
		else
		{
			UniTaskExtensions.Forget(ShowVideoCgAsync(videoName, videoCloseCb, config));
		}
	}

	[AsyncStateMachine(typeof(_003CShowVideoCgAsync_003Ed__16))]
	public static UniTask ShowVideoCgAsync(string videoName, Action? videoCloseCb = null, IShowVideoCgConfig? config = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowVideoCgAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.videoName = videoName;
		obj.videoCloseCb = videoCloseCb;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowVideoCgAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CloseVideoCg(Action<bool>? callback = null)
	{
		CloseCallback = null;
		UiManager.Instance.CloseView(EUiViewName.VideoView, (bool res) =>
		{
			RemoveNoPauseSeqWaitTag();
			callback?.Invoke(res);
		});
	}

	public static void SetupFrameEvent(List<IMp4FrameEvent>? frameEvents, Action<List<ActionInfo>>? executor = null)
	{
		FrameEventExecutor = executor;
		if (frameEvents == null)
		{
			FrameEvents = null;
			return;
		}
		FrameEvents = new List<IMp4FrameEvent>();
		FrameEvents.AddRange(frameEvents);
		if (FrameEvents.Count > 0)
		{
			FrameEvents.Sort((IMp4FrameEvent a, IMp4FrameEvent b) => b.Second.CompareTo(a.Second));
		}
	}

	public static void OnCheckFrameEvent(int playTime)
	{
		if (FrameEvents == null)
		{
			return;
		}
		while (FrameEvents.Count > 0)
		{
			int num = FrameEvents.Count - 1;
			IMp4FrameEvent val = FrameEvents[num];
			if (val.Second <= (float)playTime * 0.001f)
			{
				IMp4FrameEvent val2 = val;
				FrameEvents = FrameEvents.GetRange(0, num);
				if (FrameEventExecutor != null)
				{
					FrameEventExecutor(val2.EventActions);
				}
				else
				{
					FlowController.Instance.ExecuteSubActions(val2.EventActions, null, append: true);
				}
				continue;
			}
			break;
		}
	}
}
