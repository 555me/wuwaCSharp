using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICheckFlowLookAtTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtTarget Instance;

	public virtual ECheckFlowLookAtTargetType Type => (ECheckFlowLookAtTargetType)Instance.Type;

	public static ICheckFlowLookAtTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.ICheckFlowLookAtTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckFlowLookAtTarget
		{
			Instance = instance.Value
		};
	}
}
