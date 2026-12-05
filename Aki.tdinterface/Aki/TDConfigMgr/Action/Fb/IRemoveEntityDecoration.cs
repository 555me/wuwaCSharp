using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemoveEntityDecoration : IEntityDecorationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemoveEntityDecoration Instance;

	public override EEntityDecorationType Type => (EEntityDecorationType)Instance.Type;

	public static IRemoveEntityDecoration Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemoveEntityDecoration? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemoveEntityDecoration
		{
			Instance = instance.Value
		};
	}
}
