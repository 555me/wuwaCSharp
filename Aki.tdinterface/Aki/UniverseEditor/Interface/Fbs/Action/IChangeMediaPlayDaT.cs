using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeMediaPlayDaT
{
	public EModifyActorMediaType Type { get; set; }

	public string MediaPlayDa { get; set; }

	public List<IActorRefT> ActorRefs { get; set; }

	public IChangeMediaPlayDaT()
	{
		Type = EModifyActorMediaType.ChangeMediaPlayDA;
		MediaPlayDa = null;
		ActorRefs = null;
	}
}
