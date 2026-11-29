namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractGearComponentT
{
	public bool Disabled { get; set; }

	public float NormalPrepareTime { get; set; }

	public float ActivePrepareTime { get; set; }

	public byte NullMask { get; set; }

	public IInteractGearComponentT()
	{
		Disabled = false;
		NormalPrepareTime = 0f;
		ActivePrepareTime = 0f;
		NullMask = 0;
	}
}
