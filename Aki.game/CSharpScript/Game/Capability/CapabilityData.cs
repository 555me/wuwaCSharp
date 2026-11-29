namespace CSharpScript.Game.Capability;

public abstract class CapabilityData(ICapabilityGameObject? ownerGameObject = null)
{
	public ICapabilityGameObject? OwnerGameObject = ownerGameObject;

	public abstract void OnAdded();

	public abstract void OnRemoved();
}
