using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActionByHitTypeConfigT
{
	public THitBulletTypeUnion HitBullets { get; set; }

	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IActionByHitTypeConfigT()
	{
		HitBullets = null;
		Condition = null;
		Actions = null;
		NullMask = 0;
	}
}
