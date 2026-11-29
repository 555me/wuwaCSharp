using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDefaultAttachTiming : IAttachTiming
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDefaultAttachTiming Instance;

	public override EAttachTimingType Type => (EAttachTimingType)Instance.Type;

	public static IDefaultAttachTiming Create(Aki.UniverseEditor.Interface.Fbs.Component.IDefaultAttachTiming? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDefaultAttachTiming
		{
			Instance = instance.Value
		};
	}
}
