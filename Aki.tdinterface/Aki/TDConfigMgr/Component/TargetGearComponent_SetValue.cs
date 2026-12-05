using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class TargetGearComponent_SetValue
{
	public bool? Disabled;

	public IHitBulletType? HitBullet;

	public IHitTimeScaleRatio? AttackerHitTimeScaleRatio;

	public IHitTimeScaleRatio? VictimHitTimeScaleRatio;

	public List<IAimPart>? AimParts;

	public bool? EdIsLocked;

	public string Type;

	public bool IsCycle;

	public int CycleInterval;

	public List<string> CycleStates;

	public IHitLogicType HitLogicType;

	public ISplineMove? Patrol;

	public float? HitCd;
}
