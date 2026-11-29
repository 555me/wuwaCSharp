using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDestructibleItemT
{
	public bool Disabled { get; set; }

	public THitBulletTypeUnion HitBullet { get; set; }

	public IHitTimeScaleRatioT AttackerHitTimeScaleRatio { get; set; }

	public IHitTimeScaleRatioT VictimHitTimeScaleRatio { get; set; }

	public List<IAimPartT> AimParts { get; set; }

	public int DurabilityId { get; set; }

	public int Durability { get; set; }

	public IDurabilityWornT DurabilityWorn { get; set; }

	public IDurabilityStateConfigT DurabilityStateConfig { get; set; }

	public IVectorInfoT HitPoint { get; set; }

	public List<IActionInfoT> DestructionActions { get; set; }

	public ISkillDamageT SkillDamage { get; set; }

	public IElementDamageT ElementDamage { get; set; }

	public IWeaponDamageT WeaponDamage { get; set; }

	public List<TMatchRoleOptionUnion> MatchRoleOption { get; set; }

	public byte NullMask { get; set; }

	public IDestructibleItemT()
	{
		Disabled = false;
		HitBullet = null;
		AttackerHitTimeScaleRatio = null;
		VictimHitTimeScaleRatio = null;
		AimParts = null;
		DurabilityId = 0;
		Durability = 0;
		DurabilityWorn = null;
		DurabilityStateConfig = null;
		HitPoint = null;
		DestructionActions = null;
		SkillDamage = null;
		ElementDamage = null;
		WeaponDamage = null;
		MatchRoleOption = null;
		NullMask = 0;
	}
}
