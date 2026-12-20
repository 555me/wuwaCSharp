using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using UnrealEngine;

public class PhoneMsgAudioComponent
{
	private const float MAX_LOAD_AUDIO_TIME = 3f;

	public const string PLOT_PHONE_MESSAGE_AUDIO_EVENT = "play_vo_external_phone_message";

	public const string PLOT_PHONE_MESSAGE_EXTERNAL_SOURCE_NAME = "external_vo_phone_message";

	public const string PLOT_SILENCE_AUDIO_EVENT = "play_external_silence";

	public const string PLOT_SILENCE_EXTERNAL_SOURCE_NAME = "external_silence";

	private int UniqueId;

	private int PlotPlayEventResult;

	private bool IsPlaying;

	private bool IsLoading;

	private TimerHandle? AudioLoadTimeoutTimer;

	private Action? OnAudioStartDelegate;

	private Action? OnAudioEndDelegate;

	private Action? OnAudioLoadTimeoutDelegate;

	public void Init(PlotTextAudioComponentContext context)
	{
		OnAudioStartDelegate = context.OnAudioStartDelegate;
		OnAudioEndDelegate = context.OnAudioEndDelegate;
		OnAudioLoadTimeoutDelegate = context.OnAudioLoadTimeoutDelegate;
	}

	public bool TryPlayPhoneMessageVoice(ITalkItem talkItem)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlaying || IsLoading)
		{
			return false;
		}
		Nullable val = ((talkItem.PlayVoice == true) ? ConfigPlotAudioById.GetConfig(talkItem.TidTalk, true) : ((Nullable)null));
		if (!val.HasValue)
		{
			return false;
		}
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(val.Value);
		IsLoading = true;
		int id = UniqueId;
		AActor val2 = null;
		PlotPlayEventResult = AudioSystem.Instance.PostEvent("play_vo_external_phone_message", val2, (Nullable)new PostEventArgs
		{
			ExternalSourceName = "external_vo_phone_message",
			ExternalSourceMediaName = externalSourcesMediaName,
			CallbackMask = (ECallbackMask)9,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				OnAudioPlayCallback(id, callbackType, callbackInfo);
			}
		});
		AddAudioLoadTimeoutTimer();
		return true;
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
		IsPlaying = false;
		IsLoading = false;
	}

	private void AddAudioLoadTimeoutTimer()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		if (AudioLoadTimeoutTimer == null)
		{
			if (IsLoading)
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotAudioComponent] 正在加载音频，无法添加音频加载超时定时器", default(ReadOnlySpan<(string, object)>));
			}
			else if (IsPlaying)
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotAudioComponent] 正在播放音频，无法添加音频加载超时定时器", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				AudioLoadTimeoutTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnAudioLoadTimeout, 3f, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	private void RemoveAudioLoadTimeoutTimer()
	{
		if (AudioLoadTimeoutTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(AudioLoadTimeoutTimer);
			AudioLoadTimeoutTimer = null;
		}
	}

	private void OnAudioLoadTimeout(float delta)
	{
		Log.Instance.Warn((ELogModule)115, (ELogAuthor)44, "[PlotAudioComponent] 音频加载超时", default(ReadOnlySpan<(string, object)>));
		StopAudio();
		OnAudioLoadTimeoutDelegate?.Invoke();
	}

	private void OnAudioPlayCallback(int id, EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (id == UniqueId)
		{
			if ((int)callbackType == 0)
			{
				OnAudioEnd();
			}
			else if ((int)callbackType == 3)
			{
				OnAudioStart();
			}
		}
	}

	private void OnAudioStart()
	{
		IsLoading = false;
		IsPlaying = true;
		RemoveAudioLoadTimeoutTimer();
		OnAudioStartDelegate?.Invoke();
	}

	private void OnAudioEnd()
	{
		IsPlaying = false;
		UniqueId++;
		OnAudioEndDelegate?.Invoke();
	}
}
