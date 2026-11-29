using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICheckFlowLookAtPlayer : ICheckFlowLookAtTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtPlayer Instance;

	public override ECheckFlowLookAtTargetType Type => (ECheckFlowLookAtTargetType)Instance.Type;

	public static ICheckFlowLookAtPlayer Create(Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckFlowLookAtPlayer
		{
			Instance = instance.Value
		};
	}
}
