using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Scene;
using UnrealEngine;

namespace CSharpScript.Game.Render.Effect.PostProcess;

public class SceneEffectStateManager : Singleton
{
	public SceneEffectStatePostVolume_C? PostProcessVolume;

	private static SceneEffectStateManager? _instance;

	public static SceneEffectStateManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SceneEffectStateManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public SceneEffectStatePostVolume_C GetPostProcessVolume()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (PostProcessVolume == null)
		{
			PostProcessVolume = ActorSystem.Instance.Get(SceneEffectStatePostVolume_C.StaticClass(), new FTransformDouble(), (AActor)null, true) as SceneEffectStatePostVolume_C;
		}
		return PostProcessVolume;
	}

	public void SetSceneEffectState(ESceneEffectStateType stateType, float value)
	{
		switch (stateType)
		{
		case ESceneEffectStateType.AirWall:
			SetAirWall(value);
			break;
		case ESceneEffectStateType.ToxicFog:
			SetToxicFog(value);
			break;
		}
	}

	public void SetAirWall(float value)
	{
		SceneEffectStatePostVolume_C postProcessVolume = GetPostProcessVolume();
		if (postProcessVolume != null && ((UnrealObject)postProcessVolume).IsValid())
		{
			GetPostProcessVolume().SetAirWall(value);
		}
	}

	public void SetToxicFog(float value)
	{
		SceneEffectStatePostVolume_C postProcessVolume = GetPostProcessVolume();
		if (postProcessVolume != null && ((UnrealObject)postProcessVolume).IsValid())
		{
			GetPostProcessVolume().SetToxicFog(value);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SceneEffectStateManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SceneEffectStateManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
