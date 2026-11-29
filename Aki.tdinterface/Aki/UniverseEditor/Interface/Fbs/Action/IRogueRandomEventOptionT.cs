using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRogueRandomEventOptionT
{
	public ESystemOptionType Type { get; set; }

	public List<ISystemOptionT> SystemOptions { get; set; }

	public bool KeepPreTalkItem { get; set; }

	public int EventId { get; set; }

	public byte NullMask { get; set; }

	public IRogueRandomEventOptionT()
	{
		Type = ESystemOptionType.RogueRandomEvent;
		SystemOptions = null;
		KeepPreTalkItem = false;
		EventId = 0;
		NullMask = 0;
	}
}
