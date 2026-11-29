using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IReignsSetUiEffect : ActionParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IReignsSetUiEffect Instance;

	public virtual string Effect => Instance.Effect;

	public virtual bool IsVisible => Instance.IsVisible;

	public static IReignsSetUiEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IReignsSetUiEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IReignsSetUiEffect
		{
			Instance = instance.Value
		};
	}
}
