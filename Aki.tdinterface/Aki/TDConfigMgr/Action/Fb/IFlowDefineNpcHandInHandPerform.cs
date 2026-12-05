using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowDefineNpcHandInHandPerform : IFlowDefineNpcGroupPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcHandInHandPerform Instance;

	public override ENpcGroupPerformType Type => (ENpcGroupPerformType)Instance.Type;

	public virtual string Key => Instance.Key;

	public static IFlowDefineNpcHandInHandPerform Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowDefineNpcHandInHandPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowDefineNpcHandInHandPerform
		{
			Instance = instance.Value
		};
	}
}
