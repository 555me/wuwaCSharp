using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisionSettlementTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisionSettlementTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static IVisionSettlementTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisionSettlementTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisionSettlementTip
		{
			Instance = instance.Value
		};
	}
}
