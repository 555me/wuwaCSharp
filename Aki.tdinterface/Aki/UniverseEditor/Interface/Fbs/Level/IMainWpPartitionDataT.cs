using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public class IMainWpPartitionDataT
{
	public List<ISubWpDataT> SubWpData { get; set; }

	public IMainWpPartitionDataT()
	{
		SubWpData = null;
	}
}
