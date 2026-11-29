namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFireBulletT
{
	public TFireBulletUnion Type { get; set; }

	public EBulletLauncher Launcher { get; set; }

	public byte NullMask { get; set; }

	public IFireBulletT()
	{
		Type = null;
		Launcher = EBulletLauncher.Player;
		NullMask = 0;
	}
}
