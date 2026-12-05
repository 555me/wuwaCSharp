using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public class ISyncBlockGroupT
{
	public string Name { get; set; }

	public List<ISyncBlockT> SyncBlocks { get; set; }

	public ISyncBlockGroupT()
	{
		Name = null;
		SyncBlocks = null;
	}
}
