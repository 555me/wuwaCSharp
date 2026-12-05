using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteStopSocketsT
{
	public EActorFxEmoteStopSubType Type { get; set; }

	public List<string> Sockets { get; set; }

	public IActorFxEmoteStopSocketsT()
	{
		Type = EActorFxEmoteStopSubType.StopAll;
		Sockets = null;
	}
}
