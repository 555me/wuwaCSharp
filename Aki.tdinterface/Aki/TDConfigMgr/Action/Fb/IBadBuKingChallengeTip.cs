using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBadBuKingChallengeTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBadBuKingChallengeTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string WarningText => Instance.WarningText;

	public static IBadBuKingChallengeTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IBadBuKingChallengeTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBadBuKingChallengeTip
		{
			Instance = instance.Value
		};
	}
}
