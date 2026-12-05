using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public class ILevelsConfigT
{
	public List<ILevelConfigT> Levels { get; set; }

	public ILevelsConfigT()
	{
		Levels = null;
	}
}
