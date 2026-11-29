using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitComponentT
{
	public bool Disabled { get; set; }

	public THitBulletTypeUnion HitBullet { get; set; }

	public IHitTimeScaleRatioT AttackerHitTimeScaleRatio { get; set; }

	public IHitTimeScaleRatioT VictimHitTimeScaleRatio { get; set; }

	public List<IAimPartT> AimParts { get; set; }

	public List<IBulletHitConfigT> BulletHitConfigs { get; set; }

	public byte NullMask { get; set; }

	public IHitComponentT()
	{
		Disabled = false;
		HitBullet = null;
		AttackerHitTimeScaleRatio = null;
		VictimHitTimeScaleRatio = null;
		AimParts = null;
		BulletHitConfigs = null;
		NullMask = 0;
	}
}
