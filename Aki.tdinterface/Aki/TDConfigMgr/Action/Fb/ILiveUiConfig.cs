using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiConfig Instance;

	public virtual ELiveUiType Type => (ELiveUiType)Instance.Type;

	public static ILiveUiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUiConfig
		{
			Instance = instance.Value
		};
	}
}
