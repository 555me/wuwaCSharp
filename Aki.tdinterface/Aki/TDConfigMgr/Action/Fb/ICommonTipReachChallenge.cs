using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipReachChallenge : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipReachChallenge Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string? EdTidMainText => null;

	public static ICommonTipReachChallenge Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipReachChallenge? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipReachChallenge
		{
			Instance = instance.Value
		};
	}
}
