namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRoleMotionInteractComponentT
{
	public bool Disabled { get; set; }

	public IPetalGrabRoleMotionInteractT MotionInteractConfig { get; set; }

	public byte NullMask { get; set; }

	public IRoleMotionInteractComponentT()
	{
		Disabled = false;
		MotionInteractConfig = null;
		NullMask = 0;
	}
}
