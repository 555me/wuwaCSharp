namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEnterDungeonT
{
	public EDungeonConditionType Type { get; set; }

	public IEnterDungeonT()
	{
		Type = EDungeonConditionType.DungeonSubType;
	}
}
