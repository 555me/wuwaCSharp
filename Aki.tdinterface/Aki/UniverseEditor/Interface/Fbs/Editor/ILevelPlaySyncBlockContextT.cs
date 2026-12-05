using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ILevelPlaySyncBlockContextT
{
	public ESyncBlockContext Type { get; set; }

	public List<ISyncBlockGroupT> SyncBlockGroups { get; set; }

	public ILevelPlaySyncBlockContextT()
	{
		Type = ESyncBlockContext.Quest;
		SyncBlockGroups = null;
	}
}
