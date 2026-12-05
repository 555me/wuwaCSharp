using System;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

namespace CSharpScript.Launcher.Util;

public class LauncherAudio : Singleton
{
	private const string PAUSE_AUDIO_EVENT = "/Game/Aki/WwiseAudio/Events/pause_all_wwise_audio.pause_all_wwise_audio";

	private const string RESUME_AUDIO_EVENT = "/Game/Aki/WwiseAudio/Events/resume_all_wwise_audio.resume_all_wwise_audio";

	private UAkAudioEvent? PauseAudioEvent;

	private UAkAudioEvent? ResumeAudioEvent;

	private bool IsInit;

	private bool? IsPaused;

	private static LauncherAudio? _instance;

	public static LauncherAudio Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherAudio();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		UAkGameplayStatics.ClearSoundBanksAndMedia();
		UAkGameplayStatics.UnloadInitBank();
		UAkGameplayStatics.LoadInitBank();
		UAkGameplayStatics.ReloadAudioAssetData();
	}

	public void InitIosAuditPackage()
	{
		if (IsInit || !CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform())
		{
			return;
		}
		if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTip())
		{
			LauncherLog.Instance.Info("LauncherAudio 不是提审包 ~", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKuroAudioStatics.SetIosAuditPackage(true);
		UKuroAudioStatics.ChangeIosAudioSessionProperties();
		LauncherResourceLib.Instance.LoadAsync<UAkAudioEvent>("/Game/Aki/WwiseAudio/Events/pause_all_wwise_audio.pause_all_wwise_audio", (Action<UAkAudioEvent?, string>)((UAkAudioEvent? audioEvent, string path) =>
		{
			PauseAudioEvent = audioEvent;
			OnEventsLoaded();
		}), 0, "Launch.Audio");
		LauncherResourceLib.Instance.LoadAsync<UAkAudioEvent>("/Game/Aki/WwiseAudio/Events/resume_all_wwise_audio.resume_all_wwise_audio", (Action<UAkAudioEvent?, string>)((UAkAudioEvent? audioEvent, string path) =>
		{
			ResumeAudioEvent = audioEvent;
			OnEventsLoaded();
		}), 0, "Launch.Audio");
		IsInit = true;
	}

	private void OnEventsLoaded()
	{
		if (PauseAudioEvent != null && ResumeAudioEvent != null)
		{
			FKuroAudioPauseDelegate val = DelegateUtils.ToManualReleaseDelegate<FKuroAudioPauseDelegate>((Delegate)new Action(OnAudioPause));
			UKuroAudioDelegates.SetAudioPauseDelegate(ref val);
			FKuroAudioResumeDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FKuroAudioResumeDelegate>((Delegate)new Action(OnAudioResume));
			UKuroAudioDelegates.SetAudioResumeDelegate(ref val2);
		}
	}

	public void Destroy()
	{
		if (IsInit)
		{
			if (PauseAudioEvent != null && ResumeAudioEvent != null)
			{
				DelegateUtils.ReleaseManualReleaseDelegate(new Action(OnAudioPause));
				UKuroAudioDelegates.UnbindAudioPauseDelegate();
				DelegateUtils.ReleaseManualReleaseDelegate(new Action(OnAudioResume));
				UKuroAudioDelegates.UnbindAudioResumeDelegate();
			}
			IsInit = false;
		}
	}

	private void OnAudioPause()
	{
		if (PauseAudioEvent != null)
		{
			if (IsPaused == true)
			{
				LauncherLog.Instance.Info("重复暂停音乐", default(ReadOnlySpan<(string, object)>));
				return;
			}
			LauncherLog.Instance.Info("暂停所有音乐", default(ReadOnlySpan<(string, object)>));
			UAkAudioEvent? pauseAudioEvent = PauseAudioEvent;
			FOnAkPostEventCallback val = null;
			UAkGameplayStatics.PostEvent(pauseAudioEvent, (AActor)null, 0, ref val, false, "");
			UAkGameplayStatics.RenderAudio();
			IsPaused = true;
		}
	}

	private void OnAudioResume()
	{
		if (ResumeAudioEvent != null)
		{
			if (IsPaused == false)
			{
				LauncherLog.Instance.Info("重复恢复音乐", default(ReadOnlySpan<(string, object)>));
				return;
			}
			LauncherLog.Instance.Info("恢复所有音乐", default(ReadOnlySpan<(string, object)>));
			UAkAudioEvent? resumeAudioEvent = ResumeAudioEvent;
			FOnAkPostEventCallback val = null;
			UAkGameplayStatics.PostEvent(resumeAudioEvent, (AActor)null, 0, ref val, false, "");
			UAkGameplayStatics.RenderAudio();
			IsPaused = false;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherAudio? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherAudio()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
