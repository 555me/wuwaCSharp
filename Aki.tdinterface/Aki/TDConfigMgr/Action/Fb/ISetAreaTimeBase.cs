using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetAreaTimeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetAreaTimeBase Instance;

	public virtual ESetAreaTime Type => (ESetAreaTime)Instance.Type;

	public static ISetAreaTimeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetAreaTimeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetAreaTimeBase
		{
			Instance = instance.Value
		};
	}
}
