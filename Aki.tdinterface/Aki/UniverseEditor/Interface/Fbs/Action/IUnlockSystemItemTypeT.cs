namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockSystemItemTypeT
{
	public EUnlockSystemItemType Type { get; set; }

	public IUnlockSystemItemTypeT()
	{
		Type = EUnlockSystemItemType.CookSystem;
	}
}
