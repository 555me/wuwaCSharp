using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Ui;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class MusicSubtitleManager : IStaticVariableResetter
{
	public interface IMusicSubtitleViewParam
	{
		int RequestId { get; set; }

		float? FadeInDurationMs { get; set; }

		float? FadeOutDurationMs { get; set; }

		bool IsLoop { get; set; }
	}

	public class MusicSubtitleViewParam : IMusicSubtitleViewParam
	{
		public required int RequestId { get; set; }

		public float? FadeInDurationMs { get; set; }

		public float? FadeOutDurationMs { get; set; }

		public bool IsLoop { get; set; }
	}

	public interface IMusicSubtitleViewListener
	{
		Action OnAudioReset { get; set; }

		Action<float, string> OnAudioStart { get; set; }

		Action<string> OnAudioEnd { get; set; }
	}

	public class MusicSubtitleViewListener : IMusicSubtitleViewListener
	{
		public required Action OnAudioReset { get; set; }

		public required Action<float, string> OnAudioStart { get; set; }

		public required Action<string> OnAudioEnd { get; set; }
	}

	private interface IMusicSubtitleSession
	{
		int RequestId { get; set; }

		string MusicSubtitleGroupTag { get; set; }

		string Event { get; set; }

		int Handle { get; set; }

		bool IsLoop { get; set; }

		int PlaybackId { get; set; }

		double RequestTime { get; set; }

		double? AudioStartTime { get; set; }

		bool HasHandledDuration { get; set; }

		IMusicSubtitleViewListener? Listener { get; set; }
	}

	private class MusicSubtitleSession : IMusicSubtitleSession
	{
		public required int RequestId { get; set; }

		public required string MusicSubtitleGroupTag { get; set; }

		public required string Event { get; set; }

		public required int Handle { get; set; }

		public required bool IsLoop { get; set; }

		public int PlaybackId { get; set; }

		public required double RequestTime { get; set; }

		public double? AudioStartTime { get; set; }

		public required bool HasHandledDuration { get; set; }

		public IMusicSubtitleViewListener? Listener { get; set; }
	}

	private const int AUDIO_START_SYNC_THRESHOLD = 40;

	private static IMusicSubtitleSession? ActiveSession;

	private static int? OpeningViewRequestId;

	private static int NextRequestId;

	static MusicSubtitleManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void Play(IPostAkEventMusicSubtitle config)
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MusicSubtitleView);
		if (config.IsEndAkEvent == true)
		{
			IMusicSubtitleFadeInOutEffect subtitleFadeEffect = config.SubtitleFadeEffect;
			float? fadeOutDurationMs = ((subtitleFadeEffect != null) ? new float?(subtitleFadeEffect.FadeOutTime * 1000f) : ((float?)null));
			if (viewByName is MusicSubtitleView musicSubtitleView)
			{
				musicSubtitleView.StopAndClose(fadeOutDurationMs);
			}
			else if (ActiveSession != null)
			{
				Stop(ActiveSession.RequestId);
			}
			return;
		}
		if (ActiveSession != null || OpeningViewRequestId.HasValue || viewByName != null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("Event", ActiveSession?.Event);
			instance.Error((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 已有音乐字幕正在播放或打开界面，拒绝重复请求", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		string @event = AudioSystem.Instance.parseAudioEventPath(config.AkEvent);
		if (string.IsNullOrEmpty(config.MusicSubtitleGroupTag) || string.IsNullOrEmpty(@event))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MusicSubtitleGroupTag", config.MusicSubtitleGroupTag);
			buffer[1] = ("AkEvent", config.AkEvent);
			instance2.Error((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕配置错误", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		double milliseconds = KuroTime.GetMilliseconds64();
		IMusicSubtitleSession session = new MusicSubtitleSession
		{
			RequestId = ++NextRequestId,
			MusicSubtitleGroupTag = config.MusicSubtitleGroupTag,
			Event = @event,
			Handle = 0,
			IsLoop = (config.IsLoop == true),
			RequestTime = milliseconds,
			AudioStartTime = null,
			HasHandledDuration = false,
			Listener = null
		};
		ActiveSession = session;
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕请求开始", new ReadOnlySpan<(string, object)>(("time", (object)milliseconds)));
		if (!PlayAudio(session))
		{
			return;
		}
		IMusicSubtitleFadeInOutEffect subtitleFadeEffect2 = config.SubtitleFadeEffect;
		IMusicSubtitleViewParam param = new MusicSubtitleViewParam
		{
			RequestId = session.RequestId,
			FadeInDurationMs = ((subtitleFadeEffect2 != null) ? new float?(subtitleFadeEffect2.FadeInTime * 1000f) : ((float?)null)),
			FadeOutDurationMs = ((subtitleFadeEffect2 != null) ? new float?(subtitleFadeEffect2.FadeOutTime * 1000f) : ((float?)null)),
			IsLoop = session.IsLoop
		};
		OpeningViewRequestId = session.RequestId;
		UiManager.Instance.OpenView(EUiViewName.MusicSubtitleView, param, (bool success, int viewId) =>
		{
			if (OpeningViewRequestId == session.RequestId)
			{
				OpeningViewRequestId = null;
			}
			if (!success && ActiveSession == session)
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕界面打开失败", new ReadOnlySpan<(string, object)>(("akEvent", (object)@event)));
				Stop(session.RequestId);
			}
			else if (success && ActiveSession != session)
			{
				(UiManager.Instance.GetView(viewId) as MusicSubtitleView)?.StopAndClose();
			}
		});
	}

	private static bool PlayAudio(IMusicSubtitleSession session)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (!CanPlayAudio(session))
		{
			Stop(session.RequestId);
			return false;
		}
		session.RequestTime = KuroTime.GetMilliseconds64();
		session.AudioStartTime = null;
		session.HasHandledDuration = false;
		int playbackId = ++session.PlaybackId;
		session.Listener?.OnAudioReset();
		if (!CanPlayAudio(session))
		{
			Stop(session.RequestId);
			return false;
		}
		session.Handle = AudioSystem.Instance.PostEvent(session.Event, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				HandleAudioCallback(session, playbackId, callbackType);
			},
			CallbackMask = (ECallbackMask)9
		});
		if (!CanPlayAudio(session))
		{
			StopAudio(session);
			return false;
		}
		if (session.Handle == 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕播放失败", new ReadOnlySpan<(string, object)>(("akEvent", (object)session.Event)));
			FinishSession(session);
			return false;
		}
		Log.Instance.Info((ELogModule)34, (ELogAuthor)57, "[MusicSubtitle][Game.Action] PostEvent", new ReadOnlySpan<(string, object)>(("Event", (object)session.Event)));
		return true;
	}

	public static string? GetMusicSubtitleGroupTag(int requestId)
	{
		return GetSession(requestId)?.MusicSubtitleGroupTag;
	}

	public static bool AttachView(int requestId, IMusicSubtitleViewListener listener)
	{
		IMusicSubtitleSession session = GetSession(requestId);
		if (session == null || !CanPlayAudio(session))
		{
			return false;
		}
		session.Listener = listener;
		if (session.HasHandledDuration)
		{
			NotifyAudioStart(session);
		}
		return true;
	}

	public static void DetachView(int requestId, IMusicSubtitleViewListener listener)
	{
		IMusicSubtitleSession session = GetSession(requestId);
		if (session?.Listener == listener)
		{
			session.Listener = null;
		}
	}

	public static int? GetSourcePlayPosition(int requestId)
	{
		IMusicSubtitleSession session = GetSession(requestId);
		if (session == null)
		{
			return null;
		}
		return AudioSystem.Instance.GetSourcePlayPosition(session.Handle, false);
	}

	public static void Seek(int requestId, int position)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		IMusicSubtitleSession session = GetSession(requestId);
		if (session != null)
		{
			AudioSystem.Instance.SeekOnEvent(session.Event, position, (Nullable)new SeekOnEventArgs((AActor)null, (int?)session.Handle, (bool?)null));
		}
	}

	public static void Stop(int requestId)
	{
		IMusicSubtitleSession session = GetSession(requestId);
		if (session != null)
		{
			StopAudio(session);
		}
	}

	private static void StopAudio(IMusicSubtitleSession session)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveSession == session)
		{
			ActiveSession = null;
		}
		session.Listener = null;
		session.HasHandledDuration = false;
		session.AudioStartTime = null;
		int handle = session.Handle;
		session.Handle = 0;
		if (handle != 0)
		{
			AudioSystem.Instance.ExecuteAction(handle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
	}

	private static void FinishSession(IMusicSubtitleSession session)
	{
		IMusicSubtitleViewListener listener = session.Listener;
		StopAudio(session);
		if (listener != null)
		{
			listener.OnAudioEnd(session.Event);
			return;
		}
		MusicSubtitleView musicSubtitleView = UiManager.Instance.GetViewByName(EUiViewName.MusicSubtitleView) as MusicSubtitleView;
		if ((musicSubtitleView?.OpenParam as IMusicSubtitleViewParam)?.RequestId == session.RequestId)
		{
			musicSubtitleView.StopAndClose();
		}
	}

	private static bool CanPlayAudio(IMusicSubtitleSession session)
	{
		if (ActiveSession != session)
		{
			return false;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MusicSubtitleView);
		if (viewByName != null)
		{
			if (viewByName.ClosePromise == null && !viewByName.WaitToDestroy && !viewByName.IsDestroyByClear && !viewByName.IsDestroyOrDestroying)
			{
				return !viewByName.LastHide;
			}
			return false;
		}
		return true;
	}

	private static IMusicSubtitleSession? GetSession(int requestId)
	{
		IMusicSubtitleSession activeSession = ActiveSession;
		if (activeSession == null || activeSession.RequestId != requestId)
		{
			return null;
		}
		return activeSession;
	}

	private static void HandleAudioCallback(IMusicSubtitleSession session, int playbackId, EAkCallbackType callbackType)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		if (ActiveSession != session || session.PlaybackId != playbackId)
		{
			return;
		}
		if (!CanPlayAudio(session))
		{
			Stop(session.RequestId);
		}
		else if ((int)callbackType == 0)
		{
			session.Handle = 0;
			if (session.IsLoop && session.HasHandledDuration)
			{
				PlayAudio(session);
				return;
			}
			if (session.IsLoop)
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 循环音乐未正常起播即结束，停止循环", new ReadOnlySpan<(string, object)>(("akEvent", (object)session.Event)));
			}
			FinishSession(session);
		}
		else if ((int)callbackType == 3 && !session.HasHandledDuration)
		{
			session.HasHandledDuration = true;
			session.AudioStartTime = KuroTime.GetMilliseconds64();
			double num = session.AudioStartTime.Value - session.RequestTime;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕正式开始", new ReadOnlySpan<(string, object)>(("delayTime", (object)num)));
			if (num > 40.0)
			{
				Seek(session.RequestId, (int)num);
				session.AudioStartTime = session.RequestTime;
				NotifyAudioStart(session, (int)num);
			}
			else
			{
				NotifyAudioStart(session);
			}
		}
	}

	private static void NotifyAudioStart(IMusicSubtitleSession session, int? startPosition = null)
	{
		IMusicSubtitleViewListener listener = session.Listener;
		if (listener != null && session.AudioStartTime.HasValue)
		{
			double num = ((double?)startPosition) ?? ((double?)AudioSystem.Instance.GetSourcePlayPosition(session.Handle, false)) ?? (KuroTime.GetMilliseconds64() - session.AudioStartTime.Value);
			listener.OnAudioStart((float)num, session.Event);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ActiveSession = null;
		OpeningViewRequestId = null;
		NextRequestId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		ActiveSession = null;
		OpeningViewRequestId = null;
		NextRequestId = 0;
	}
}
