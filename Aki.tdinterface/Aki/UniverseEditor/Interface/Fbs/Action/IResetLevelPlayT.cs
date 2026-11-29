using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetLevelPlayT
{
	public List<int> ResetLevelPlayList { get; set; }

	public IResetLevelPlayT()
	{
		ResetLevelPlayList = null;
	}
}
