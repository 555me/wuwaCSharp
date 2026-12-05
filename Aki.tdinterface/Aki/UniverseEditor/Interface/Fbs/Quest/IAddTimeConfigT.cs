using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IAddTimeConfigT
{
	public IKillMonsterT MonsterConfig { get; set; }

	public List<IAddTimeStateConditionT> StateConfig { get; set; }

	public byte NullMask { get; set; }

	public IAddTimeConfigT()
	{
		MonsterConfig = null;
		StateConfig = null;
		NullMask = 0;
	}
}
