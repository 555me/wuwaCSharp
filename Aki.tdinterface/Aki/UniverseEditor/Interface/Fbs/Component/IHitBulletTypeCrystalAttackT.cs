using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitBulletTypeCrystalAttackT
{
	public EHitBulletType Type { get; set; }

	public IVectorInfoT TrackOffset { get; set; }

	public IHitBulletTypeCrystalAttackT()
	{
		Type = EHitBulletType.OnlyDropAttack;
		TrackOffset = null;
	}
}
