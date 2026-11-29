using System;
using Aki.Config;

public class RoleGaitStatic : IStaticVariableResetter
{
	private const float WALK_TO_RUN_RATE = 0.3f;

	public static float MovementStatusGapValue;

	public static float MovementStatusGapValueSquare;

	public static bool IsInit;

	private static float _walkOrRunRate;

	static RoleGaitStatic()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void Init()
	{
		if (!IsInit)
		{
			MovementStatusGapValue = ConfigCommonParamById.GetFloatConfig("Move_Status_GapValue_GamePad").Value;
			MovementStatusGapValueSquare = MovementStatusGapValue * MovementStatusGapValue;
			IsInit = true;
		}
	}

	public static void SetWalkOrRunRateForRocker(float newValue)
	{
		_walkOrRunRate = Math.Min(newValue, 0.99f);
	}

	public static float GetWalkOrRunRate()
	{
		return _walkOrRunRate;
	}

	public static void CreateStaticDefaultValue()
	{
		MovementStatusGapValue = 0f;
		MovementStatusGapValueSquare = 0f;
		IsInit = false;
		_walkOrRunRate = 0.3f;
	}

	public static void ResetStaticDefaultValue()
	{
		MovementStatusGapValue = 0f;
		MovementStatusGapValueSquare = 0f;
		IsInit = false;
		_walkOrRunRate = 0.3f;
	}
}
