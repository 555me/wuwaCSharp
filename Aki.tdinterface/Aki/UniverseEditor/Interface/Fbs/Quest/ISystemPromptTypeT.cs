namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISystemPromptTypeT
{
	public ESystemPromptType Type { get; set; }

	public ISystemPromptTypeT()
	{
		Type = ESystemPromptType.AreaName;
	}
}
