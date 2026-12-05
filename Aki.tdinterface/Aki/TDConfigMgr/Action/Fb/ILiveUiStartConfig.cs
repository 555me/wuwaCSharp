using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUiStartConfig : ILiveUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiStartConfig Instance;

	public override ELiveUiType Type => (ELiveUiType)Instance.Type;

	public static ILiveUiStartConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiStartConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUiStartConfig
		{
			Instance = instance.Value
		};
	}
}
