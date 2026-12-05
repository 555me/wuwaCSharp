using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableAoiNotify : ActionParams
{
	private IEnableAoiNotify Instance;

	public virtual EAoiNotifyState State => (EAoiNotifyState)Instance.State;

	public static EnableAoiNotify Create(IEnableAoiNotify? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableAoiNotify
		{
			Instance = instance.Value
		};
	}
}
