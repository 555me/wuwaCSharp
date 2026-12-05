using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITimeScaleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITimeScaleType Instance;

	public virtual ETimeScaleType Type => (ETimeScaleType)Instance.Type;

	public static ITimeScaleType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITimeScaleType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScaleType
		{
			Instance = instance.Value
		};
	}
}
