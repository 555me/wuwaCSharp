namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantStableValueRangeT
{
	public IGiantStableValueT MinValue { get; set; }

	public IGiantStableValueT MaxValue { get; set; }

	public IGiantStableValueRangeT()
	{
		MinValue = null;
		MaxValue = null;
	}
}
