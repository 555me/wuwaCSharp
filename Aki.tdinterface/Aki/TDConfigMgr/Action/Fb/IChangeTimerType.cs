using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeTimerType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeTimerType Instance;

	public virtual EChangeTimerType Type => (EChangeTimerType)Instance.Type;

	public static IChangeTimerType Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeTimerType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeTimerType
		{
			Instance = instance.Value
		};
	}
}
