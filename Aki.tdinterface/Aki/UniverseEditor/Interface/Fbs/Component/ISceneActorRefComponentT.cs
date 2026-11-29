using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneActorRefComponentT
{
	public bool Disabled { get; set; }

	public List<ISceneActorRefGroupT> ActorRefGroups { get; set; }

	public List<IActorRefT> VolumesRef { get; set; }

	public ILiftFloorSeqMarkConfigT LiftFloorSeqMarks { get; set; }

	public List<IActorRefT> ZoneFollowCameraControllerRef { get; set; }

	public List<IRefactorActorRef2EntitiesT> RefactorActorRef2Entities { get; set; }

	public List<IActorRefT> NoiseWallRefs { get; set; }

	public byte NullMask { get; set; }

	public ISceneActorRefComponentT()
	{
		Disabled = false;
		ActorRefGroups = null;
		VolumesRef = null;
		LiftFloorSeqMarks = null;
		ZoneFollowCameraControllerRef = null;
		RefactorActorRef2Entities = null;
		NoiseWallRefs = null;
		NullMask = 0;
	}
}
