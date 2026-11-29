using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology;

public class ItemInspectTalkAudioPlayer
{
	private const int MAX_LOAD_AUDIO_TIME = 3000;

	private TimerHandle? WaitAudioLoadTimer;

	private int PlotPlayEventResult;

	private int CallbackEnableId;

	public void Play(ITalkItem? talkItem)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		Nullable val = ((talkItem != null && talkItem.PlayVoice == true && !string.IsNullOrEmpty(talkItem.TidTalk)) ? ConfigPlotAudioById.GetConfig(talkItem.TidTalk, true) : ((Nullable)null));
		if (!val.HasValue)
		{
			return;
		}
		PlotAudio value = val.Value;
		Nullable config = ConfigExternalSourceSettingById.GetConfig(value.ExternalSourceSetting, true);
		if (!config.HasValue)
		{
			return;
		}
		AudioSystem instance = AudioSystem.Instance;
		ExternalSourceSetting value2 = config.Value;
		string text = instance.parseAudioEventPath(value2.SubtitleEvent);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(val.Value);
		CallbackEnableId++;
		int id = CallbackEnableId;
		AActor val2 = null;
		AudioSystem instance2 = AudioSystem.Instance;
		PostEventArgs value3 = default;
		value2 = config.Value;
		value3.ExternalSourceName = value2.SubtitleSrc;
		value3.ExternalSourceMediaName = externalSourcesMediaName;
		value3.CallbackMask = (ECallbackMask)8;
		value3.CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Invalid comparison between Unknown and I4
			if (id == CallbackEnableId)
			{
				if ((int)callbackType == 0)
				{
					RemoveWaitAudioLoadTimer();
					PlotPlayEventResult = 0;
					CallbackEnableId++;
				}
				else if ((int)callbackType == 3)
				{
					RemoveWaitAudioLoadTimer();
				}
			}
		};
		PlotPlayEventResult = instance2.PostEvent(text, val2, (Nullable)value3);
		WaitAudioLoadTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			Log.Instance.Warn((ELogModule)109, (ELogAuthor)49, "物品检视，加载剧情音频超时", default(ReadOnlySpan<(string, object)>));
			Stop();
		}), 3000f, (Stat)null, (string)null, true, 1f);
	}

	public void Stop()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		RemoveWaitAudioLoadTimer();
		CallbackEnableId++;
		if (PlotPlayEventResult != 0)
		{
			AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
		PlotPlayEventResult = 0;
	}

	private void RemoveWaitAudioLoadTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(WaitAudioLoadTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(WaitAudioLoadTimer);
		}
		WaitAudioLoadTimer = null;
	}
}
