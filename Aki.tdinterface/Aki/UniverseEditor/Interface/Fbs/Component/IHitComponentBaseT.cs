using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitComponentBaseT
{
	public bool Disabled { get; set; }

	public THitBulletTypeUnion HitBullet { get; set; }

	public IHitTimeScaleRatioT AttackerHitTimeScaleRatio { get; set; }

	public IHitTimeScaleRatioT VictimHitTimeScaleRatio { get; set; }

	public List<IAimPartT> AimParts { get; set; }

	public byte NullMask { get; set; }

	public IHitComponentBaseT()
	{
		Disabled = false;
		HitBullet = null;
		AttackerHitTimeScaleRatio = null;
		VictimHitTimeScaleRatio = null;
		AimParts = null;
		NullMask = 0;
	}
}
