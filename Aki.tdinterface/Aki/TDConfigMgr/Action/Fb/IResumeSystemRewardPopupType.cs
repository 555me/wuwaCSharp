using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResumeSystemRewardPopupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResumeSystemRewardPopupType Instance;

	public virtual ESystemType Type => (ESystemType)Instance.Type;

	public static IResumeSystemRewardPopupType Create(Aki.UniverseEditor.Interface.Fbs.Action.IResumeSystemRewardPopupType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResumeSystemRewardPopupType
		{
			Instance = instance.Value
		};
	}
}
