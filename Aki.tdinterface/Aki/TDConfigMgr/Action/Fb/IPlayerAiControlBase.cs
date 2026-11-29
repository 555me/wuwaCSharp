using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerAiControlBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerAiControlBase Instance;

	public virtual EPlayerAiControlType Type => (EPlayerAiControlType)Instance.Type;

	public static IPlayerAiControlBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerAiControlBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerAiControlBase
		{
			Instance = instance.Value
		};
	}
}
