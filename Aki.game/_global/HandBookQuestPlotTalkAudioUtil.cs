using System;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.PlotView;

public class HandBookQuestPlotTalkAudioUtil : IStaticVariableResetter
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__12_2;

		public static TTimerAction _003C_003E9__12_1;

		internal void _003CPlayAudio_003Eb__12_2(float _)
		{
			RemovePlayEndCallBackTimer();
		}

		internal void _003CPlayAudio_003Eb__12_1(float _)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)5, "加载剧情音频超时", default(ReadOnlySpan<(string, object)>));
			ClearCurPlayAudio();
		}
	}

	private const int BREAK_TIME = 1000;

	private const int MAX_LOAD_AUDIO_TIME = 3000;

	private const int PLAY_FLAG = 8;

	private static PlayResult PlotPlayEventResult;

	private static PlotAudioDelegate AudioDelegate;

	private static TimerHandle? WaitAudioLoadTimerId;

	private static TimerHandle? PlayEndCallBackTimerId;

	private static string CurrentPlayAudio;

	private static Action<string?>? LastCallBack;

	static HandBookQuestPlotTalkAudioUtil()
	{
		WaitAudioLoadTimerId = null;
		PlayEndCallBackTimerId = null;
		CurrentPlayAudio = "";
		LastCallBack = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		PlotPlayEventResult = new PlayResult();
		AudioDelegate = new PlotAudioDelegate();
	}

	public static void ResetStaticDefaultValue()
	{
		PlotPlayEventResult = null;
		AudioDelegate = null;
		WaitAudioLoadTimerId = null;
		PlayEndCallBackTimerId = null;
		CurrentPlayAudio = "";
		LastCallBack = null;
	}

	public static void PlayAudio(PlotAudio config, Action<string?> callback)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		AudioDelegate.Init((float duration) =>
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			RemoveWaitAudioLoadTimer();
			if (PlayEndCallBackTimerId != null)
			{
				RemovePlayEndCallBackTimer(callBack: true, config.Id);
			}
			LastCallBack = callback;
			CurrentPlayAudio = config.Id;
			TimerSystemInstance gameplayTimeInstance2 = TimerSystem.GameplayTimeInstance;
			TTimerAction val3 = _003C_003Ec._003C_003E9__12_2;
			if (val3 == null)
			{
				TTimerAction val4 = (float _) =>
				{
					RemovePlayEndCallBackTimer();
				};
				_003C_003Ec._003C_003E9__12_2 = val4;
				val3 = val4;
			}
			PlayEndCallBackTimerId = gameplayTimeInstance2.Delay(val3, duration, (Stat)null, (string)null, true, 1f);
		});
		AudioDelegate.Enable();
		Nullable config2 = ConfigExternalSourceSettingById.GetConfig(config.ExternalSourceSetting, true);
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config);
		AudioController instance = AudioController.Instance;
		ExternalSourceSetting value = config2.Value;
		string subtitleEvent = value.SubtitleEvent;
		value = config2.Value;
		instance.PostEventByExternalSourcesByUi(subtitleEvent, externalSourcesMediaName, value.SubtitleSrc, PlotPlayEventResult, (Action)null, (int?)8, AudioDelegate.AudioDelegate);
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__12_1;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)5, "加载剧情音频超时", default(ReadOnlySpan<(string, object)>));
				ClearCurPlayAudio();
			};
			_003C_003Ec._003C_003E9__12_1 = val2;
			val = val2;
		}
		WaitAudioLoadTimerId = gameplayTimeInstance.Delay(val, 3000f, (Stat)null, (string)null, true, 1f);
	}

	public static void ClearCurPlayAudio()
	{
		CurrentPlayAudio = "";
		AudioDelegate.Disable();
		AudioController.Instance.StopEvent(PlotPlayEventResult, true, (int?)1000);
		RemoveWaitAudioLoadTimer();
		RemovePlayEndCallBackTimer(callBack: false);
	}

	private static void RemoveWaitAudioLoadTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(WaitAudioLoadTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(WaitAudioLoadTimerId);
		}
		WaitAudioLoadTimerId = null;
	}

	private static void RemovePlayEndCallBackTimer(bool callBack = true, string? nextAudio = null)
	{
		if ((LastCallBack != null) & callBack)
		{
			LastCallBack(nextAudio);
			LastCallBack = null;
		}
		if (TimerSystem.GameplayTimeInstance.Has(PlayEndCallBackTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(PlayEndCallBackTimerId);
		}
		CurrentPlayAudio = "";
		PlayEndCallBackTimerId = null;
	}

	public static bool IsPlayingAudio(string? audioId)
	{
		return CurrentPlayAudio == audioId;
	}

	public static void ResetPlayEndCallBack(Action<string?> callback)
	{
		LastCallBack = callback;
	}
}
