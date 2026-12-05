namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICustomBulletLogicT
{
	public ECustomBulletLogic Type { get; set; }

	public ICustomBulletLogicT()
	{
		Type = ECustomBulletLogic.TrafficBullet;
	}
}
