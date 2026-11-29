namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockCookSystemCookBookT
{
	public EUnlockCookSystemType Type { get; set; }

	public int CookBookId { get; set; }

	public IUnlockCookSystemCookBookT()
	{
		Type = EUnlockCookSystemType.UnlockCookBook;
		CookBookId = 0;
	}
}
