using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPresentationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPresentationType Instance;

	public virtual EResetPresentationType Type => (EResetPresentationType)Instance.Type;

	public static IPresentationType Create(Aki.UniverseEditor.Interface.Fbs.Action.IPresentationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPresentationType
		{
			Instance = instance.Value
		};
	}
}
