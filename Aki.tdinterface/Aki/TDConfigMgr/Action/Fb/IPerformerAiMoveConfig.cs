using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPerformerAiMoveConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPerformerAiMoveConfig Instance;

	public virtual EPerformerAiMoveToType Type => (EPerformerAiMoveToType)Instance.Type;

	public static IPerformerAiMoveConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPerformerAiMoveConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPerformerAiMoveConfig
		{
			Instance = instance.Value
		};
	}
}
