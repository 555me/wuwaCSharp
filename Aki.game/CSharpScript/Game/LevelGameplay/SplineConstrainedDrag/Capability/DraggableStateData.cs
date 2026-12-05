using System.Collections.Generic;
using CSharpScript.Game.Capability;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

namespace CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.Capability;

public class DraggableStateData(ICapabilityGameObject? ownerGameObject = null) : CapabilityData(ownerGameObject)
{
	public readonly Dictionary<string, IDraggableStateApplier> Appliers = new Dictionary<string, IDraggableStateApplier>();

	public readonly Dictionary<string, EDraggableState> States = new Dictionary<string, EDraggableState>();

	public readonly Dictionary<string, IKuroSplineConstrainedDrag> PendingRegister = new Dictionary<string, IKuroSplineConstrainedDrag>();

	public readonly Dictionary<string, IKuroSplineConstrainedDrag> PendingUnregister = new Dictionary<string, IKuroSplineConstrainedDrag>();

	public IKuroSplineConstrainedDrag? SpeedSampleDrag;

	public float SpeedSampleDistance;

	public float SelectedMovingSpeed;

	public bool ActiveDragMoving;

	public float LowSpeedDurationSeconds;

	public override void OnAdded()
	{
		ResetSpeedSample();
	}

	public override void OnRemoved()
	{
		Appliers.Clear();
		States.Clear();
		PendingRegister.Clear();
		PendingUnregister.Clear();
		ResetSpeedSample();
	}

	public void PushRegister(IKuroSplineConstrainedDrag drag)
	{
		string actorKey = drag.GetActorKey();
		PendingUnregister.Remove(actorKey);
		PendingRegister[actorKey] = drag;
	}

	public void PushUnregister(IKuroSplineConstrainedDrag drag)
	{
		string actorKey = drag.GetActorKey();
		PendingRegister.Remove(actorKey);
		PendingUnregister[actorKey] = drag;
	}

	public void ResetSpeedSample()
	{
		SpeedSampleDrag = null;
		SpeedSampleDistance = 0f;
		SelectedMovingSpeed = 0f;
		ActiveDragMoving = false;
		LowSpeedDurationSeconds = 0f;
	}
}
