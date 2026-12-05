namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourDefine
{
	[StaticVariableRuleIgnore]
	public static Vector worldToMotorParkourUiUnit = Vector.Create(1.0, -1.0, 1.0);

	public const int SPLINE_DISTANCE_INTERVAL = 1000;

	public const int MOTORPARKOUR_WORLD_TO_UI_ROTATION_REVISE_ANGLE = 90;
}
