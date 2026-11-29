namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFireBulletEffectT
{
	public int Id { get; set; }

	public int X { get; set; }

	public int Y { get; set; }

	public int Z { get; set; }

	public EBulletLauncher Launcher { get; set; }

	public byte NullMask { get; set; }

	public IFireBulletEffectT()
	{
		Id = 0;
		X = 0;
		Y = 0;
		Z = 0;
		Launcher = EBulletLauncher.Player;
		NullMask = 0;
	}
}
