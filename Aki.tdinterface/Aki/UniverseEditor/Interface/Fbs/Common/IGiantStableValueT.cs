namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantStableValueT
{
	public EGiantStableValueBoundary Boundary { get; set; }

	public int Value { get; set; }

	public IGiantStableValueT()
	{
		Boundary = EGiantStableValueBoundary.Open;
		Value = 0;
	}
}
