using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITimeLimitOptionGroupBaseStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITimeLimitOptionGroupBaseStyle Instance;

	public virtual ETimeLimitOptionGroupStyle Type => (ETimeLimitOptionGroupStyle)Instance.Type;

	public static ITimeLimitOptionGroupBaseStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.ITimeLimitOptionGroupBaseStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeLimitOptionGroupBaseStyle
		{
			Instance = instance.Value
		};
	}
}
