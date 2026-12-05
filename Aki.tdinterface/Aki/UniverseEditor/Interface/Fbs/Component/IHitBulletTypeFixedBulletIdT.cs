using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitBulletTypeFixedBulletIdT
{
	public EHitBulletType Type { get; set; }

	public List<long> BulletId { get; set; }

	public bool PlayerAttack { get; set; }

	public byte NullMask { get; set; }

	public IHitBulletTypeFixedBulletIdT()
	{
		Type = EHitBulletType.OnlyDropAttack;
		BulletId = null;
		PlayerAttack = false;
		NullMask = 0;
	}
}
