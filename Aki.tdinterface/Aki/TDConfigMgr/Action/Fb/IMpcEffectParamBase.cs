using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMpcEffectParamBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMpcEffectParamBase Instance;

	public virtual EMpcEffectParamType Type => (EMpcEffectParamType)Instance.Type;

	public static IMpcEffectParamBase Create(Aki.UniverseEditor.Interface.Fbs.Action.IMpcEffectParamBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMpcEffectParamBase
		{
			Instance = instance.Value
		};
	}
}
