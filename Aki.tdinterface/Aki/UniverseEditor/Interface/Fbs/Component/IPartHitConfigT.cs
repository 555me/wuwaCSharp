using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPartHitConfigT
{
	public string PartName { get; set; }

	public THitBulletTypeUnion HitBullets { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IPartHitConfigT()
	{
		PartName = null;
		HitBullets = null;
		Actions = null;
		NullMask = 0;
	}
}
