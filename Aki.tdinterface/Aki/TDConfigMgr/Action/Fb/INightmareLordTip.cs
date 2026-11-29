using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INightmareLordTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INightmareLordTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static INightmareLordTip Create(Aki.UniverseEditor.Interface.Fbs.Action.INightmareLordTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INightmareLordTip
		{
			Instance = instance.Value
		};
	}
}
