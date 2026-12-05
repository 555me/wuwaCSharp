namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusOnMapMarkT
{
	public EMapMarkType Type { get; set; }

	public IFocusOnMapMarkT()
	{
		Type = EMapMarkType.Custom;
	}
}
