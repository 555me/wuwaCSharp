using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class CameraShakePlayer
{
	private int LoadingId = -1;

	private UMatineeCameraShake? CameraShake;

	private bool IsPlaying;

	public void Play(IFlowCameraShake param)
	{
		if (IsPlaying)
		{
			Stop();
		}
		IsPlaying = true;
		LoadingId = ResourceSystem.Instance.LoadAsync<UClass>(param.CameraShakeBp + "_C", (Action<UClass, string>)((UClass? csClass, string _) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			LoadingId = -1;
			if (csClass != null && ((UnrealObject)csClass).IsValid())
			{
				CameraShake = Global.CharacterCameraManager.StartMatineeCameraShake(TSubclassOf<UMatineeCameraShake>.op_Implicit(csClass), 1f, (ECameraShakePlaySpace)0, default(FRotator), 1f);
			}
		}), 100, "js_undefined");
	}

	public void Stop()
	{
		if (IsPlaying)
		{
			IsPlaying = false;
			if (LoadingId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(LoadingId);
				LoadingId = -1;
			}
			if (CameraShake != null)
			{
				Global.CharacterCameraManager.StopCameraShake((UCameraShakeBase)(object)CameraShake, true);
				CameraShake = null;
			}
		}
	}
}
