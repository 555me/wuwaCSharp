using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableActorT
{
	public EActorType ActorType { get; set; }

	public List<IActorRefT> Targets { get; set; }

	public bool Enable { get; set; }

	public bool SyncChildActor { get; set; }

	public bool CollisionEnabled { get; set; }

	public bool CollisionPreserve { get; set; }

	public byte NullMask { get; set; }

	public IEnableActorT()
	{
		ActorType = EActorType.MeshActor;
		Targets = null;
		Enable = false;
		SyncChildActor = false;
		CollisionEnabled = false;
		CollisionPreserve = false;
		NullMask = 0;
	}
}
