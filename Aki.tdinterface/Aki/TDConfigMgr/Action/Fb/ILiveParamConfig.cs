using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveParamConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveParamConfig Instance;

	public virtual ELiveParamType Type => (ELiveParamType)Instance.Type;

	public static ILiveParamConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveParamConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveParamConfig
		{
			Instance = instance.Value
		};
	}
}
