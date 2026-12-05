using AkiClient.Game.Aki.Data.Gameplay.PianoGameplay;
using AkiClient.Game.Aki.Render.RuntimeBP.UI.UISceneView;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class PianoSplitScreenLogic
{
	private BP_UISceneView_C? SceneViewActor;

	private bool IsInSplitScreenInternal;

	private TimerHandle? ProgressTimerHandle;

	private float CurrentAlpha;

	private float TargetAlpha;

	public bool IsInSplitScreen => IsInSplitScreenInternal;

	public void RefreshFov(float width, float height)
	{
		if (SceneViewActor == null || !IsInSplitScreenInternal || !float.IsFinite(width) || !float.IsFinite(height) || width <= 0f || height <= 0f)
		{
			return;
		}
		BP_PianoGameplaySetting_C pianoGameplaySetting = PianoGameplayModel.Instance.PianoGameplaySetting;
		if (pianoGameplaySetting == null || !float.IsFinite(pianoGameplaySetting.Fov) || pianoGameplaySetting.Fov <= 0f || pianoGameplaySetting.Fov >= 180f)
		{
			return;
		}
		double num = (double)width / (double)height;
		if (double.IsFinite(num) && !(num <= 0.0))
		{
			double num2 = MathUtils.Instance.HorizontalFovToVertically((double)pianoGameplaySetting.Fov, 1.7777777910232544);
			double num3 = MathUtils.Instance.VerticalFovToHorizontally(num2, num);
			if (double.IsFinite(num3) && !(num3 <= 0.0) && !(num3 >= 180.0))
			{
				SceneViewActor.SetFov((float)num3);
			}
		}
	}

	public void StartSplitScreen(FTransformDouble transform, AUIContainerActor attachActor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (IsInSplitScreenInternal)
		{
			return;
		}
		UClass splitScreenBpClass = PianoGameplayModel.Instance.SplitScreenBpClass;
		if (splitScreenBpClass == null || !(ActorSystem.Instance.Spawn(splitScreenBpClass.ClassStackOnlyPtr, transform, (AActor)null) is BP_UISceneView_C sceneViewActor))
		{
			return;
		}
		SceneViewActor = sceneViewActor;
		FVectorDouble captureOffsetLocation = PianoGameplayModel.Instance.PianoGameplaySetting.CaptureOffsetLocation;
		transform.AddToTranslation(ref captureOffsetLocation);
		FRotator captureOffsetRotation = PianoGameplayModel.Instance.PianoGameplaySetting.CaptureOffsetRotation;
		FQuat val = captureOffsetRotation.Quaternion();
		transform.ConcatenateRotation(ref val);
		SceneViewActor.AppendSceneView(attachActor, transform);
		IsInSplitScreenInternal = true;
		CurrentAlpha = 0f;
		TargetAlpha = 0f;
		BP_PianoGameplaySetting_C pianoGameplaySetting = PianoGameplayModel.Instance.PianoGameplaySetting;
		if (pianoGameplaySetting != null)
		{
			if (!GlobalData.IsPlayInEditor || !pianoGameplaySetting.EnableFlowMaskRealtimeTuning)
			{
				UpdateFlowMaskParameters(PianoGameplayModel.Instance.GameplayStage);
			}
			SceneViewActor.SetFov(pianoGameplaySetting.Fov);
		}
		EventSystem.Instance.Add<EPianoGameplayStage>(EEventName.OnPianoGameplayStageChanged, OnPianoGameplayStageChanged);
	}

	public void StopSplitScreen()
	{
		if (SceneViewActor != null && IsInSplitScreenInternal)
		{
			SceneViewActor.StopSceneView();
			ActorSystem.Instance.Put("StopSplitScreen", (AActor)(object)SceneViewActor, (TClearFunction)null);
			SceneViewActor = null;
			IsInSplitScreenInternal = false;
			CurrentAlpha = 0f;
			EventSystem.Instance.Remove<EPianoGameplayStage>(EEventName.OnPianoGameplayStageChanged, OnPianoGameplayStageChanged);
		}
	}

	private void CheckProgress()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		USplineComponent splineComponent = PianoGameplayModel.Instance.SplineComponent;
		UCurveFloat pianoGameplayAlphaPositionCurve = PianoGameplayModel.Instance.PianoGameplayAlphaPositionCurve;
		if (SceneViewActor == null || !IsInSplitScreenInternal || splineComponent == null || Global.BaseCharacter == null || pianoGameplayAlphaPositionCurve == null)
		{
			if (ProgressTimerHandle != null)
			{
				TimerSystem.Instance.Remove(ProgressTimerHandle);
				ProgressTimerHandle = null;
			}
			return;
		}
		Vector actorLocationProxy = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
		FVectorDouble val = actorLocationProxy.ToUeVector(false);
		float num = splineComponent.D_FindInputKeyClosestToWorldLocation(ref val);
		float num2 = splineComponent.GetDistanceAlongSplineAtSplineInputKey(num) / PianoGameplayModel.Instance.SplineLength.Value;
		UCurveFloat? pianoGameplayAlphaPositionCurve2 = PianoGameplayModel.Instance.PianoGameplayAlphaPositionCurve;
		float? num3 = ((pianoGameplayAlphaPositionCurve2 != null) ? new float?(pianoGameplayAlphaPositionCurve2.GetFloatValue(num2)) : ((float?)null));
		if (num3.HasValue)
		{
			TargetAlpha = num3.Value;
		}
	}

	public void Tick(float delta)
	{
		if (SceneViewActor == null || !IsInSplitScreenInternal)
		{
			return;
		}
		if (GlobalData.IsPlayInEditor)
		{
			BP_PianoGameplaySetting_C? pianoGameplaySetting = PianoGameplayModel.Instance.PianoGameplaySetting;
			if (pianoGameplaySetting != null && pianoGameplaySetting.EnableFlowMaskRealtimeTuning)
			{
				return;
			}
		}
		if (PianoGameplayModel.Instance.GameplayStage != EPianoGameplayStage.Practice)
		{
			CheckProgress();
			if (CurrentAlpha != TargetAlpha)
			{
				CurrentAlpha = MathUtils.Instance.InterpConstantTo(CurrentAlpha, TargetAlpha, delta, 0.0005f);
				SceneViewActor.SetSceneViewMaterailSingleParameter("AlphaPosition", CurrentAlpha);
			}
		}
	}

	private void OnPianoGameplayStageChanged(EPianoGameplayStage stage)
	{
		UpdateFlowMaskParameters(stage);
	}

	private void UpdateFlowMaskParameters(EPianoGameplayStage stage)
	{
		if (SceneViewActor != null && IsInSplitScreenInternal)
		{
			switch (stage)
			{
			case EPianoGameplayStage.Practice:
				SceneViewActor.SetSceneViewMaterialParams(PianoGameplayModel.Instance.PianoGameplaySetting.FlowMaskCenterOffsetX, PianoGameplayModel.Instance.PianoGameplaySetting.FlowMaskCenterOffsetY);
				break;
			case EPianoGameplayStage.Normal:
				AudioSystem.Instance.PostEvent("play_sfx_gp_pianist_scenewhoosh");
				break;
			}
		}
	}
}
