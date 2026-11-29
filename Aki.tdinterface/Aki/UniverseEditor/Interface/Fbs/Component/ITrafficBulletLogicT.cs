namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITrafficBulletLogicT
{
	public ECustomBulletLogic Type { get; set; }

	public float MinSpeed { get; set; }

	public ITrafficBulletLogicT()
	{
		Type = ECustomBulletLogic.TrafficBullet;
		MinSpeed = 0f;
	}
}
