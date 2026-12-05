namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantStableValueTypeT
{
	public EGiantStableValueType Type { get; set; }

	public IGiantStableValueTypeT()
	{
		Type = EGiantStableValueType.Region;
	}
}
