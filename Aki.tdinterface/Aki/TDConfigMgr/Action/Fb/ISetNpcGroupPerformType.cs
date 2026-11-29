using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcGroupPerformType Instance;

	public virtual ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public static ISetNpcGroupPerformType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetNpcGroupPerformType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetNpcGroupPerformType
		{
			Instance = instance.Value
		};
	}
}
