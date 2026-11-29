using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUiShowConfig : ILiveUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiShowConfig Instance;

	public override ELiveUiType Type => (ELiveUiType)Instance.Type;

	public static ILiveUiShowConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiShowConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUiShowConfig
		{
			Instance = instance.Value
		};
	}
}
