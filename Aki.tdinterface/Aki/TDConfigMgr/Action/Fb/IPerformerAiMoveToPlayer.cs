using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPerformerAiMoveToPlayer : IPerformerAiMoveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPerformerAiMoveToPlayer Instance;

	public override EPerformerAiMoveToType Type => (EPerformerAiMoveToType)Instance.Type;

	public static IPerformerAiMoveToPlayer Create(Aki.UniverseEditor.Interface.Fbs.Action.IPerformerAiMoveToPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPerformerAiMoveToPlayer
		{
			Instance = instance.Value
		};
	}
}
