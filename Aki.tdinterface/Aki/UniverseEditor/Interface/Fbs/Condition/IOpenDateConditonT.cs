namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IOpenDateConditonT
{
	public EAccessQuestCondition Type { get; set; }

	public int DateId { get; set; }

	public EQuestOpenDateType OpenType { get; set; }

	public byte NullMask { get; set; }

	public IOpenDateConditonT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		DateId = 0;
		OpenType = EQuestOpenDateType.AfterBeginTime;
		NullMask = 0;
	}
}
