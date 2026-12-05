using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPhotographicTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPhotographicTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual string MainText => Instance.MainText;

	public static IPhotographicTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IPhotographicTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographicTip
		{
			Instance = instance.Value
		};
	}
}
