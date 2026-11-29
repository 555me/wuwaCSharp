using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISplineType Instance;

	public virtual ESplineType Type => (ESplineType)Instance.Type;

	public static ISplineType Create(Aki.UniverseEditor.Interface.Fbs.Component.ISplineType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISplineType
		{
			Instance = instance.Value
		};
	}
}
