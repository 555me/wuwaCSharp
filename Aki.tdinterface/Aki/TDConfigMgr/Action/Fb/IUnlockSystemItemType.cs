using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUnlockSystemItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUnlockSystemItemType Instance;

	public virtual EUnlockSystemItemType Type => (EUnlockSystemItemType)Instance.Type;

	public static IUnlockSystemItemType Create(Aki.UniverseEditor.Interface.Fbs.Action.IUnlockSystemItemType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUnlockSystemItemType
		{
			Instance = instance.Value
		};
	}
}
