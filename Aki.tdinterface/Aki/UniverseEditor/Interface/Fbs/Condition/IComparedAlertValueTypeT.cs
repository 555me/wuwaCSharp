namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IComparedAlertValueTypeT
{
	public EComparedAlertValueType Type { get; set; }

	public IComparedAlertValueTypeT()
	{
		Type = EComparedAlertValueType.Min;
	}
}
