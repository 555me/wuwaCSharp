using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDestroyDynamicEntitiesType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDestroyDynamicEntitiesType Instance;

	public virtual EDynamicEntityType Type => (EDynamicEntityType)Instance.Type;

	public static IDestroyDynamicEntitiesType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDestroyDynamicEntitiesType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDestroyDynamicEntitiesType
		{
			Instance = instance.Value
		};
	}
}
