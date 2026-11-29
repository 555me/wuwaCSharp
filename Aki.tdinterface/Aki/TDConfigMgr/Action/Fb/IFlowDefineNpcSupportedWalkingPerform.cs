using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowDefineNpcSupportedWalkingPerform : IFlowDefineNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcSupportedWalkingPerform Instance;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual string Key => Instance.Key;

	public static IFlowDefineNpcSupportedWalkingPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcSupportedWalkingPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowDefineNpcSupportedWalkingPerform
		{
			Instance = instance.Value
		};
	}
}
