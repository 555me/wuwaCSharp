using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDragActorPlayComponentT
{
	public bool Disabled { get; set; }

	public List<IDragActorPlayConfigT> Configs { get; set; }

	public string ExitSendSelfEvent { get; set; }

	public byte NullMask { get; set; }

	public IDragActorPlayComponentT()
	{
		Disabled = false;
		Configs = null;
		ExitSendSelfEvent = null;
		NullMask = 0;
	}
}
