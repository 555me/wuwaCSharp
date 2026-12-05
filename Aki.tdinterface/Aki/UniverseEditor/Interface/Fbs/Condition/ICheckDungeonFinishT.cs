namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDungeonFinishT
{
	public ECondition Type { get; set; }

	public int DungeonId { get; set; }

	public bool IsFinished { get; set; }

	public byte NullMask { get; set; }

	public ICheckDungeonFinishT()
	{
		Type = ECondition.CompareVar;
		DungeonId = 0;
		IsFinished = false;
		NullMask = 0;
	}
}
