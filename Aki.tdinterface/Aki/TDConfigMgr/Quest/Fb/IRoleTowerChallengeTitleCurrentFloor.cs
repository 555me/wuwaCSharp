using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerChallengeTitleCurrentFloor : IRoleTowerChallengeTitleTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitleCurrentFloor Instance;

	public override ERoleTowerChallengeTitleType Type => (ERoleTowerChallengeTitleType)Instance.Type;

	public static IRoleTowerChallengeTitleCurrentFloor Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitleCurrentFloor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleCurrentFloor
		{
			Instance = instance.Value
		};
	}
}
