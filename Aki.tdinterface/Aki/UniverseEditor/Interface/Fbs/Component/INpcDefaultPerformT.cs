using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcDefaultPerformT
{
	public List<int> BuffEffectIds { get; set; }

	public byte NullMask { get; set; }

	public INpcDefaultPerformT()
	{
		BuffEffectIds = null;
		NullMask = 0;
	}
}
