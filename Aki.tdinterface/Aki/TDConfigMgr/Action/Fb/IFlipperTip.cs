using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlipperTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlipperTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static IFlipperTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlipperTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlipperTip
		{
			Instance = instance.Value
		};
	}
}
