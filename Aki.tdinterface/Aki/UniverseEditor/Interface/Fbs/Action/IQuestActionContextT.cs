namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IQuestActionContextT
{
	public string Type { get; set; }

	public bool IsChildQuestOfDungeon { get; set; }

	public byte NullMask { get; set; }

	public IQuestActionContextT()
	{
		Type = null;
		IsChildQuestOfDungeon = false;
		NullMask = 0;
	}
}
