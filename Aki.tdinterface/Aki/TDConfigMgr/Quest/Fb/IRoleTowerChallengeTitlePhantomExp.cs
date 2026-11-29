using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTowerChallengeTitlePhantomExp : IRoleTowerChallengeTitleTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitlePhantomExp Instance;

	public override ERoleTowerChallengeTitleType Type => (ERoleTowerChallengeTitleType)Instance.Type;

	public static IRoleTowerChallengeTitlePhantomExp Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTowerChallengeTitlePhantomExp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTowerChallengeTitlePhantomExp
		{
			Instance = instance.Value
		};
	}
}
