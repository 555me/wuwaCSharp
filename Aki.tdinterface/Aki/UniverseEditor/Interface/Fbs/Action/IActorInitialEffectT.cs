using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorInitialEffectT
{
	public List<int> EffectIds { get; set; }

	public List<int> EffectIdsMaleVariant { get; set; }

	public byte NullMask { get; set; }

	public IActorInitialEffectT()
	{
		EffectIds = null;
		EffectIdsMaleVariant = null;
		NullMask = 0;
	}
}
