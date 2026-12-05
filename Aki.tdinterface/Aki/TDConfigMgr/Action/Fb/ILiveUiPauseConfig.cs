using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUiPauseConfig : ILiveUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiPauseConfig Instance;

	public override ELiveUiType Type => (ELiveUiType)Instance.Type;

	public static ILiveUiPauseConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiPauseConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUiPauseConfig
		{
			Instance = instance.Value
		};
	}
}
