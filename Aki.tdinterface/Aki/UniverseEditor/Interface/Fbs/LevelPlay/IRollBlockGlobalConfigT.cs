using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGlobalConfigT
{
	public int Id { get; set; }

	public string GroupName { get; set; }

	public List<IRollBlockLevelConfigT> Levels { get; set; }

	public IRollBlockGlobalConfigT()
	{
		Id = 0;
		GroupName = null;
		Levels = null;
	}
}
