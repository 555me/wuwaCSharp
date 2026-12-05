using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUiStyleGiantSubtitleOfLevelD : IUiStyleBaseOfLevelD
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUiStyleGiantSubtitleOfLevelD Instance;

	public override EUiStyleTypeOfLevelD Type => (EUiStyleTypeOfLevelD)Instance.Type;

	public virtual EGiantSubtitleStyle Style => (EGiantSubtitleStyle)Instance.Style;

	public static IUiStyleGiantSubtitleOfLevelD Create(Aki.UniverseEditor.Interface.Fbs.Action.IUiStyleGiantSubtitleOfLevelD? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUiStyleGiantSubtitleOfLevelD
		{
			Instance = instance.Value
		};
	}
}
