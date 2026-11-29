namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterSpecMovieCameraT
{
	public EMovieCameraType Type { get; set; }

	public string RowName { get; set; }

	public IEnterSpecMovieCameraT()
	{
		Type = EMovieCameraType.Common;
		RowName = null;
	}
}
