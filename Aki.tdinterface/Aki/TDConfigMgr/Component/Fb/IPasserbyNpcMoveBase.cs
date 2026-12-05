using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcMoveBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcMoveBase Instance;

	public virtual EPasserbyNpcMoveType Type => (EPasserbyNpcMoveType)Instance.Type;

	public static IPasserbyNpcMoveBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcMoveBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcMoveBase
		{
			Instance = instance.Value
		};
	}
}
