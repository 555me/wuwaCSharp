using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPathLineFacingCustomDirection : IPathLineFacingType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPathLineFacingCustomDirection Instance;

	public override EPathLineFacingType Type => (EPathLineFacingType)Instance.Type;

	public virtual float Yaw => Instance.Yaw;

	public static IPathLineFacingCustomDirection Create(Aki.UniverseEditor.Interface.Fbs.Action.IPathLineFacingCustomDirection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathLineFacingCustomDirection
		{
			Instance = instance.Value
		};
	}
}
