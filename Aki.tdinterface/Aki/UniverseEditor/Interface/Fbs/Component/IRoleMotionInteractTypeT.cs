namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRoleMotionInteractTypeT
{
	public ERoleMotionInteractType Type { get; set; }

	public IRoleMotionInteractTypeT()
	{
		Type = ERoleMotionInteractType.PetalGrab;
	}
}
