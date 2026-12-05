using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableSubLevelTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableSubLevelTransitionType Instance;

	public virtual EEnableSubLevelTransitionType Type => (EEnableSubLevelTransitionType)Instance.Type;

	public static IEnableSubLevelTransitionType Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableSubLevelTransitionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableSubLevelTransitionType
		{
			Instance = instance.Value
		};
	}
}
