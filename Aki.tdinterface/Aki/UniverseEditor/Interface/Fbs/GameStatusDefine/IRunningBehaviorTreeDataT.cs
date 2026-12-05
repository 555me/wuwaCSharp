using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IRunningBehaviorTreeDataT
{
	public IRunningQuestsT Quest { get; set; }

	public List<IRunningTreeT> LevelPlays { get; set; }

	public List<int> FinishedQuests { get; set; }

	public List<int> FinishedLevelPlays { get; set; }

	public List<Record_String_StringT> GlobalVars { get; set; }

	public List<IGameCurrBreakNodeEventInfoT> TriggerBreakNodes { get; set; }

	public List<IHideRangeInfoT> HideRangeInfos { get; set; }

	public string HideGroupInfo { get; set; }

	public List<Record_String_IRunningFlowInfoT> FlowInfos { get; set; }

	public byte NullMask { get; set; }

	public IRunningBehaviorTreeDataT()
	{
		Quest = null;
		LevelPlays = null;
		FinishedQuests = null;
		FinishedLevelPlays = null;
		GlobalVars = null;
		TriggerBreakNodes = null;
		HideRangeInfos = null;
		HideGroupInfo = null;
		FlowInfos = null;
		NullMask = 0;
	}
}
