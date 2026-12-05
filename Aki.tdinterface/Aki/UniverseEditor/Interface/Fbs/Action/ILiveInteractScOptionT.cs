using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveInteractScOptionT
{
	public ESystemOptionType Type { get; set; }

	public List<ISystemOptionT> SystemOptions { get; set; }

	public bool KeepPreTalkItem { get; set; }

	public List<int> ScIds { get; set; }

	public byte NullMask { get; set; }

	public ILiveInteractScOptionT()
	{
		Type = ESystemOptionType.RogueRandomEvent;
		SystemOptions = null;
		KeepPreTalkItem = false;
		ScIds = null;
		NullMask = 0;
	}
}
