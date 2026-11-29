using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRoleTrialActivities : IShowUi
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTrialActivities Instance;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public static IRoleTrialActivities Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRoleTrialActivities? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleTrialActivities
		{
			Instance = instance.Value
		};
	}
}
