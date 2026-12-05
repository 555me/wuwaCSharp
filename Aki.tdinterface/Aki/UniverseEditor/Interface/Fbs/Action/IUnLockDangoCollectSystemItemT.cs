namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnLockDangoCollectSystemItemT
{
	public EUnlockSystemItemType Type { get; set; }

	public int Id { get; set; }

	public IUnLockDangoCollectSystemItemT()
	{
		Type = EUnlockSystemItemType.CookSystem;
		Id = 0;
	}
}
