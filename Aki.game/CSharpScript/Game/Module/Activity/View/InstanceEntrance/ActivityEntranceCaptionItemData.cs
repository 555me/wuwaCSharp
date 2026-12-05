namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceCaptionItemData
{
	private string Name = string.Empty;

	private string TitleSpritePath = string.Empty;

	private int HelpId;

	public string GetName()
	{
		return Name;
	}

	public string GetTitleSpritePath()
	{
		return TitleSpritePath;
	}

	public int GetHelpId()
	{
		return HelpId;
	}

	public static ActivityEntranceCaptionItemData Create(string name, string titleSpritePath, int helpId)
	{
		return new ActivityEntranceCaptionItemData
		{
			Name = name,
			TitleSpritePath = titleSpritePath,
			HelpId = helpId
		};
	}
}
