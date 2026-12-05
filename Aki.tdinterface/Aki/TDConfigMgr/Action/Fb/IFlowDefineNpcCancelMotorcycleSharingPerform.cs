using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowDefineNpcCancelMotorcycleSharingPerform : IFlowDefineNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcCancelMotorcycleSharingPerform Instance;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual string Key => Instance.Key;

	public static IFlowDefineNpcCancelMotorcycleSharingPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcCancelMotorcycleSharingPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowDefineNpcCancelMotorcycleSharingPerform
		{
			Instance = instance.Value
		};
	}
}
