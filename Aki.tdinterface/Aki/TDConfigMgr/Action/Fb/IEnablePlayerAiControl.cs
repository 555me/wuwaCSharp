using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnablePlayerAiControl : IPlayerAiControlBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnablePlayerAiControl Instance;

	public override EPlayerAiControlType Type => (EPlayerAiControlType)Instance.Type;

	public virtual int BehaviorTree => Instance.BehaviorTree;

	public static IEnablePlayerAiControl Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnablePlayerAiControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnablePlayerAiControl
		{
			Instance = instance.Value
		};
	}
}
