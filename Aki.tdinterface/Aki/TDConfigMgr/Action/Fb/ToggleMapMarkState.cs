using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ToggleMapMarkState : ActionParams
{
	private IToggleMapMarkState Instance;

	public virtual EMapMarkState Type => (EMapMarkState)Instance.Type;

	public static ToggleMapMarkState Create(IToggleMapMarkState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ToggleMapMarkState
		{
			Instance = instance.Value
		};
	}
}
