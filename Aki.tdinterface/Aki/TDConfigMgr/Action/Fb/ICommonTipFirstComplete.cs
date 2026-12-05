using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipFirstComplete : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipFirstComplete Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidText => Instance.TidText;

	public virtual string? EdTidText => null;

	public static ICommonTipFirstComplete Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipFirstComplete? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipFirstComplete
		{
			Instance = instance.Value
		};
	}
}
