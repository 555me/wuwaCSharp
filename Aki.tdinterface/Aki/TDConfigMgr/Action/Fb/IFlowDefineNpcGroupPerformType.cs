using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowDefineNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcGroupPerformType Instance;

	public virtual ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public static IFlowDefineNpcGroupPerformType Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcGroupPerformType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowDefineNpcGroupPerformType
		{
			Instance = instance.Value
		};
	}
}
