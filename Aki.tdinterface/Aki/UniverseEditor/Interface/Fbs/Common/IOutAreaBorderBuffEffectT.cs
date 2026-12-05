using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IOutAreaBorderBuffEffectT
{
	public EOutAreaBorderEffectType Type { get; set; }

	public List<int> BuffIdList { get; set; }

	public IOutAreaBorderBuffEffectT()
	{
		Type = EOutAreaBorderEffectType.BuffId;
		BuffIdList = null;
	}
}
