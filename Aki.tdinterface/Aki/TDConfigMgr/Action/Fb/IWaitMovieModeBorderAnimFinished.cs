using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWaitMovieModeBorderAnimFinished : IEnterMovieModeDurationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWaitMovieModeBorderAnimFinished Instance;

	public override EEnterMovieModeDurationType Type => (EEnterMovieModeDurationType)Instance.Type;

	public static IWaitMovieModeBorderAnimFinished Create(Aki.UniverseEditor.Interface.Fbs.Action.IWaitMovieModeBorderAnimFinished? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaitMovieModeBorderAnimFinished
		{
			Instance = instance.Value
		};
	}
}
