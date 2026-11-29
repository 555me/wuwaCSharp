namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterOrbitalCameraT
{
	public IEnterOrbitalCameraControlByMoveT Option { get; set; }

	public bool IsDisableControlCamera { get; set; }

	public byte NullMask { get; set; }

	public IEnterOrbitalCameraT()
	{
		Option = null;
		IsDisableControlCamera = false;
		NullMask = 0;
	}
}
