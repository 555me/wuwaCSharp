using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowDefineNpcCancelSupportedWalkingPerform : IFlowDefineNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcCancelSupportedWalkingPerform Instance;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual string Key => Instance.Key;

	public static IFlowDefineNpcCancelSupportedWalkingPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcCancelSupportedWalkingPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowDefineNpcCancelSupportedWalkingPerform
		{
			Instance = instance.Value
		};
	}
}
