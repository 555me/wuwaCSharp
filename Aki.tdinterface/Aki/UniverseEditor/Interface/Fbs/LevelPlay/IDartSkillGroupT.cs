using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartSkillGroupT
{
	public List<IDartSkillT> Skills { get; set; }

	public IDartSkillGroupT()
	{
		Skills = null;
	}
}
