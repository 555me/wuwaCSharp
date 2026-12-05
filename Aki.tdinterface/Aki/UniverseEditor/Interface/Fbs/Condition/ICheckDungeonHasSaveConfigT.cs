namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDungeonHasSaveConfigT
{
	public ECondition Type { get; set; }

	public int DungeonId { get; set; }

	public bool IsHasSaveConfig { get; set; }

	public ICheckDungeonHasSaveConfigT()
	{
		Type = ECondition.CompareVar;
		DungeonId = 0;
		IsHasSaveConfig = false;
	}
}
