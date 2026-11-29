namespace CSharpScript.Game.Module.SolarSchool;

internal static class SolarSchoolTearType2AnimName
{
	public static string GetAnimName(ESolarSchoolTearType tearType)
	{
		return tearType switch
		{
			ESolarSchoolTearType.Single => "SkipC", 
			ESolarSchoolTearType.SingleMultiple => "SkipB", 
			ESolarSchoolTearType.Double => "SkipB", 
			ESolarSchoolTearType.Super => "SkipA", 
			_ => "SkipC", 
		};
	}
}
