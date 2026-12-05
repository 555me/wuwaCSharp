namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWaitMovieModeFixedTimeT
{
	public EEnterMovieModeDurationType Type { get; set; }

	public float Duration { get; set; }

	public IWaitMovieModeFixedTimeT()
	{
		Type = EEnterMovieModeDurationType.BorderAnimFinished;
		Duration = 0f;
	}
}
