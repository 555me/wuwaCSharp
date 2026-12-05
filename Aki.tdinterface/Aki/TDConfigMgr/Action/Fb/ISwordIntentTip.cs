using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwordIntentTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwordIntentTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public static ISwordIntentTip Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwordIntentTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwordIntentTip
		{
			Instance = instance.Value
		};
	}
}
