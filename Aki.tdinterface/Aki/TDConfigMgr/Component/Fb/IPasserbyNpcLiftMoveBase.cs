using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcLiftMoveBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcLiftMoveBase Instance;

	public virtual EPasserbyNpcLiftMoveType Type => (EPasserbyNpcLiftMoveType)Instance.Type;

	public static IPasserbyNpcLiftMoveBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcLiftMoveBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcLiftMoveBase
		{
			Instance = instance.Value
		};
	}
}
