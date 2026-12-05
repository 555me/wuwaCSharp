using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProceduralVisualComponentT
{
	public bool Disabled { get; set; }

	public List<TProceduralVisualUnion> Configs { get; set; }

	public byte NullMask { get; set; }

	public IProceduralVisualComponentT()
	{
		Disabled = false;
		Configs = null;
		NullMask = 0;
	}
}
