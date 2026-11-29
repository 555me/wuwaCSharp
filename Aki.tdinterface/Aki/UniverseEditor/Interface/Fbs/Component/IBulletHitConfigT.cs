namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBulletHitConfigT
{
	public THitBulletTypeUnion HitBullet { get; set; }

	public IHitTimeScaleRatioT AttackerHitTimeScaleRatio { get; set; }

	public IHitTimeScaleRatioT VictimHitTimeScaleRatio { get; set; }

	public IBulletHitConfigT()
	{
		HitBullet = null;
		AttackerHitTimeScaleRatio = null;
		VictimHitTimeScaleRatio = null;
	}
}
