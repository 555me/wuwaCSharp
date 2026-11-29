using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Capability;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.LevelplayCapability;

public class DragActorPlayCameraConfigDataComponent : CapabilityData
{
	public IFixedCameraConfig? CameraConfig;

	public DragActorPlayCameraConfigDataComponent(ICapabilityGameObject? ownerGameObject = null)
		: base(ownerGameObject)
	{
	}

	public override void OnAdded()
	{
	}

	public override void OnRemoved()
	{
	}
}
