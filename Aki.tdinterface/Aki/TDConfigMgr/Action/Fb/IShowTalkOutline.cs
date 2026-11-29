using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IShowTalkOutline
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkOutline Instance;

	public virtual int TextId => Instance.TextId;

	public virtual string? TidOutline => Instance.TidOutline;

	public virtual string? PlotLineKey => Instance.PlotLineKey;

	public static IShowTalkOutline Create(Aki.UniverseEditor.Interface.Fbs.Action.IShowTalkOutline? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowTalkOutline
		{
			Instance = instance.Value
		};
	}
}
