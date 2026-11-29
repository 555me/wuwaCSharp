using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class CameraAberrationView
{
	private const float DEFAULT_CAMERA_FOV = 75f;

	private const float MINI_CAMERA_FOV = 15f;

	public BP_CineCamera_C? Camera;

	public readonly Vector BasicLocation = Vector.Create();

	public float FadeInTime;

	public float FadeOutTime;

	public float SceneCameraFadeOutTime;

	private float InitialFov = 75f;

	private bool IsLerpPerspectiveToOrthographicView;

	private bool IsLerpOrthographicToPerspectiveView;

	private readonly Vector LerpBeginCameraLocation = Vector.Create();

	private float LerpBeginDistance;

	private float LerpBeginFov = 75f;

	private float LerpOrthoWidth;

	private float LerpTime;

	private Action? LerpFinishCallback;

	private bool TriggeredCallback;

	private float LeaveTriggerTime;

	private readonly Rotator TempRotator = Rotator.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	public CameraAberrationView Set(Vector basicLocation, float fadeInTime, float fadeOutTime, float sceneCameraFadeOutTime)
	{
		BasicLocation.DeepCopy(basicLocation);
		FadeInTime = fadeInTime;
		FadeOutTime = fadeOutTime;
		SceneCameraFadeOutTime = sceneCameraFadeOutTime;
		LeaveTriggerTime = Math.Max(FadeOutTime - SceneCameraFadeOutTime, 0f);
		return this;
	}

	public void EnablePerspectiveToOrthographicView(BP_CineCamera_C? camera, Action? callback = null)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (camera != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("FadeInTime", FadeInTime);
			buffer[1] = ("BasicLocation", BasicLocation);
			instance.Info((ELogModule)28, (ELogAuthor)58, "[正交镜头]启动正交镜头，从透视过渡到正交", (ReadOnlySpan<(string, object)>)buffer);
			Camera = camera;
			InitialFov = ((UCameraComponent)((ACineCameraActor)Camera).GetCineCameraComponent()).FieldOfView;
			IsLerpPerspectiveToOrthographicView = true;
			Vector lerpBeginCameraLocation = LerpBeginCameraLocation;
			FVectorDouble val = ((AActor)Camera).D_K2_GetActorLocation();
			lerpBeginCameraLocation.DeepCopy(ref val);
			TempVector.DeepCopy(BasicLocation);
			TempVector.SubtractionEqual(LerpBeginCameraLocation);
			LerpBeginDistance = (float)TempVector.Size();
			LerpBeginFov = InitialFov;
			LerpOrthoWidth = LerpBeginDistance * (float)Math.Tan(LerpBeginFov * 0.5f * ((float)Math.PI / 180f));
			LerpTime = 0f;
			LerpFinishCallback = callback;
			TriggeredCallback = false;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.TargetFPS 1200", (APlayerController)null);
		}
	}

	public void EnableOrthographicToPerspectiveToView(BP_CineCamera_C? camera, Action? callback = null)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (camera == null)
		{
			callback?.Invoke();
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("FadeOutTime", FadeOutTime);
		buffer[1] = ("BasicLocation", BasicLocation);
		instance.Info((ELogModule)28, (ELogAuthor)58, "[正交镜头]启动正交镜头，从正交过渡到透视1", (ReadOnlySpan<(string, object)>)buffer);
		Camera = camera;
		IsLerpOrthographicToPerspectiveView = true;
		Vector lerpBeginCameraLocation = LerpBeginCameraLocation;
		FVectorDouble val = ((AActor)Camera).D_K2_GetActorLocation();
		lerpBeginCameraLocation.DeepCopy(ref val);
		TempVector.DeepCopy(BasicLocation);
		TempVector.SubtractionEqual(LerpBeginCameraLocation);
		LerpBeginDistance = (float)TempVector.Size();
		LerpBeginFov = ((UCameraComponent)((ACineCameraActor)Camera).GetCineCameraComponent()).FieldOfView;
		LerpOrthoWidth = LerpBeginDistance * (float)Math.Tan(LerpBeginFov * 0.5f * ((float)Math.PI / 180f));
		LerpTime = 0f;
		LerpFinishCallback = callback;
		TriggeredCallback = false;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.TargetFPS -1", (APlayerController)null);
	}

	public void Update(float second)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		if (IsLerpPerspectiveToOrthographicView)
		{
			LerpTime = Math.Min(LerpTime + second, FadeInTime);
			float num = (MathUtils.Instance.IsNearlyZero((double)FadeInTime, (double?)null) ? 1f : (LerpTime / FadeInTime));
			float num2 = MathUtils.Instance.Lerp(LerpBeginFov, 15f, num);
			float num3 = LerpOrthoWidth / (float)Math.Tan(num2 * 0.5f * ((float)Math.PI / 180f));
			Rotator tempRotator = TempRotator;
			FRotator val = ((AActor)Camera).K2_GetActorRotation();
			tempRotator.DeepCopy(ref val);
			TempRotator.Vector(TempVector);
			TempVector2.DeepCopy(LerpBeginCameraLocation);
			TempVector.MultiplyEqual((double)(num3 - LerpBeginDistance));
			TempVector2.SubtractionEqual(TempVector);
			((AActor)Camera).D_K2_SetActorLocation(TempVector2.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
			((UCameraComponent)((ACineCameraActor)Camera).GetCineCameraComponent()).SetFieldOfView(num2);
			((ACineCameraActor)Camera).GetCineCameraComponent().FocusSettings.ManualFocusDistance = num3;
			if (num >= 1f || ((UCameraComponent)((ACineCameraActor)Camera).GetCineCameraComponent()).FieldOfView <= 15f)
			{
				IsLerpPerspectiveToOrthographicView = false;
				LerpFinishCallback?.Invoke();
			}
		}
		else
		{
			if (!IsLerpOrthographicToPerspectiveView)
			{
				return;
			}
			LerpTime = Math.Min(LerpTime + second, FadeOutTime);
			float num4 = (MathUtils.Instance.IsNearlyZero((double)FadeOutTime, (double?)null) ? 1f : (LerpTime / FadeOutTime));
			float num5 = MathUtils.Instance.Lerp(LerpBeginFov, InitialFov, num4);
			float num6 = LerpOrthoWidth / (float)Math.Tan(num5 * 0.5f * ((float)Math.PI / 180f));
			Rotator tempRotator2 = TempRotator;
			FRotator val = ((AActor)Camera).K2_GetActorRotation();
			tempRotator2.DeepCopy(ref val);
			TempRotator.Vector(TempVector);
			TempVector2.DeepCopy(LerpBeginCameraLocation);
			TempVector.MultiplyEqual((double)(num6 - LerpBeginDistance));
			TempVector2.SubtractionEqual(TempVector);
			((AActor)Camera).D_K2_SetActorLocation(TempVector2.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
			((UCameraComponent)((ACineCameraActor)Camera).GetCineCameraComponent()).SetFieldOfView(num5);
			((ACineCameraActor)Camera).GetCineCameraComponent().FocusSettings.ManualFocusDistance = num6;
			if (LerpTime > LeaveTriggerTime && !TriggeredCallback)
			{
				TriggeredCallback = true;
				LerpFinishCallback?.Invoke();
			}
			if (num4 >= 1f || ((UCameraComponent)((ACineCameraActor)Camera).GetCineCameraComponent()).FieldOfView >= InitialFov)
			{
				if (!TriggeredCallback)
				{
					TriggeredCallback = true;
					LerpFinishCallback?.Invoke();
				}
				IsLerpOrthographicToPerspectiveView = false;
			}
		}
	}
}
