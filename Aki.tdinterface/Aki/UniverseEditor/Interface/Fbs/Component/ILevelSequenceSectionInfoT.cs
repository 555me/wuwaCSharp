using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelSequenceSectionInfoT
{
	public ELevelSequenceSectionType Type { get; set; }

	public string Key { get; set; }

	public int FrameId { get; set; }

	public string State { get; set; }

	public List<string> LoopStates { get; set; }

	public List<IActionInfoT> ActionList { get; set; }

	public byte NullMask { get; set; }

	public ILevelSequenceSectionInfoT()
	{
		Type = ELevelSequenceSectionType.Mark;
		Key = null;
		FrameId = 0;
		State = null;
		LoopStates = null;
		ActionList = null;
		NullMask = 0;
	}
}
