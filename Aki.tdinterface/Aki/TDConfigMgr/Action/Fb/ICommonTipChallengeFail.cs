using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipChallengeFail : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipChallengeFail Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string? EdTidMainText => null;

	public static ICommonTipChallengeFail Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipChallengeFail? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipChallengeFail
		{
			Instance = instance.Value
		};
	}
}
