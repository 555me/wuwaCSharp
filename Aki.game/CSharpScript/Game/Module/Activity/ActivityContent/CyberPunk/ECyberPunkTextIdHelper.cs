namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public static class ECyberPunkTextIdHelper
{
	public static string ToTextId(ECyberPunkTextId textId)
	{
		return textId switch
		{
			ECyberPunkTextId.REWARD => "Cyberpunk_Reward", 
			ECyberPunkTextId.QUESTFINISH => "Edgerunners_QuestFinish", 
			_ => string.Empty, 
		};
	}
}
