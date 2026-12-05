using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipTriggerDelegation : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipTriggerDelegation Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidMainText => Instance.TidMainText;

	public virtual string TidSubText => Instance.TidSubText;

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public static ICommonTipTriggerDelegation Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipTriggerDelegation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipTriggerDelegation
		{
			Instance = instance.Value
		};
	}
}
