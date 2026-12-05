namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFireBulletTypeT
{
	public EFireBulletType Type { get; set; }

	public IFireBulletTypeT()
	{
		Type = EFireBulletType.TrackTarget;
	}
}
