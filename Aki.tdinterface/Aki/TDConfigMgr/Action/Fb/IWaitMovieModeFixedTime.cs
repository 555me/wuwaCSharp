using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWaitMovieModeFixedTime : IEnterMovieModeDurationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWaitMovieModeFixedTime Instance;

	public override EEnterMovieModeDurationType Type => (EEnterMovieModeDurationType)Instance.Type;

	public virtual float Duration => Instance.Duration;

	public static IWaitMovieModeFixedTime Create(Aki.UniverseEditor.Interface.Fbs.Action.IWaitMovieModeFixedTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaitMovieModeFixedTime
		{
			Instance = instance.Value
		};
	}
}
