using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITrapDefenseTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefenseTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string MainText => Instance.MainText;

	public virtual ETrapDefenseTipType TipType => (ETrapDefenseTipType)Instance.TipType;

	public static ITrapDefenseTip Create(Aki.UniverseEditor.Interface.Fbs.Action.ITrapDefenseTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrapDefenseTip
		{
			Instance = instance.Value
		};
	}
}
