using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionSpawnMonsterT
{
	public IConditionGroupT Condition { get; set; }

	public IConditionGroupT EndCondition { get; set; }

	public bool Loop { get; set; }

	public List<IDynamicSpawnMonsterConfigT> BatchConfigs { get; set; }

	public byte NullMask { get; set; }

	public IConditionSpawnMonsterT()
	{
		Condition = null;
		EndCondition = null;
		Loop = false;
		BatchConfigs = null;
		NullMask = 0;
	}
}
