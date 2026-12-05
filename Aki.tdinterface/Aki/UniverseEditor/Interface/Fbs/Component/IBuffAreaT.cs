using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBuffAreaT
{
	public EEffectAreaType Type { get; set; }

	public List<IBuffAreaStateConfigT> BuffConfigs { get; set; }

	public IBuffAreaT()
	{
		Type = EEffectAreaType.BuffArea;
		BuffConfigs = null;
	}
}
