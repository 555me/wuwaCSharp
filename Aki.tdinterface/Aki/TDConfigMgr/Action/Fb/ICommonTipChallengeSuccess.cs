using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipChallengeSuccess : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipChallengeSuccess Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string? EdTidMainText => null;

	public static ICommonTipChallengeSuccess Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipChallengeSuccess? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipChallengeSuccess
		{
			Instance = instance.Value
		};
	}
}
