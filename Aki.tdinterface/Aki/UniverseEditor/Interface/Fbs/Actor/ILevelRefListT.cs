using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Actor;

public class ILevelRefListT
{
	public List<ILevelRefDataT> LevelRefList { get; set; }

	public ILevelRefListT()
	{
		LevelRefList = null;
	}
}
