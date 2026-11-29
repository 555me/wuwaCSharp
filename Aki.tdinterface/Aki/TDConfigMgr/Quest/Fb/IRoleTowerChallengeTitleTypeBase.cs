using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerChallengeTitleTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitleTypeBase Instance;

	public virtual ERoleTowerChallengeTitleType Type => (ERoleTowerChallengeTitleType)Instance.Type;

	public static IRoleTowerChallengeTitleTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitleTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleTypeBase
		{
			Instance = instance.Value
		};
	}
}
