using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProgressBarControlComponentT
{
	public bool Disabled { get; set; }

	public THitBulletTypeUnion HitBullet { get; set; }

	public IHitTimeScaleRatioT AttackerHitTimeScaleRatio { get; set; }

	public IHitTimeScaleRatioT VictimHitTimeScaleRatio { get; set; }

	public List<IAimPartT> AimParts { get; set; }

	public TProgressBarControlUnion Control { get; set; }

	public byte NullMask { get; set; }

	public IProgressBarControlComponentT()
	{
		Disabled = false;
		HitBullet = null;
		AttackerHitTimeScaleRatio = null;
		VictimHitTimeScaleRatio = null;
		AimParts = null;
		Control = null;
		NullMask = 0;
	}
}
