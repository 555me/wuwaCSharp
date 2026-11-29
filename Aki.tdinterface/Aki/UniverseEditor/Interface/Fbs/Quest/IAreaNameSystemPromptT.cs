namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAreaNameSystemPromptT
{
	public ESystemPromptType Type { get; set; }

	public IAreaNameSystemPromptT()
	{
		Type = ESystemPromptType.AreaName;
	}
}
