using System;
using System.Collections.Generic;

public class RouletteInputManager : IStaticVariableResetter
{
	public const int KEYBOARD_DEAD_LIMIT = 100;

	private static Dictionary<EInputControllerMainType, Func<Vector2D?, ERouletteViewType?, int?, float?, RouletteInputBase>> InputManagerFactory;

	static RouletteInputManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		InputManagerFactory = new Dictionary<EInputControllerMainType, Func<Vector2D, ERouletteViewType?, int?, float?, RouletteInputBase>>
		{
			{
				(EInputControllerMainType)0,
				(Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputKeyboard(beginPos, viewType, touchId, deadLimit)
			},
			{
				(EInputControllerMainType)1,
				(Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputKeyboard(beginPos, viewType, touchId, deadLimit)
			},
			{
				(EInputControllerMainType)2,
				(Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputGamepad(beginPos, viewType, touchId, deadLimit)
			},
			{
				(EInputControllerMainType)3,
				(Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? deadLimit) => new RouletteInputTouch(beginPos, viewType, touchId, deadLimit)
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		InputManagerFactory = null;
	}

	public static RouletteInputBase CreateInput(EInputControllerMainType controllerType, Vector2D? beginPos, ERouletteViewType? viewType, int? touchId, float? gamepadDeadLimit)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (InputManagerFactory.TryGetValue(controllerType, out Func<Vector2D, ERouletteViewType?, int?, float?, RouletteInputBase> value))
		{
			return value(beginPos, viewType, touchId, gamepadDeadLimit);
		}
		return new RouletteInputKeyboard(beginPos, viewType, touchId, gamepadDeadLimit);
	}
}
