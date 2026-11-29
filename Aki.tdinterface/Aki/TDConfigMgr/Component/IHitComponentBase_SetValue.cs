using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IHitComponentBase_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IHitBulletType? HitBullet;

	public IHitTimeScaleRatio? AttackerHitTimeScaleRatio;

	public IHitTimeScaleRatio? VictimHitTimeScaleRatio;

	public List<IAimPart>? AimParts;
}
