using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IRunningQuestsT
{
	public int TraceId { get; set; }

	public IRunningTreeT TraceTree { get; set; }

	public List<IRunningTreeT> Quests { get; set; }

	public IRunningQuestsT()
	{
		TraceId = 0;
		TraceTree = null;
		Quests = null;
	}
}
