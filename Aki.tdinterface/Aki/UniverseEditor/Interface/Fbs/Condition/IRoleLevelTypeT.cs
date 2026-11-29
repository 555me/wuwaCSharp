namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IRoleLevelTypeT
{
	public ERoleLevelType Type { get; set; }

	public IRoleLevelTypeT()
	{
		Type = ERoleLevelType.SpecifyRole;
	}
}
