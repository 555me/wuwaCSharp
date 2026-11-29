using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class StopUiScreenEffect : ActionParams
{
	private IStopUiScreenEffect Instance;

	public virtual string EffectDaPath => Instance.EffectDaPath;

	public static StopUiScreenEffect Create(IStopUiScreenEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new StopUiScreenEffect
		{
			Instance = instance.Value
		};
	}
}
