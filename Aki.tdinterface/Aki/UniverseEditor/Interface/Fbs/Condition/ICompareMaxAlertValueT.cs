namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareMaxAlertValueT
{
	public EComparedAlertValueType Type { get; set; }

	public ICompareMaxAlertValueT()
	{
		Type = EComparedAlertValueType.Min;
	}
}
