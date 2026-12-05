using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IResetEntityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IResetEntityConfig Instance;

	public virtual EResetEntityType Type => (EResetEntityType)Instance.Type;

	public static IResetEntityConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IResetEntityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IResetEntityConfig
		{
			Instance = instance.Value
		};
	}
}
