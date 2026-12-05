using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISplineMoveMontageType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveMontageType Instance;

	public virtual ESplineMoveMontageType Type => (ESplineMoveMontageType)Instance.Type;

	public static ISplineMoveMontageType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISplineMoveMontageType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISplineMoveMontageType
		{
			Instance = instance.Value
		};
	}
}
