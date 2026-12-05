namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechHookInteractConfigT
{
	public TMechHookInteractTypeUnion InteractType { get; set; }

	public IMechHookAccelerationT MechHookAcceleration { get; set; }

	public IInteractSectorRangeT SectorRange { get; set; }

	public float Radius { get; set; }

	public float NonInteractiveInnerRadius { get; set; }

	public byte NullMask { get; set; }

	public IMechHookInteractConfigT()
	{
		InteractType = null;
		MechHookAcceleration = null;
		SectorRange = null;
		Radius = 0f;
		NonInteractiveInnerRadius = 0f;
		NullMask = 0;
	}
}
