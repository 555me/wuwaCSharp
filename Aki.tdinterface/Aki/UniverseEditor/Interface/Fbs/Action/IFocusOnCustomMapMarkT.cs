namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFocusOnCustomMapMarkT
{
	public EMapMarkType Type { get; set; }

	public int MarkId { get; set; }

	public IFocusOnCustomMapMarkT()
	{
		Type = EMapMarkType.Custom;
		MarkId = 0;
	}
}
