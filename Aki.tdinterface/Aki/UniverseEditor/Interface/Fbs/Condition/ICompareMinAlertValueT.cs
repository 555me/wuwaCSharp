namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareMinAlertValueT
{
	public EComparedAlertValueType Type { get; set; }

	public ICompareMinAlertValueT()
	{
		Type = EComparedAlertValueType.Min;
	}
}
