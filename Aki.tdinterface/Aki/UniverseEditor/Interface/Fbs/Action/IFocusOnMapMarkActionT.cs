namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusOnMapMarkActionT
{
	public TFocusOnMapMarkTypeConfigUnion MapMarkType { get; set; }

	public IFocusOnMapMarkActionT()
	{
		MapMarkType = null;
	}
}
