namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowHidedGroupT
{
	public string GroupKey { get; set; }

	public bool DelayShow { get; set; }

	public IShowHidedGroupT()
	{
		GroupKey = null;
		DelayShow = false;
	}
}
