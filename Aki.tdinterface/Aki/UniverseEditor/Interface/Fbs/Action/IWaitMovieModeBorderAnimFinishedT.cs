namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWaitMovieModeBorderAnimFinishedT
{
	public EEnterMovieModeDurationType Type { get; set; }

	public IWaitMovieModeBorderAnimFinishedT()
	{
		Type = EEnterMovieModeDurationType.BorderAnimFinished;
	}
}
