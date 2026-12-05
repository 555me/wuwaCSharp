namespace CSharpScript.Game.Module.PermanentRogue;

internal static class _003CRogueResTrialPopView_003EFDADFB2A9BC14ABAED9384706B037305D07C2C04A563EB30B9F601FAE7EC4A498__TabTextMap
{
	public static string GetText(ERogueResTrialType type)
	{
		return type switch
		{
			ERogueResTrialType.Dynamic => "Rogue_Trial_Role_Limit", 
			ERogueResTrialType.Static => "Rogue_Trial_Role_Resident", 
			_ => "", 
		};
	}
}
