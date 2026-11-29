using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnableSystem : ActionParams
{
	private IEnableSystem Instance;

	public virtual ESystem SystemType => (ESystem)Instance.SystemType;

	public virtual bool IsEnable => Instance.IsEnable;

	public static EnableSystem Create(IEnableSystem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnableSystem
		{
			Instance = instance.Value
		};
	}
}
