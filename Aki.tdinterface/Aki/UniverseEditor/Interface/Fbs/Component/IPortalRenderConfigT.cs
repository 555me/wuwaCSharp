using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPortalRenderConfigT
{
	public TPortalViewDistanceConfigUnion ViewDistance { get; set; }

	public List<IActorRefT> ForceRenderActors { get; set; }

	public List<IRenderFlagT> SetRenderFlags { get; set; }

	public byte NullMask { get; set; }

	public IPortalRenderConfigT()
	{
		ViewDistance = null;
		ForceRenderActors = null;
		SetRenderFlags = null;
		NullMask = 0;
	}
}
