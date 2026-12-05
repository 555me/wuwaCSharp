namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockAchievementSystemItemT
{
	public EUnlockSystemItemType Type { get; set; }

	public int Id { get; set; }

	public IUnlockAchievementSystemItemT()
	{
		Type = EUnlockSystemItemType.CookSystem;
		Id = 0;
	}
}
