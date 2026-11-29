using System;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class BattleLinkView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private const float PROGRESS_SEQ_DURATION = 1f;

	private bool IsInRestart;

	private float LinkDuration;

	private float DefaultPlayRate = 1f;

	private double StartTime;

	private int OpenViewTime;

	private float AnimDelay;

	private float PlayRate = 1f;

	private LevelSequencePlayer? SequencePlayer;

	private bool IsCameraModify;

	private bool RadialBlurIntensityOverrideTemp;

	private float RadialBlurIntensityTemp;

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBattleLinkStop, (Action)OnBattleLinkStop);
		EventSystem.Instance.Add<double>(EEventName.OnBattleLinkRestart, OnRestart);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnUiTimeDilation);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBattleLinkStop, (Action)OnBattleLinkStop);
		EventSystem.Instance.Remove(EEventName.OnBattleLinkRestart, (Delegate)new Action<double>(OnRestart));
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnUiTimeDilation);
	}

	protected override void OnStart()
	{
		if (OpenParam != null)
		{
			StartTime = (double)OpenParam;
		}
		IsInRestart = false;
		LinkDuration = BattleLinkModel.Instance.GetLinkDuration() / TimeUtil.Instance.InverseMillisecond;
		DefaultPlayRate = 1f / LinkDuration;
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceStartEvent(OnSequenceStart);
		SequencePlayer.BindSequenceCloseEvent(OnSequenceEnd);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer = null;
	}

	protected override void OnAfterShow()
	{
		IsInRestart = false;
		OpenViewTime = (int)Time.Instance.Now;
		SequencePlayer?.PlayLevelSequenceByName("StartLink");
	}

	protected override void OnBeforeHide()
	{
		ACameraActor cameraActor = CameraModel.Instance.MainModel.FightCamera.DisplayComponent.CameraActor;
		if (cameraActor != null)
		{
			RecoverCameraSettings(cameraActor);
		}
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (eventName == "PlayProgress")
		{
			AnimDelay = Math.Max(0f, (float)Time.Instance.Now - (float)OpenViewTime);
			PlayProgressAnim();
		}
	}

	private void OnBattleLinkStop()
	{
		IsInRestart = false;
		UiViewSequence?.StopSequenceByKey("Progress");
		CloseMe();
	}

	private void Close()
	{
		if (IsInRestart)
		{
			IsInRestart = false;
			SequencePlayer?.PlayLevelSequenceByName("StartLink");
		}
		else
		{
			CloseMe();
		}
	}

	private void OnSequenceStart(string sequenceName)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (sequenceName == "StartLink")
		{
			ACameraActor cameraActor = CameraModel.Instance.MainModel.FightCamera.DisplayComponent.CameraActor;
			if (cameraActor != null)
			{
				SaveCameraSettings(cameraActor);
				ModifyCameraSettings(cameraActor);
				SequencePlayer.SetActorTag(sequenceName, new FName("CameraActor"), (AActor)(object)cameraActor);
			}
		}
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "StartLink")
		{
			ACameraActor cameraActor = CameraModel.Instance.MainModel.FightCamera.DisplayComponent.CameraActor;
			if (cameraActor != null)
			{
				RecoverCameraSettings(cameraActor);
			}
		}
	}

	private void SaveCameraSettings(ACameraActor camera)
	{
		UCameraComponent cameraComponent = camera.CameraComponent;
		if (cameraComponent != null)
		{
			RadialBlurIntensityOverrideTemp = cameraComponent.PostProcessSettings.bOverride_KuroRadialBlurIntensity;
			RadialBlurIntensityTemp = cameraComponent.PostProcessSettings.KuroRadialBlurIntensity;
		}
	}

	private void ModifyCameraSettings(ACameraActor camera)
	{
		if (!IsCameraModify)
		{
			IsCameraModify = true;
			UCameraComponent cameraComponent = camera.CameraComponent;
			if (cameraComponent != null)
			{
				cameraComponent.PostProcessSettings.bOverride_KuroRadialBlurIntensity = true;
			}
		}
	}

	private void RecoverCameraSettings(ACameraActor camera)
	{
		if (IsCameraModify)
		{
			IsCameraModify = false;
			UCameraComponent cameraComponent = camera.CameraComponent;
			if (cameraComponent != null)
			{
				cameraComponent.PostProcessSettings.bOverride_KuroRadialBlurIntensity = RadialBlurIntensityOverrideTemp;
				cameraComponent.PostProcessSettings.KuroRadialBlurIntensity = RadialBlurIntensityTemp;
			}
		}
	}

	private void OnRestart(double startTime)
	{
		IsInRestart = true;
		StartTime = startTime;
		UiViewSequence?.StopSequenceByKey("Progress");
	}

	private void OnUiTimeDilation()
	{
		float playRate = PlayRate * Time.Instance.TimeDilation;
		AUIBaseActor? rootActor = RootActor;
		if (rootActor == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = rootActor.GetSequencePlayerByKey("Progress");
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
	}

	private void UpdatePlayRate()
	{
		PlayRate = DefaultPlayRate;
		float playRate = DefaultPlayRate * Time.Instance.TimeDilation;
		if (StartTime != 0.0)
		{
			float num = (float)TimeUtil.Instance.GetServerTimeStamp();
			double num2 = Math.Max(0.0, (double)num - StartTime) + (double)AnimDelay;
			double num3 = Math.Max(1.0, (double)LinkDuration - num2 / (double)TimeUtil.Instance.InverseMillisecond - 0.20000000298023224);
			PlayRate = (float)(1.0 / num3);
			playRate = PlayRate * Time.Instance.TimeDilation;
		}
		AUIBaseActor? rootActor = RootActor;
		if (rootActor == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = rootActor.GetSequencePlayerByKey("Progress");
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
	}

	private void PlayProgressAnim()
	{
		PlaySequence("Progress", Close);
		UpdatePlayRate();
	}
}
