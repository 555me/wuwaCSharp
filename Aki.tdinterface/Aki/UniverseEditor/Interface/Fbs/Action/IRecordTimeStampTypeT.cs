namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRecordTimeStampTypeT
{
	public EDungeonEventType Type { get; set; }

	public ETimeStampType TimeStampType { get; set; }

	public IRecordTimeStampTypeT()
	{
		Type = EDungeonEventType.RecordTimeStamp;
		TimeStampType = ETimeStampType.DungeonBegin;
	}
}
