using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipEnterInRange : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipEnterInRange Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string TidText => Instance.TidText;

	public virtual string? EdTidText => null;

	public static ICommonTipEnterInRange Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipEnterInRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipEnterInRange
		{
			Instance = instance.Value
		};
	}
}
