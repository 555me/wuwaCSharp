namespace CSharpScript.Game.Module.PermanentRogue;

internal static class _003CRogueResTrialPopView_003EFDADFB2A9BC14ABAED9384706B037305D07C2C04A563EB30B9F601FAE7EC4A498__TxtColorMap
{
	public static string GetColor(ERogueResTrialType type)
	{
		return type switch
		{
			ERogueResTrialType.Dynamic => "#FFFFFF", 
			ERogueResTrialType.Static => "#f4f0e5", 
			_ => "#f4f0e5", 
		};
	}
}
