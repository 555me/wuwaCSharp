using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleSkinTrialActivities : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleSkinTrialActivities Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public static IRoleSkinTrialActivities Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleSkinTrialActivities? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleSkinTrialActivities
		{
			Instance = instance.Value
		};
	}
}
