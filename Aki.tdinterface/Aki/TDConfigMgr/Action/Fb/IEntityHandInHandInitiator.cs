using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityHandInHandInitiator : IHandInHandInitiatorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityHandInHandInitiator Instance;

	public override EHandInHandInitiatorType Type => (EHandInHandInitiatorType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IEntityHandInHandInitiator Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityHandInHandInitiator? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityHandInHandInitiator
		{
			Instance = instance.Value
		};
	}
}
