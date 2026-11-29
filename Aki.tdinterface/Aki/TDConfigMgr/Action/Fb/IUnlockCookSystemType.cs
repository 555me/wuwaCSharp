using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUnlockCookSystemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUnlockCookSystemType Instance;

	public virtual EUnlockCookSystemType Type => (EUnlockCookSystemType)Instance.Type;

	public static IUnlockCookSystemType Create(Aki.UniverseEditor.Interface.Fbs.Action.IUnlockCookSystemType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUnlockCookSystemType
		{
			Instance = instance.Value
		};
	}
}
