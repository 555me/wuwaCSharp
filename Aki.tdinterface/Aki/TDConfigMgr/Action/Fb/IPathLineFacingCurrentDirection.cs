using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPathLineFacingCurrentDirection : IPathLineFacingType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPathLineFacingCurrentDirection Instance;

	public override EPathLineFacingType Type => (EPathLineFacingType)Instance.Type;

	public virtual float? YawOffset
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.YawOffset;
		}
	}

	public static IPathLineFacingCurrentDirection Create(Aki.UniverseEditor.Interface.Fbs.Action.IPathLineFacingCurrentDirection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathLineFacingCurrentDirection
		{
			Instance = instance.Value
		};
	}
}
