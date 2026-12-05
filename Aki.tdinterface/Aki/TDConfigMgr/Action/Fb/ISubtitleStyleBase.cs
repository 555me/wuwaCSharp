using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubtitleStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubtitleStyleBase Instance;

	public virtual ESubtitleStyle Type => (ESubtitleStyle)Instance.Type;

	public static ISubtitleStyleBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubtitleStyleBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubtitleStyleBase
		{
			Instance = instance.Value
		};
	}
}
