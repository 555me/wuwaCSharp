using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.SyncBlock;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestListT
{
	public List<IQuestT> Quests { get; set; }

	public int _Selected { get; set; }

	public bool _IsSelectBt { get; set; }

	public List<ISyncBlockGroupT> _SyncBlockGroups { get; set; }

	public byte NullMask { get; set; }

	public IQuestListT()
	{
		Quests = null;
		_Selected = 0;
		_IsSelectBt = false;
		_SyncBlockGroups = null;
		NullMask = 0;
	}
}
