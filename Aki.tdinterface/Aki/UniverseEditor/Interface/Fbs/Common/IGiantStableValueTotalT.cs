namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantStableValueTotalT
{
	public EGiantStableValueType Type { get; set; }

	public IGiantStableValueRangeT Range { get; set; }

	public IGiantStableValueTotalT()
	{
		Type = EGiantStableValueType.Region;
		Range = null;
	}
}
