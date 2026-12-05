namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterOrbitalCameraTypeT
{
	public EEnterOrbitalCameraType Type { get; set; }

	public IEnterOrbitalCameraTypeT()
	{
		Type = EEnterOrbitalCameraType.ControlByMove;
	}
}
