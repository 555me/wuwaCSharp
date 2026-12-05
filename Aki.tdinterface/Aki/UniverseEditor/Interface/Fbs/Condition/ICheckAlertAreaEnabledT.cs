namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckAlertAreaEnabledT
{
	public ECondition Type { get; set; }

	public int AreaId { get; set; }

	public ICheckAlertAreaEnabledT()
	{
		Type = ECondition.CompareVar;
		AreaId = 0;
	}
}
