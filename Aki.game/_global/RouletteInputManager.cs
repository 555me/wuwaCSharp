using System;
using System.Collections.Generic;

public class RouletteInputManager : IStaticVariableResetter
{
	public const int KEYBOARD_DEAD_LIMIT = 100;

	private static Dictionary<EInputControllerMainType, Func<ERouletteType, Vector2D?, ERouletteViewType?, int?, float?, RouletteInputBase>> InputManagerFactory;

	static RouletteInputManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		InputManagerFactory = new Dictionary<EInputControllerMainType, Func<ERouletteType, Vector2D, ERouletteViewType?, int?, float?, RouletteInputBase>>
		{
			{
				(EInputControllerMainType)0,
				(ERouletteType rouletteType, Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputKeyboard(rouletteType, beginPos, viewType, touchId, deadLimit)
			},
			{
				(EInputControllerMainType)1,
				(ERouletteType rouletteType, Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputKeyboard(rouletteType, beginPos, viewType, touchId, deadLimit)
			},
			{
				(EInputControllerMainType)2,
				(ERouletteType rouletteType, Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputGamepad(rouletteType, beginPos, viewType, touchId, deadLimit)
			},
			{
				(EInputControllerMainType)3,
				(ERouletteType rouletteType, Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputTouch(rouletteType, beginPos, viewType, touchId, deadLimit)
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		InputManagerFactory = null;
	}

	public static RouletteInputBase CreateInput(EInputControllerMainType controllerType, ERouletteType rouletteType, Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? gamepadDeadLimit)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (InputManagerFactory.TryGetValue(controllerType, out Func<ERouletteType, Vector2D, ERouletteViewType?, int?, float?, RouletteInputBase> value))
		{
			return value(rouletteType, beginPos, viewType, touchId, gamepadDeadLimit);
		}
		return new RouletteInputKeyboard(rouletteType, beginPos, viewType, touchId, gamepadDeadLimit);
	}
}
