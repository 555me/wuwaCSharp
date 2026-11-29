using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAttachTiming
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAttachTiming Instance;

	public virtual EAttachTimingType Type => (EAttachTimingType)Instance.Type;

	public static IAttachTiming Create(Aki.UniverseEditor.Interface.Fbs.Component.IAttachTiming? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAttachTiming
		{
			Instance = instance.Value
		};
	}
}
