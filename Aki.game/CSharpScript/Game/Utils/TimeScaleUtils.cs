using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.Utils;

public class TimeScaleUtils
{
	private const int PRIORITY_EXTEND = 100;

	public static int GetTimeScalePriority(ETimeScaleSourceType type)
	{
		return (int)type * 100;
	}
}
