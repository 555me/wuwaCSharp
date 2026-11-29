using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcPerformStateConfigT
{
	public string State { get; set; }

	public string MaterialDa { get; set; }

	public List<int> BuffEffectIds { get; set; }

	public byte NullMask { get; set; }

	public INpcPerformStateConfigT()
	{
		State = null;
		MaterialDa = null;
		BuffEffectIds = null;
		NullMask = 0;
	}
}
