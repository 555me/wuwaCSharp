namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public static class EProgressTextColorHelper
{
	public static string ToColorString(EProgressTextColor color)
	{
		return color switch
		{
			EProgressTextColor.Zero => "ffffff", 
			EProgressTextColor.InProgress => "fefe22", 
			EProgressTextColor.Completed => "29ff98", 
			_ => "ffffff", 
		};
	}
}
