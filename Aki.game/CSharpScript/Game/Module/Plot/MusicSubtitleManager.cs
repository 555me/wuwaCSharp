using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class MusicSubtitleManager : IStaticVariableResetter
{
	public interface IMusicSubtitleViewParam
	{
		int RequestId { get; set; }
	}

	public class MusicSubtitleViewParam : IMusicSubtitleViewParam
	{
		public required int RequestId { get; set; }
	}

	public interface IMusicSubtitleViewListener
	{
		Action<float, string> OnAudioStart { get; set; }

		Action<string> OnAudioEnd { get; set; }
	}

	public class MusicSubtitleViewListener : IMusicSubtitleViewListener
	{
		public required Action<float, string> OnAudioStart { get; set; }

		public required Action<string> OnAudioEnd { get; set; }
	}

	private interface IMusicSubtitleSession
	{
		int RequestId { get; set; }

		string MusicSubtitleGroupTag { get; set; }

		string Event { get; set; }

		int Handle { get; set; }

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
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveSession != null || OpeningViewRequestId.HasValue)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("Event", ActiveSession?.Event);
			instance.Warn((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 已有音乐字幕正在播放或打开界面，忽略重复请求", new ReadOnlySpan<(string, object)>(in reference));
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
			RequestTime = milliseconds,
			AudioStartTime = null,
			HasHandledDuration = false,
			Listener = null
		};
		ActiveSession = session;
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕请求开始", new ReadOnlySpan<(string, object)>(("time", (object)milliseconds)));
		session.Handle = AudioSystem.Instance.PostEvent(@event, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				HandleAudioCallback(session, callbackType);
			},
			CallbackMask = (ECallbackMask)9
		});
		if (session.Handle == 0)
		{
			ActiveSession = null;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[MusicSubtitle] 音乐字幕播放失败", new ReadOnlySpan<(string, object)>(("akEvent", (object)@event)));
			return;
		}
		Log.Instance.Info((ELogModule)34, (ELogAuthor)57, "[MusicSubtitle][Game.Action] PostEvent", new ReadOnlySpan<(string, object)>(("Event", (object)@event)));
		IMusicSubtitleViewParam param = new MusicSubtitleViewParam
		{
			RequestId = session.RequestId
		};
		OpeningViewRequestId = session.RequestId;
		UiManager.Instance.OpenView(EUiViewName.MusicSubtitleView, param, (bool success, int _) =>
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
		});
	}

	public static string? GetMusicSubtitleGroupTag(int requestId)
	{
		return GetSession(requestId)?.MusicSubtitleGroupTag;
	}

	public static bool AttachView(int requestId, IMusicSubtitleViewListener listener)
	{
		IMusicSubtitleSession session = GetSession(requestId);
		if (session == null)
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
			ActiveSession = null;
			session.Listener = null;
			AudioSystem.Instance.ExecuteAction(session.Handle, (EAudioActionType)0, (Nullable)null);
		}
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

	private static void HandleAudioCallback(IMusicSubtitleSession session, EAkCallbackType callbackType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if (ActiveSession != session)
		{
			return;
		}
		if ((int)callbackType == 0)
		{
			ActiveSession = null;
			IMusicSubtitleViewListener? listener = session.Listener;
			session.Listener = null;
			listener?.OnAudioEnd(session.Event);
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
