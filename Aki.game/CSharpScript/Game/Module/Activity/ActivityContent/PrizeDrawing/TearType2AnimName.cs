using CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components.TearItem;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing;

internal static class TearType2AnimName
{
	public static string GetAnimName(ETearType tearType)
	{
		return tearType switch
		{
			ETearType.Single => "SkipC", 
			ETearType.SingleMultiple => "SkipB", 
			ETearType.Double => "SkipB", 
			ETearType.Super => "SkipA", 
			_ => "SkipC", 
		};
	}
}
