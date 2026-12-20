using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IExternalNotifyFailureSurfingActivityGiveUp : IExternalNotifyFailure
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IExternalNotifyFailureSurfingActivityGiveUp Instance;

	public override EExternalNotifyFailureType Type => (EExternalNotifyFailureType)Instance.Type;

	public static IExternalNotifyFailureSurfingActivityGiveUp Create(Aki.UniverseEditor.Interface.Fbs.Quest.IExternalNotifyFailureSurfingActivityGiveUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExternalNotifyFailureSurfingActivityGiveUp
		{
			Instance = instance.Value
		};
	}
}
