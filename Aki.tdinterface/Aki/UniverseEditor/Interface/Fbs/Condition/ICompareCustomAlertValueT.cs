namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareCustomAlertValueT
{
	public EComparedAlertValueType Type { get; set; }

	public float CompareValue { get; set; }

	public ICompareCustomAlertValueT()
	{
		Type = EComparedAlertValueType.Min;
		CompareValue = 0f;
	}
}
