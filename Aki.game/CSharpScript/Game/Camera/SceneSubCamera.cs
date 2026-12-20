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

	public long QueueOrder;

	public static int Compare(SceneSubCamera a, SceneSubCamera b)
	{
		int num = a.Type - b.Type;
		if (num == 0)
		{
			return b.QueueOrder.CompareTo(a.QueueOrder);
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

	public SceneSubCamera()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
	}
}
