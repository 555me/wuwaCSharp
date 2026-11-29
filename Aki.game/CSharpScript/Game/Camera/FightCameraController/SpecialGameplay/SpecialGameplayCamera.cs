using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class SpecialGameplayCamera : IStaticVariableResetter
{
	public static Dictionary<int, Func<ISpecialGameplayCamera>>? GameplayMap;

	static SpecialGameplayCamera()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		GameplayMap = new Dictionary<int, Func<ISpecialGameplayCamera>>();
		GameplayMap.Add(0, () => new AiShengGuYangCamera());
		GameplayMap.Add(1, () => new PilotThrowCamera());
		GameplayMap.Add(2, () => new RhythmGameCamera());
		GameplayMap.Add(3, () => new ZoneFollowCamera());
		GameplayMap.Add(4, () => new PhotoCamera());
		GameplayMap.Add(5, () => new DynamicCamera());
	}

	public static void ResetStaticDefaultValue()
	{
		GameplayMap = null;
	}
}
