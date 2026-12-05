using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQuestBranchConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQuestBranchConfig Instance;

	public virtual bool? EnableAnimation
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EnableAnimation;
		}
	}

	public static IQuestBranchConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IQuestBranchConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestBranchConfig
		{
			Instance = instance.Value
		};
	}
}
