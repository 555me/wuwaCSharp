namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IThrowMotionT
{
	public EThrowMotion Type { get; set; }

	public IThrowMotionT()
	{
		Type = EThrowMotion.Projectile;
	}
}
