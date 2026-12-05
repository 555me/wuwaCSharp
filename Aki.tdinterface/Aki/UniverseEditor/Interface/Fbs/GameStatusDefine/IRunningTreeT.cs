namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IRunningTreeT
{
	public int Id { get; set; }

	public bool IsOccupy { get; set; }

	public bool IsHide { get; set; }

	public bool IsSuspend { get; set; }

	public EQuestStatus QuestStatus { get; set; }

	public IRunningTreeConfigT Tree { get; set; }

	public byte NullMask { get; set; }

	public IRunningTreeT()
	{
		Id = 0;
		IsOccupy = false;
		IsHide = false;
		IsSuspend = false;
		QuestStatus = EQuestStatus.None;
		Tree = null;
		NullMask = 0;
	}
}
