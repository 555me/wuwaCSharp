using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterGachaItemComponentT
{
	public bool Disabled { get; set; }

	public string MaterialDataPath { get; set; }

	public EMonsterMatchType MonsterType { get; set; }

	public List<int> MonsterEntityIds { get; set; }

	public byte NullMask { get; set; }

	public IMonsterGachaItemComponentT()
	{
		Disabled = false;
		MaterialDataPath = null;
		MonsterType = EMonsterMatchType.Normal;
		MonsterEntityIds = null;
		NullMask = 0;
	}
}
