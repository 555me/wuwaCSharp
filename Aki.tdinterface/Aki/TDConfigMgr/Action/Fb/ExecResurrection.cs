using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExecResurrection : ActionParams
{
	private IExecResurrection Instance;

	public virtual int ReviveId => Instance.ReviveId;

	public static ExecResurrection Create(IExecResurrection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExecResurrection
		{
			Instance = instance.Value
		};
	}
}
