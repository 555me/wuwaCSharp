namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemMovementComponentT
{
	public bool Disabled { get; set; }

	public ISplineMoveT Patrol { get; set; }

	public IMovementPlatformConfigT PlatformConfig { get; set; }

	public byte NullMask { get; set; }

	public ISceneItemMovementComponentT()
	{
		Disabled = false;
		Patrol = null;
		PlatformConfig = null;
		NullMask = 0;
	}
}
