using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SceneSubCamera
{
	public ESceneSubCameraType Type = ESceneSubCameraType.Default;

	public BP_CineCamera_C? Camera;

	public Rotator StartRotation = new Rotator();

	public float FadeIn;

	public EViewTargetBlendFunction FadeInFunc;

	public float FadeInExp;

	public UCurveFloat? FadeInCurve;

	public float FadeOut;

	public EViewTargetBlendFunction FadeOutFunc;

	public float FadeOutExp;

	public UCurveFloat? FadeOutCurve;

	public bool IsBinding;

	public bool IsKeepUi;

	public bool IsCameraAberrationEnable;

	public CameraAberrationView? CameraAberrationView;

	public bool CanAcceptInput;

	public bool EnableInPlotMode;

	public SceneFixInputData? FixInputData;

	public SceneCameraFollowConfig? FollowConfig;

	public static int Compare(SceneSubCamera a, SceneSubCamera b)
	{
		int num = a.Type - b.Type;
		if (num == 0)
		{
			num--;
		}
		return num;
	}

	public void Clear()
	{
		if (Camera != null && ((UnrealObject)Camera).IsValid())
		{
			ActorSystem.Instance.Put("SceneSubCamera.Clear", (AActor)(object)Camera, (TClearFunction)null);
			Camera = null;
		}
	}

	public void CopyData(SceneSubCamera camera)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (camera.Camera != null && ((UnrealObject)camera.Camera).IsValid())
		{
			BP_CineCamera_C? camera2 = Camera;
			FRotator val = ((AActor)camera.Camera).K2_GetActorRotation();
			FVectorDouble val2 = ((AActor)camera.Camera).D_K2_GetActorLocation();
			FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
			FVector val4 = FVectorDouble.op_Implicit(ref val3);
			FTransformDouble val5 = new FTransformDouble(ref val, ref val2, ref val4);
			((AActor)camera2).D_K2_SetActorTransform(ref val5, false, ref WorldGlobal.SweepHitResult, true);
			FadeIn = camera.FadeIn;
			FadeOut = camera.FadeOut;
			IsKeepUi = camera.IsKeepUi;
		}
	}

	public SceneSubCamera()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
	}
}
