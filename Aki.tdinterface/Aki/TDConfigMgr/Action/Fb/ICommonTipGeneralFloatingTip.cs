using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipGeneralFloatingTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipGeneralFloatingTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string? EdTidMainText => null;

	public static ICommonTipGeneralFloatingTip Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipGeneralFloatingTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipGeneralFloatingTip
		{
			Instance = instance.Value
		};
	}
}
