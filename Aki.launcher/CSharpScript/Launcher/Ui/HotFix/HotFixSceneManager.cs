using System;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixSceneManager : IStaticVariableResetter
{
	private const string BLACK_SEQUENCE = "/Game/Aki/HotPatch/Sequence/XuanJue1_Black.XuanJue1_Black";

	private const string HOTPATCH_START_SEQUENCE = "/Game/Aki/HotPatch/Sequence/XuanJue1_Sky.XuanJue1_Sky";

	private const string HOTPATCH_BGM = "/Game/Aki/WwiseAudio/Events/play_login_bgm.play_login_bgm";

	[StaticVariableRuleIgnore]
	private static readonly FName SEQUNCE_CAMERA_NAME;

	private const int HOTPATCH_BGM_FADE_TIME = 1500;

	private UObject? WorldContext;

	private static AActor? Camera;

	private ALevelSequenceActor? StartSequence;

	private static int? BgmAudioId;

	private static UAkAudioEvent? AudioEvent;

	static HotFixSceneManager()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		SEQUNCE_CAMERA_NAME = new FName("SequenceCamera");
		BgmAudioId = null;
		AudioEvent = null;
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Camera = null;
		BgmAudioId = null;
		AudioEvent = null;
	}

	public void SetupScene(UObject worldContext)
	{
		WorldContext = worldContext;
		int hour = UKismetMathLibrary.GetHour(UKismetMathLibrary.Now());
		UKuroRenderingRuntimeBPPluginBPLibrary.SetGlobalGITime(WorldContext, (float)hour);
		SpawnCamera(worldContext);
		SetViewTarget(worldContext);
		PlayHotPatchBgm();
	}

	public void Destroy()
	{
		DestroySequence();
	}

	protected static void SpawnCamera(UObject worldContext)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TSubclassOf<AActor> val = TSubclassOf<AActor>.op_Implicit(ACineCameraActor.StaticClass());
		FTransformDouble val2 = new FTransformDouble();
		AActor val3 = UKuroRenderingRuntimeBPPluginBPLibrary.D_SpawnActorFromClass(worldContext, val, ref val2, (ESpawnActorCollisionHandlingMethod)0, (AActor)null, (APawn)null, true);
		AActor obj = ((val3 is ACineCameraActor) ? val3 : null);
		((ACameraActor)obj).CameraComponent.bConstrainAspectRatio = false;
		((ACineCameraActor)obj).GetCineCameraComponent().SetFilmbackPresetByName("16:9 DSLR");
		Camera = obj;
	}

	public static void SetViewTarget(UObject worldContext)
	{
		APlayerController playerController = UGameplayStatics.GetPlayerController(worldContext, 0);
		if (playerController == null)
		{
			LauncherLog.Instance.Error("PlayerController为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			playerController.SetViewTargetWithBlend(Camera, 0f, (EViewTargetBlendFunction)0, 0f, false, false);
		}
	}

	public void PlayBlackSeq(Action? finishCallback)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		ULevelSequence val = LauncherResourceLib.Instance.Load<ULevelSequence>("/Game/Aki/HotPatch/Sequence/XuanJue1_Black.XuanJue1_Black", 100, "js_call_launch");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			LauncherLog.Instance.Error("热更场景开幕黑屏Sequence加载失败", ("path", (object)"/Game/Aki/HotPatch/Sequence/XuanJue1_Black.XuanJue1_Black"));
			finishCallback?.Invoke();
			return;
		}
		ALevelSequenceActor val2 = new ALevelSequenceActor();
		ULevelSequencePlayer.CreateLevelSequencePlayer(WorldContext, val, new FMovieSceneSequencePlaybackSettings(), ref val2);
		if (finishCallback != null)
		{
			((UMovieSceneSequencePlayer)val2.SequencePlayer).OnFinished.Add(finishCallback);
		}
		((UMovieSceneSequencePlayer)val2.SequencePlayer).Play();
		LauncherLog.Instance.Info("热更场景开幕黑屏Sequence播放", default(ReadOnlySpan<(string, object)>));
	}

	public void PlayStartLaunchSeq()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		ULevelSequence val = LauncherResourceLib.Instance.Load<ULevelSequence>("/Game/Aki/HotPatch/Sequence/XuanJue1_Sky.XuanJue1_Sky", 100, "js_call_launch");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			LauncherLog.Instance.Error("热更场景循环Sequence加载失败", ("path", (object)"/Game/Aki/HotPatch/Sequence/XuanJue1_Sky.XuanJue1_Sky"));
			return;
		}
		ALevelSequenceActor startSequence = new ALevelSequenceActor();
		ULevelSequencePlayer.CreateLevelSequencePlayer(WorldContext, val, new FMovieSceneSequencePlaybackSettings(), ref startSequence);
		StartSequence = startSequence;
		StartSequence.ResetBindings();
		StartSequence.AddBindingByTag(SEQUNCE_CAMERA_NAME, Camera, false, false);
		((UMovieSceneSequencePlayer)StartSequence.SequencePlayer).PlayLooping(-1);
		LauncherLog.Instance.Info("热更场景循环Sequence播放", default(ReadOnlySpan<(string, object)>));
	}

	private void DestroySequence()
	{
		LauncherLog.Instance.Info("热更场景结束", default(ReadOnlySpan<(string, object)>));
	}

	public static void StopHotPatchBgm()
	{
		if (AudioEvent != null)
		{
			UAkGameplayStatics.ExecuteActionOnEvent(AudioEvent, (EAkActionOnEventType)0, (AActor)null, 1500, (EAkCurveInterpolation)4, 0);
			AudioEvent = null;
		}
		if (BgmAudioId.HasValue)
		{
			BgmAudioId = null;
		}
		LauncherLog.Instance.Info("背景音乐销毁", ("path", (object)"/Game/Aki/WwiseAudio/Events/play_login_bgm.play_login_bgm"));
	}

	public void PlayHotPatchBgm()
	{
		LauncherResourceLib.Instance.LoadAsync<UAkAudioEvent>("/Game/Aki/WwiseAudio/Events/play_login_bgm.play_login_bgm", (Action<UAkAudioEvent?, string>)((UAkAudioEvent? audioEvent, string path) =>
		{
			AudioEvent = audioEvent;
			if (audioEvent == null || !((UnrealObject)audioEvent).IsValid())
			{
				LauncherLog.Instance.Error("背景音乐加载有问题", ("path", (object)"/Game/Aki/WwiseAudio/Events/play_login_bgm.play_login_bgm"));
			}
			else
			{
				FOnAkPostEventCallback val = null;
				BgmAudioId = UAkGameplayStatics.PostEvent(audioEvent, (AActor)null, 0, ref val, false, "");
				LauncherLog.Instance.Info("播放背景音乐", ("path", (object)"/Game/Aki/WwiseAudio/Events/play_login_bgm.play_login_bgm"));
			}
		}), 0, "Launch.Audio");
	}
}
