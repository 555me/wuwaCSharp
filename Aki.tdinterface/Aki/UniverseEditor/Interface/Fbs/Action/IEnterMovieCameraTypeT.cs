namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterMovieCameraTypeT
{
	public EMovieCameraType Type { get; set; }

	public IEnterMovieCameraTypeT()
	{
		Type = EMovieCameraType.Common;
	}
}
