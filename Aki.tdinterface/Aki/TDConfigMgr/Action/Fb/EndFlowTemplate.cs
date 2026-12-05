using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EndFlowTemplate : ActionParams
{
	private IEndFlowTemplate Instance;

	public virtual bool IsResetPosition => Instance.IsResetPosition;

	public static EndFlowTemplate Create(IEndFlowTemplate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EndFlowTemplate
		{
			Instance = instance.Value
		};
	}
}
