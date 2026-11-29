using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITimeLimitOptionGroupDefault : ITimeLimitOptionGroupBaseStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITimeLimitOptionGroupDefault Instance;

	public override ETimeLimitOptionGroupStyle Type => (ETimeLimitOptionGroupStyle)Instance.Type;

	public virtual int TimeoutOptionIndex => Instance.TimeoutOptionIndex;

	public virtual float TimeLimit => Instance.TimeLimit;

	public static ITimeLimitOptionGroupDefault Create(Aki.UniverseEditor.Interface.Fbs.Action.ITimeLimitOptionGroupDefault? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeLimitOptionGroupDefault
		{
			Instance = instance.Value
		};
	}
}
