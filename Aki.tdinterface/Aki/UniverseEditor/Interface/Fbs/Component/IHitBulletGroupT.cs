using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitBulletGroupT
{
	public bool MatchAny { get; set; }

	public List<THitBulletTypeUnion> HitBullets { get; set; }

	public IHitBulletGroupT()
	{
		MatchAny = false;
		HitBullets = null;
	}
}
