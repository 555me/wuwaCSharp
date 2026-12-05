using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.Plot;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelAudio
{
	private readonly HashSet<VisualNovelAudioEvent> Events = new HashSet<VisualNovelAudioEvent>();

	private readonly VisualNovelAssetCache Assets;

	private VisualNovelAudioEvent? Voice;

	private int VoiceSpeakerId;

	private bool VoiceEnabled = true;

	public VisualNovelAudio(VisualNovelAssetCache assets)
	{
		Assets = assets;
	}

	public VisualNovelAudioEvent? PlayEvent(string audioEvent, float fadeOutTime, bool completeByDuration = true)
	{
		if (string.IsNullOrEmpty(audioEvent))
		{
			Log.Instance.Error((ELogModule)353, (ELogAuthor)44, "视觉小说音频事件缺少 AudioEvent", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		string text = AudioSystem.Instance.parseAudioEventPath(audioEvent);
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)353, (ELogAuthor)44, "视觉小说音频事件的 AudioEvent 路径无效", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		VisualNovelAudioEvent visualNovelAudioEvent = new VisualNovelAudioEvent(text, fadeOutTime, OnEventCompleted, "", "", completeByDuration);
		Events.Add(visualNovelAudioEvent);
		visualNovelAudioEvent.Play();
		return visualNovelAudioEvent;
	}

	public VisualNovelAudioEvent? PlayVoice(VisualNovelItem item)
	{
		bool playedRecordedVoice;
		return PlayVoice(item, out playedRecordedVoice);
	}

	public VisualNovelAudioEvent? PlayVoice(VisualNovelItem item, out bool playedRecordedVoice)
	{
		playedRecordedVoice = false;
		if (!VoiceEnabled)
		{
			return null;
		}
		VisualNovelAudioEvent visualNovelAudioEvent = CreateRecordedVoice(item);
		bool flag = visualNovelAudioEvent == null;
		if (flag)
		{
			visualNovelAudioEvent = CreateInterjection(item);
		}
		if (visualNovelAudioEvent == null)
		{
			return null;
		}
		VisualNovelAudioEvent voice = Voice;
		Events.Add(visualNovelAudioEvent);
		Voice = visualNovelAudioEvent;
		if (!visualNovelAudioEvent.Play())
		{
			Voice = voice;
			return null;
		}
		playedRecordedVoice = !flag;
		VoiceSpeakerId = item.SpeakerId;
		voice?.Stop();
		return visualNovelAudioEvent;
	}

	public VisualNovelAudioEvent? GetVoice(int speakerId)
	{
		if (VoiceSpeakerId != speakerId)
		{
			return null;
		}
		return Voice;
	}

	private VisualNovelAudioEvent? CreateRecordedVoice(VisualNovelItem item)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (!item.PlayVoice || string.IsNullOrEmpty(item.TextKey))
		{
			return null;
		}
		Nullable config = ConfigPlotAudioById.GetConfig(item.TextKey, true);
		if (!config.HasValue)
		{
			return null;
		}
		PlotAudio value = config.Value;
		Nullable config2 = ConfigExternalSourceSettingById.GetConfig(value.ExternalSourceSetting, true);
		if (!config2.HasValue)
		{
			return null;
		}
		AudioSystem instance = AudioSystem.Instance;
		ExternalSourceSetting value2 = config2.Value;
		string text = instance.parseAudioEventPath(value2.SubtitleEvent);
		if (!string.IsNullOrEmpty(text))
		{
			value2 = config2.Value;
			if (!string.IsNullOrEmpty(value2.SubtitleSrc))
			{
				string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config.Value);
				SpineMouthAnimation mouthAnimation = Assets.GetMouthAnimation(externalSourcesMediaName);
				Action<VisualNovelAudioEvent> onCompleted = OnEventCompleted;
				value2 = config2.Value;
				return new VisualNovelAudioEvent(text, 0f, onCompleted, value2.SubtitleSrc, externalSourcesMediaName, completeByDuration: false, mouthAnimation);
			}
		}
		return null;
	}

	private VisualNovelAudioEvent? CreateInterjection(VisualNovelItem item)
	{
		if (string.IsNullOrEmpty(item.Interjection))
		{
			return null;
		}
		string text = AudioSystem.Instance.parseAudioEventPath(item.Interjection);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return new VisualNovelAudioEvent(text, 0f, OnEventCompleted, "", "", completeByDuration: false);
	}

	public UniTask WaitVoiceAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Voice?.Completion ?? UniTask.CompletedTask;
	}

	public void StopVoice()
	{
		VisualNovelAudioEvent? voice = Voice;
		Voice = null;
		voice?.Stop();
	}

	public void SetVoiceEnabled(bool enabled)
	{
		VoiceEnabled = enabled;
		if (!VoiceEnabled)
		{
			StopVoice();
		}
	}

	public void SetPlaybackRate(float playbackRate)
	{
		foreach (VisualNovelAudioEvent @event in Events)
		{
			@event.SetPlaybackRate(playbackRate);
		}
	}

	public void SetPaused(bool paused)
	{
		foreach (VisualNovelAudioEvent @event in Events)
		{
			@event.SetPaused(paused);
		}
	}

	public void SwitchState(IAudioState? audioState)
	{
		if (audioState == null)
		{
			Log.Instance.Error((ELogModule)353, (ELogAuthor)44, "视觉小说 SwitchAudioState 缺少 AudioState", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			GameAudioController.Instance.UpdateAudioStatebyClient(audioState);
		}
	}

	public void Dispose()
	{
		foreach (VisualNovelAudioEvent item in new List<VisualNovelAudioEvent>(Events))
		{
			item.Stop();
		}
		StopVoice();
	}

	private void OnEventCompleted(VisualNovelAudioEvent audioEvent)
	{
		Events.Remove(audioEvent);
		if (Voice == audioEvent)
		{
			Voice = null;
		}
	}
}
