using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAddEntityDecoration : IEntityDecorationConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAddEntityDecoration Instance;

	public override EEntityDecorationType Type => (EEntityDecorationType)Instance.Type;

	public virtual string DecorationId => Instance.DecorationId;

	public static IAddEntityDecoration Create(Aki.UniverseEditor.Interface.Fbs.Action.IAddEntityDecoration? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAddEntityDecoration
		{
			Instance = instance.Value
		};
	}
}
