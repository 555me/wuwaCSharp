using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISystemOptionTypeT
{
	public ESystemOptionType Type { get; set; }

	public List<ISystemOptionT> SystemOptions { get; set; }

	public bool KeepPreTalkItem { get; set; }

	public byte NullMask { get; set; }

	public ISystemOptionTypeT()
	{
		Type = ESystemOptionType.RogueRandomEvent;
		SystemOptions = null;
		KeepPreTalkItem = false;
		NullMask = 0;
	}
}
