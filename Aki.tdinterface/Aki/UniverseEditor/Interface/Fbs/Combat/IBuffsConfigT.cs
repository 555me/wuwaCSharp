using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Combat;

public class IBuffsConfigT
{
	public List<IBuffConfigT> Buffs { get; set; }

	public IBuffsConfigT()
	{
		Buffs = null;
	}
}
