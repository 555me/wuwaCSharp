using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerChallengeTitleKillProgress : IRoleTowerChallengeTitleTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitleKillProgress Instance;

	public override ERoleTowerChallengeTitleType Type => (ERoleTowerChallengeTitleType)Instance.Type;

	public static IRoleTowerChallengeTitleKillProgress Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitleKillProgress? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleKillProgress
		{
			Instance = instance.Value
		};
	}
}
