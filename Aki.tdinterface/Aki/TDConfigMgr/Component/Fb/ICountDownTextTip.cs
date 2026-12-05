using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICountDownTextTip : ITrampleTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICountDownTextTip Instance;

	public override ETrampleTipType Type => (ETrampleTipType)Instance.Type;

	public virtual string TidCountDownTip => Instance.TidCountDownTip;

	public virtual string? EdTidCountDownTip => null;

	public static ICountDownTextTip Create(Aki.UniverseEditor.Interface.Fbs.Component.ICountDownTextTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICountDownTextTip
		{
			Instance = instance.Value
		};
	}
}
