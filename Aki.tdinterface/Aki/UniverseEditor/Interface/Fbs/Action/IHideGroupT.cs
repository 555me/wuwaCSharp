namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideGroupT
{
	public string GroupKey { get; set; }

	public THideGroupConfigUnion HideConfig { get; set; }

	public bool IsHidePasserByNpc { get; set; }

	public byte NullMask { get; set; }

	public IHideGroupT()
	{
		GroupKey = null;
		HideConfig = null;
		IsHidePasserByNpc = false;
		NullMask = 0;
	}
}
