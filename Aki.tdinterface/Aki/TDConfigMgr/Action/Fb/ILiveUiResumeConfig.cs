using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiveUiResumeConfig : ILiveUiConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiResumeConfig Instance;

	public override ELiveUiType Type => (ELiveUiType)Instance.Type;

	public static ILiveUiResumeConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiveUiResumeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiveUiResumeConfig
		{
			Instance = instance.Value
		};
	}
}
