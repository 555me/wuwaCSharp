namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemDisableAutoSelectOptionGroupT
{
	public string TextKey { get; set; }

	public int IconId { get; set; }

	public byte NullMask { get; set; }

	public ITalkItemDisableAutoSelectOptionGroupT()
	{
		TextKey = null;
		IconId = 0;
		NullMask = 0;
	}
}
