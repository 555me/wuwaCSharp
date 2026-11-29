using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideRangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideRangeType Instance;

	public virtual EHideType Type => (EHideType)Instance.Type;

	public static IHideRangeType Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideRangeType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideRangeType
		{
			Instance = instance.Value
		};
	}
}
