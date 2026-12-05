using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPathLineFacingType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPathLineFacingType Instance;

	public virtual EPathLineFacingType Type => (EPathLineFacingType)Instance.Type;

	public static IPathLineFacingType Create(Aki.UniverseEditor.Interface.Fbs.Action.IPathLineFacingType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathLineFacingType
		{
			Instance = instance.Value
		};
	}
}
