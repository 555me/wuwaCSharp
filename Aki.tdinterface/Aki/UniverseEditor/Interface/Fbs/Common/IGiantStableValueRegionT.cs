namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantStableValueRegionT
{
	public EGiantStableValueType Type { get; set; }

	public EGiantEcoType EcoType { get; set; }

	public IGiantStableValueRangeT Range { get; set; }

	public IGiantStableValueRegionT()
	{
		Type = EGiantStableValueType.Region;
		EcoType = EGiantEcoType.Fire;
		Range = null;
	}
}
