using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDefaultLookAtType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDefaultLookAtType Instance;

	public virtual EDefaultLookAtType Type => (EDefaultLookAtType)Instance.Type;

	public static IDefaultLookAtType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDefaultLookAtType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDefaultLookAtType
		{
			Instance = instance.Value
		};
	}
}
