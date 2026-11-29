using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackRuleTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackRuleTypeBase Instance;

	public virtual ETrackRuleType Type => (ETrackRuleType)Instance.Type;

	public static ITrackRuleTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackRuleTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackRuleTypeBase
		{
			Instance = instance.Value
		};
	}
}
