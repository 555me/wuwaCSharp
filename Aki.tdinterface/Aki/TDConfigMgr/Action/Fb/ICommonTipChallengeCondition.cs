using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipChallengeCondition : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipChallengeCondition Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static ICommonTipChallengeCondition Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipChallengeCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipChallengeCondition
		{
			Instance = instance.Value
		};
	}
}
