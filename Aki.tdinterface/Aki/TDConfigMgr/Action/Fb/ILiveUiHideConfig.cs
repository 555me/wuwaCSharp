using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUiHideConfig : ILiveUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiHideConfig Instance;

	public override ELiveUiType Type => (ELiveUiType)Instance.Type;

	public static ILiveUiHideConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiHideConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUiHideConfig
		{
			Instance = instance.Value
		};
	}
}
