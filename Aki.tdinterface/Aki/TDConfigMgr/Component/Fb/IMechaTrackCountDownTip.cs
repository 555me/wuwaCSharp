using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechaTrackCountDownTip : ITrampleTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechaTrackCountDownTip Instance;

	public override ETrampleTipType Type => (ETrampleTipType)Instance.Type;

	public virtual string TidCountDownTip => Instance.TidCountDownTip;

	public virtual string? EdTidCountDownTip => null;

	public static IMechaTrackCountDownTip Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechaTrackCountDownTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaTrackCountDownTip
		{
			Instance = instance.Value
		};
	}
}
