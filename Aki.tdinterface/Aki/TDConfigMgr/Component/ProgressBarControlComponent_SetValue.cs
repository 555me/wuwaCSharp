using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ProgressBarControlComponent_SetValue
{
	public bool? Disabled;

	public IHitBulletType? HitBullet;

	public IHitTimeScaleRatio? AttackerHitTimeScaleRatio;

	public IHitTimeScaleRatio? VictimHitTimeScaleRatio;

	public List<IAimPart>? AimParts;

	public bool? EdIsLocked;

	public IProgressBarControl Control;
}
