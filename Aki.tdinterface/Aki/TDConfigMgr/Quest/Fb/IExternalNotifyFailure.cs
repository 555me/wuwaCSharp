using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IExternalNotifyFailure
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IExternalNotifyFailure Instance;

	public virtual EExternalNotifyFailureType Type => (EExternalNotifyFailureType)Instance.Type;

	public static IExternalNotifyFailure Create(Aki.UniverseEditor.Interface.Fbs.Quest.IExternalNotifyFailure? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExternalNotifyFailure
		{
			Instance = instance.Value
		};
	}
}
