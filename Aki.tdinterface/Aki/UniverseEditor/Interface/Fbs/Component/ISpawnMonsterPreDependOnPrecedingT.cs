using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterPreDependOnPrecedingT
{
	public ESpawnMonsterPreCondition Type { get; set; }

	public List<int> Ids { get; set; }

	public ISpawnMonsterPreDependOnPrecedingT()
	{
		Type = ESpawnMonsterPreCondition.DependOnPreceding;
		Ids = null;
	}
}
