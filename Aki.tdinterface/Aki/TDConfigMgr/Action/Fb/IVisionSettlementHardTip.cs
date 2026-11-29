using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisionSettlementHardTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisionSettlementHardTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static IVisionSettlementHardTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisionSettlementHardTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisionSettlementHardTip
		{
			Instance = instance.Value
		};
	}
}
