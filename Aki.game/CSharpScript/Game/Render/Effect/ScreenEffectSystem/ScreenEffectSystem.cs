using System;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using UnrealEngine;

namespace CSharpScript.Game.Render.Effect.ScreenEffectSystem;

public class ScreenEffectSystem : IStaticVariableResetter
{
	private static BP_ScreenEffectSystem_C? _instance;

	static ScreenEffectSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_instance = null;
	}

	public static BP_ScreenEffectSystem_C GetInstance()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		BP_ScreenEffectSystem_C? instance = _instance;
		if (instance == null || !((UnrealObject)instance).IsValid())
		{
			_instance = ActorSystem.Instance.Get(BP_ScreenEffectSystem_C.StaticClass(), new FTransformDouble(), (AActor)null, true) as BP_ScreenEffectSystem_C;
		}
		return _instance;
	}
}
