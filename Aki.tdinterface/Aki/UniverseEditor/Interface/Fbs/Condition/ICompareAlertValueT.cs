namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareAlertValueT
{
	public ECondition Type { get; set; }

	public int AreaId { get; set; }

	public ECompare CompareType { get; set; }

	public TComparedAlertValueUnion CompareValue { get; set; }

	public ICompareAlertValueT()
	{
		Type = ECondition.CompareVar;
		AreaId = 0;
		CompareType = ECompare.Eq;
		CompareValue = null;
	}
}
