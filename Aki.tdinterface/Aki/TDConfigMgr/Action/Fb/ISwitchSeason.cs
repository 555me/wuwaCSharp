using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchSeason : IClientSetSeasonStateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchSeason Instance;

	public override EClientSetSeasonStateType Type => (EClientSetSeasonStateType)Instance.Type;

	public virtual ESeason Season => (ESeason)Instance.Season;

	public virtual float TransitionSpeed => Instance.TransitionSpeed;

	public static ISwitchSeason Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchSeason? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchSeason
		{
			Instance = instance.Value
		};
	}
}
