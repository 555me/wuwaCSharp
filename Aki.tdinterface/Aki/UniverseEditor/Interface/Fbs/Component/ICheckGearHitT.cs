using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICheckGearHitT
{
	public int HitIndex { get; set; }

	public List<int> AffectIndex { get; set; }

	public EGearHitAffectType AffectType { get; set; }

	public ICheckGearHitT()
	{
		HitIndex = 0;
		AffectIndex = null;
		AffectType = EGearHitAffectType.ChangeNextState;
	}
}
