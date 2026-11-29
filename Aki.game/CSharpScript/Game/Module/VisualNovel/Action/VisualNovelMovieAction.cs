using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelMovieAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelMovieAction _003C_003E4__this;

		private UniTaskCompletionSource _003Ccompletion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelMovieAction visualNovelMovieAction = _003C_003E4__this;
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
						goto IL_014d;
					}
					_003Ccompletion_003E5__2 = new UniTaskCompletionSource();
					visualNovelMovieAction.Completion = _003Ccompletion_003E5__2;
					VideoLauncher.SetupFrameEvent(visualNovelMovieAction.Movie.Mp4FrameEvents, ExecuteFrameEventActions);
					val2 = VideoLauncher.ShowVideoCgAsync(visualNovelMovieAction.Movie.VideoName, visualNovelMovieAction.Complete, visualNovelMovieAction.CreateConfig());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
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
				visualNovelMovieAction.IsVideoReady = true;
				if (visualNovelMovieAction.CloseRequested && visualNovelMovieAction.Completion != null)
				{
					visualNovelMovieAction.CloseVideo();
				}
				val2 = _003Ccompletion_003E5__2.Task;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_014d;
				IL_014d:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccompletion_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccompletion_003E5__2 = null;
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

	private readonly PlayMovie Movie;

	private readonly bool RemainViewWhenEnd;

	private UniTaskCompletionSource? Completion;

	private bool IsVideoReady;

	private bool CloseRequested;

	public VisualNovelMovieAction(VisualNovelContext context, PlayMovie movie, bool remainViewWhenEnd)
		: base(context)
	{
		Movie = movie;
		RemainViewWhenEnd = remainViewWhenEnd;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__6))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool TryComplete()
	{
		if (!IsExecuting || CloseRequested)
		{
			return false;
		}
		CloseRequested = true;
		if (IsVideoReady)
		{
			CloseVideo();
		}
		return true;
	}

	internal override void Release()
	{
		if (IsExecuting)
		{
			TryComplete();
		}
	}

	private void Complete()
	{
		VideoLauncher.SetupFrameEvent(null);
		UniTaskCompletionSource completion = Completion;
		if (completion != null)
		{
			Completion = null;
			completion.TrySetResult();
		}
	}

	private void CloseVideo()
	{
		VideoLauncher.CloseVideoCg((bool _) =>
		{
			Complete();
		});
	}

	private static void ExecuteFrameEventActions(List<ActionInfo> actions)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActionInfo action in actions)
		{
			if (action.Disabled == true)
			{
				continue;
			}
			ActionParams val = action.Params;
			PostAkEvent val2 = (PostAkEvent)(object)((val is PostAkEvent) ? val : null);
			if (val2 != null)
			{
				IPostAkEventType eventConfig = val2.EventConfig;
				IPostAkEventMusicSubtitle val3 = (IPostAkEventMusicSubtitle)(object)((eventConfig is IPostAkEventMusicSubtitle) ? eventConfig : null);
				if (val3 != null)
				{
					PlayMusicSubtitle(val3);
					continue;
				}
			}
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, $"视觉小说视频帧事件不支持该行为: {action.Name}", default(ReadOnlySpan<(string, object)>));
		}
	}

	private static void PlayMusicSubtitle(IPostAkEventMusicSubtitle musicSubtitle)
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MusicSubtitleView);
		if (musicSubtitle.IsEndAkEvent == true)
		{
			(viewByName as MusicSubtitleView)?.StopAndClose();
		}
		else if (viewByName != null)
		{
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "视觉小说音乐字幕已在播放: " + musicSubtitle.AkEvent, default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MusicSubtitleView, musicSubtitle);
		}
	}

	private ShowVideoCgConfig CreateConfig()
	{
		return new ShowVideoCgConfig
		{
			BackgroundFade = Movie.BackgroundFade,
			RemainViewWhenEnd = RemainViewWhenEnd,
			InPlot = false,
			ProgramSpecialConfig = (IProgramSpecialConfigBase?)(object)Movie.ProgramSpecialConfig,
			Mp4FadeOutTime = Movie.Mp4FadeOutTime,
			BlackBorderFadeOutTime = Movie.BlackBorderFadeOutTime,
			Mp4BlendAnim = Movie.Mp4BlendAnim,
			SkipType = EVideoSkipType.Normal,
			SkipCallback = () =>
			{
				TryComplete();
			}
		};
	}
}
