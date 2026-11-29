using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPerformerAiMoveToEntity : IPerformerAiMoveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPerformerAiMoveToEntity Instance;

	public override EPerformerAiMoveToType Type => (EPerformerAiMoveToType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IPerformerAiMoveToEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IPerformerAiMoveToEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPerformerAiMoveToEntity
		{
			Instance = instance.Value
		};
	}
}
