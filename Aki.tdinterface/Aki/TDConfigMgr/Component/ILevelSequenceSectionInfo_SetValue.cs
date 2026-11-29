using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class ILevelSequenceSectionInfo_SetValue
{
	public ELevelSequenceSectionType Type;

	public string Key;

	public int FrameId;

	public string? State;

	public List<string>? LoopStates;

	public List<ActionInfo>? ActionList;
}
