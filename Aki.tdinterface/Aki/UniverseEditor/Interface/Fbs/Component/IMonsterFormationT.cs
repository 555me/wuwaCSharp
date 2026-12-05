using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterFormationT
{
	public List<EMonsterMatchType> FormationPosConfig { get; set; }

	public IMonsterFormationT()
	{
		FormationPosConfig = null;
	}
}
