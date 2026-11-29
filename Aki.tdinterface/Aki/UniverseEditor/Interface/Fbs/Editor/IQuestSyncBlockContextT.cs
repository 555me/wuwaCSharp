using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IQuestSyncBlockContextT
{
	public ESyncBlockContext Type { get; set; }

	public List<ISyncBlockGroupT> SyncBlockGroups { get; set; }

	public IQuestSyncBlockContextT()
	{
		Type = ESyncBlockContext.Quest;
		SyncBlockGroups = null;
	}
}
