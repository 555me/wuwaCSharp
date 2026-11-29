using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityDecorationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityDecorationConfig Instance;

	public virtual EEntityDecorationType Type => (EEntityDecorationType)Instance.Type;

	public static IEntityDecorationConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityDecorationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityDecorationConfig
		{
			Instance = instance.Value
		};
	}
}
