using CSharpScript.Game.Capability;

namespace CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.Capability;

public class DraggableHoverStateData : CapabilityData
{
	public bool HasResult;

	public string? HoveredActorKey;

	public DraggableHoverStateData(ICapabilityGameObject? ownerGameObject = null)
		: base(ownerGameObject)
	{
	}

	public override void OnAdded()
	{
		HasResult = false;
		HoveredActorKey = null;
	}

	public override void OnRemoved()
	{
		HasResult = false;
		HoveredActorKey = null;
	}
}
