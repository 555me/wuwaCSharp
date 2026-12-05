using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityActionContext : IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityActionContext Instance;

	public new virtual string Type => Instance.Type;

	public static IEntityActionContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityActionContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityActionContext
		{
			Instance = instance.Value
		};
	}
}
