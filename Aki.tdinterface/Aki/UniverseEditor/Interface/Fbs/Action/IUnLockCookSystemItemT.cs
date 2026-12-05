namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnLockCookSystemItemT
{
	public EUnlockSystemItemType Type { get; set; }

	public IUnlockCookSystemCookBookT UnlockOption { get; set; }

	public IUnLockCookSystemItemT()
	{
		Type = EUnlockSystemItemType.CookSystem;
		UnlockOption = null;
	}
}
