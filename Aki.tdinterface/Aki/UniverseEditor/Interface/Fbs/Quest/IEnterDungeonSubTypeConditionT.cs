namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEnterDungeonSubTypeConditionT
{
	public EDungeonConditionType Type { get; set; }

	public EDungeonSubType DungeonSubType { get; set; }

	public IEnterDungeonSubTypeConditionT()
	{
		Type = EDungeonConditionType.DungeonSubType;
		DungeonSubType = EDungeonSubType.Test;
	}
}
