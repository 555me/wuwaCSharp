using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowDefineNpcMotorcycleSharingPerform : IFlowDefineNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcMotorcycleSharingPerform Instance;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual string Key => Instance.Key;

	public static IFlowDefineNpcMotorcycleSharingPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcMotorcycleSharingPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowDefineNpcMotorcycleSharingPerform
		{
			Instance = instance.Value
		};
	}
}
