using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicSpawnMonsterComponentT
{
	public bool Disabled { get; set; }

	public List<IConditionSpawnMonsterT> Group { get; set; }

	public byte NullMask { get; set; }

	public IDynamicSpawnMonsterComponentT()
	{
		Disabled = false;
		Group = null;
		NullMask = 0;
	}
}
