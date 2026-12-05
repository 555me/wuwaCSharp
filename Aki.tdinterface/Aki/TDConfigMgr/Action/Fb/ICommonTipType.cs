using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipType Instance;

	public virtual ECommonTipType Type => (ECommonTipType)Instance.Type;

	public static ICommonTipType Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTipType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTipType
		{
			Instance = instance.Value
		};
	}
}
