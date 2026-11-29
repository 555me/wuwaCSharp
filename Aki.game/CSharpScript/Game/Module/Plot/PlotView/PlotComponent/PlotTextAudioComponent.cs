using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotTextAudioComponent
{
	private int UniqueId;

	private string EventName = "";

	private float AudioDuration;

	private EPlotTextAudioComponentPlayType PlayType;

	private PlotTextAudioComponentPlayTalkContext? PlayTalkContext;

	private PlotTextAudioComponentPlayToneContext? PlayToneContext;

	private int PlotPlayEventResult;

	private bool IsPlaying;

	private bool IsLoading;

	private bool IsPaused;

	private TimerHandle? AudioLoadTimeoutTimer;

	private string CurLang = LanguageSystem.Instance.PackageAudio;

	private Action? OnAudioStartDelegate;

	private Action? OnAudioEndDelegate;

	private Action? OnAudioLoadTimeoutDelegate;

	public void Init(PlotTextAudioComponentContext context)
	{
		OnAudioStartDelegate = context.OnAudioStartDelegate;
		OnAudioEndDelegate = context.OnAudioEndDelegate;
		OnAudioLoadTimeoutDelegate = context.OnAudioLoadTimeoutDelegate;
	}

	public bool PlayTalkAudio(PlotTextAudioComponentPlayTalkContext context)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlaying || IsLoading)
		{
			return false;
		}
		IsLoading = true;
		PlotAudio plotAudioConfig = context.PlotAudioConfig;
		Nullable config = ConfigExternalSourceSettingById.GetConfig(plotAudioConfig.ExternalSourceSetting, true);
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(plotAudioConfig);
		AudioSystem instance = AudioSystem.Instance;
		ExternalSourceSetting value = config.Value;
		string eventName = instance.parseAudioEventPath(value.SubtitleEvent);
		PlayType = EPlotTextAudioComponentPlayType.Talk;
		PlayTalkContext = context;
		int id = UniqueId;
		AActor val = null;
		AudioSystem instance2 = AudioSystem.Instance;
		string text = eventName;
		PostEventArgs value2 = default;
		value = config.Value;
		value2.ExternalSourceName = value.SubtitleSrc;
		value2.ExternalSourceMediaName = externalSourcesMediaName;
		value2.CallbackMask = (ECallbackMask)8;
		value2.CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			OnAudioPlayCallback(id, eventName, callbackType, callbackInfo);
		};
		PlotPlayEventResult = instance2.PostEvent(text, val, (Nullable)value2);
		AddAudioLoadTimeoutTimer();
		return true;
	}

	public bool TryPlayTalkAudioByTalkItem(ITalkItem talkItem)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((talkItem.PlayVoice.HasValue && talkItem.PlayVoice.Value) ? ConfigPlotAudioById.GetConfig(talkItem.TidTalk, true) : ((Nullable)null));
		if (!val.HasValue)
		{
			return false;
		}
		PlotTextAudioComponentPlayTalkContext context = new PlotTextAudioComponentPlayTalkContext
		{
			PlotAudioConfig = val.Value
		};
		return PlayTalkAudio(context);
	}

	public bool PlayTone(PlotTextAudioComponentPlayToneContext context)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlaying || IsLoading)
		{
			return false;
		}
		Nullable config = ConfigInterjectionByTimberIdAndUniversalToneId.GetConfig(context.TimberId, context.UniversalToneId, true);
		if (!config.HasValue)
		{
			return false;
		}
		AudioSystem instance = AudioSystem.Instance;
		Interjection value = config.Value;
		string eventName = instance.parseAudioEventPath(value.AkEvent);
		int id = UniqueId;
		EventName = eventName;
		PlayType = EPlotTextAudioComponentPlayType.Tone;
		PlayToneContext = context;
		IsLoading = true;
		AActor val = null;
		PlotPlayEventResult = AudioSystem.Instance.PostEvent(eventName, val, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)8,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				OnAudioPlayCallback(id, eventName, callbackType, callbackInfo);
			}
		});
		AddAudioLoadTimeoutTimer();
		return true;
	}

	public bool TryPlayToneByTalkItem(ITalkItem talkItem)
	{
		if (IsPlaying || IsLoading)
		{
			return false;
		}
		IUniversalTone universalTone = talkItem.UniversalTone;
		if (universalTone != null && universalTone.TimberId.HasValue && universalTone != null)
		{
			_ = universalTone.UniversalToneId;
			if (0 == 0)
			{
				PlotTextAudioComponentPlayToneContext context = new PlotTextAudioComponentPlayToneContext
				{
					TimberId = universalTone.TimberId.Value,
					UniversalToneId = universalTone.UniversalToneId
				};
				return PlayTone(context);
			}
		}
		return false;
	}

	public void PlayAkEvent(IPostAkEventType? config)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (config == null)
		{
			return;
		}
		string text = AudioSystem.Instance.parseAudioEventPath(((IPostAkEventGlobal)config).AkEvent);
		if (text == null)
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
				Log.Instance.Error((ELogModule)10, (ELogAuthor)44, "实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				return;
			}
			AActor val = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>()?.Owner;
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)44, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else
			{
				AudioSystem.Instance.PostEvent(text, val, (Nullable)null);
			}
		}
	}

	public void PlayTalkItemStartEvent(ITalkItem talkItem)
	{
		PlayAkEvent(talkItem.TalkAkEvent);
	}

	public void PlayTalkItemEndEvent(ITalkItem talkItem)
	{
		PlayAkEvent(talkItem.TalkEndAkEvent);
	}

	public void PauseAudio()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (IsPaused || (!IsLoading && PlotPlayEventResult == 0))
		{
			return;
		}
		if (IsLoading)
		{
			TimerHandle? audioLoadTimeoutTimer = AudioLoadTimeoutTimer;
			if (audioLoadTimeoutTimer != null)
			{
				audioLoadTimeoutTimer.Pause();
			}
		}
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 1000
			});
		}
		IsPaused = true;
	}

	public void ResumeAudio()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPaused)
		{
			return;
		}
		if (CurLang != LanguageSystem.Instance.PackageAudio)
		{
			CurLang = LanguageSystem.Instance.PackageAudio;
			StopAudio();
			Replay();
			return;
		}
		if (IsLoading)
		{
			TimerHandle? audioLoadTimeoutTimer = AudioLoadTimeoutTimer;
			if (audioLoadTimeoutTimer != null)
			{
				audioLoadTimeoutTimer.Resume();
			}
		}
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 1000
			});
		}
		IsPaused = false;
	}

	public void StopAudio()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		RemoveAudioLoadTimeoutTimer();
		UniqueId++;
		AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
		{
			TransitionDuration = 0
		});
		PlotPlayEventResult = 0;
		EventName = "";
		IsPlaying = false;
		IsLoading = false;
		IsPaused = false;
	}

	public void Replay()
	{
		switch (PlayType)
		{
		case EPlotTextAudioComponentPlayType.Talk:
			if (PlayTalkContext != null)
			{
				PlayTalkAudio(PlayTalkContext);
			}
			break;
		case EPlotTextAudioComponentPlayType.Tone:
			if (PlayToneContext != null)
			{
				PlayTone(PlayToneContext);
			}
			break;
		}
	}

	protected void OnAudioPlayCallback(int id, string eventName, EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (id != UniqueId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("id", id);
			buffer[1] = ("eventName", eventName);
			buffer[2] = ("type", callbackType);
			instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotViewHud] 废弃的音频回调", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if ((int)callbackType == 0)
		{
			OnAudioEnd();
		}
		else if ((int)callbackType == 3)
		{
			AudioDuration = ((UAkDurationCallbackInfo)callbackInfo).Duration;
			OnAudioStart();
		}
	}

	protected void AddAudioLoadTimeoutTimer()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		if (AudioLoadTimeoutTimer != null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotAudioComponent] 音频加载超时定时器已存在", default(ReadOnlySpan<(string, object)>));
		}
		else if (!IsLoading)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotAudioComponent] 未处于音频加载状态，无法添加音频加载超时定时器", default(ReadOnlySpan<(string, object)>));
		}
		else if (IsPlaying)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotAudioComponent] 正在播放音频，无法添加音频加载超时定时器", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			AudioLoadTimeoutTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnAudioLoadTimeout, 3000f, (Stat)null, (string)null, true, 1f);
		}
	}

	protected void RemoveAudioLoadTimeoutTimer()
	{
		if (AudioLoadTimeoutTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(AudioLoadTimeoutTimer);
			AudioLoadTimeoutTimer = null;
		}
	}

	protected void OnAudioStart()
	{
		IsLoading = false;
		IsPlaying = true;
		RemoveAudioLoadTimeoutTimer();
		OnAudioStartDelegate?.Invoke();
	}

	protected void OnAudioEnd()
	{
		IsPlaying = false;
		PlotPlayEventResult = 0;
		UniqueId++;
		OnAudioEndDelegate?.Invoke();
	}

	protected void OnAudioLoadTimeout(float _)
	{
		Log.Instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotAudioComponent] 音频加载超时", default(ReadOnlySpan<(string, object)>));
		StopAudio();
		OnAudioLoadTimeoutDelegate?.Invoke();
	}

	public float GetAudioDuration()
	{
		return AudioDuration;
	}

	public bool GetIsPlaying()
	{
		return IsPlaying;
	}

	public bool GetIsLoading()
	{
		return IsLoading;
	}

	public bool GetIsPaused()
	{
		return IsPaused;
	}

	public EPlotTextAudioComponentPlayType GetPlayType()
	{
		return PlayType;
	}

	public string GetEventName()
	{
		return EventName;
	}
}
