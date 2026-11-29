namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockPhotoMemoryCollectSystemItemT
{
	public EUnlockSystemItemType Type { get; set; }

	public int Id { get; set; }

	public IUnlockPhotoMemoryCollectSystemItemT()
	{
		Type = EUnlockSystemItemType.CookSystem;
		Id = 0;
	}
}
