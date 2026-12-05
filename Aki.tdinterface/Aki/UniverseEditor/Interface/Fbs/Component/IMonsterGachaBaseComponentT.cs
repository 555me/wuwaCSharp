using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterGachaBaseComponentT
{
	public bool Disabled { get; set; }

	public List<int> MonsterEntityIds { get; set; }

	public List<IMonsterGachaSlotT> Config { get; set; }

	public List<IMonsterFormationT> Formation { get; set; }

	public byte NullMask { get; set; }

	public IMonsterGachaBaseComponentT()
	{
		Disabled = false;
		MonsterEntityIds = null;
		Config = null;
		Formation = null;
		NullMask = 0;
	}
}
