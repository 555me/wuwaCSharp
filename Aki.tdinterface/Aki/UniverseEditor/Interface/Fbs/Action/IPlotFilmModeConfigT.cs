namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlotFilmModeConfigT
{
	public bool IsAdaptFilmAspectRatio { get; set; }

	public byte NullMask { get; set; }

	public IPlotFilmModeConfigT()
	{
		IsAdaptFilmAspectRatio = false;
		NullMask = 0;
	}
}
