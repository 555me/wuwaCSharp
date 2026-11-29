using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITargetGearComponentT
{
	public bool Disabled { get; set; }

	public THitBulletTypeUnion HitBullet { get; set; }

	public IHitTimeScaleRatioT AttackerHitTimeScaleRatio { get; set; }

	public IHitTimeScaleRatioT VictimHitTimeScaleRatio { get; set; }

	public List<IAimPartT> AimParts { get; set; }

	public string Type { get; set; }

	public bool IsCycle { get; set; }

	public int CycleInterval { get; set; }

	public List<string> CycleStates { get; set; }

	public THitLogicTypeUnion HitLogicType { get; set; }

	public ISplineMoveT Patrol { get; set; }

	public float HitCd { get; set; }

	public byte NullMask { get; set; }

	public ITargetGearComponentT()
	{
		Disabled = false;
		HitBullet = null;
		AttackerHitTimeScaleRatio = null;
		VictimHitTimeScaleRatio = null;
		AimParts = null;
		Type = null;
		IsCycle = false;
		CycleInterval = 0;
		CycleStates = null;
		HitLogicType = null;
		Patrol = null;
		HitCd = 0f;
		NullMask = 0;
	}
}
