using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRedNameMonsterTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRedNameMonsterTip Instance;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual int MonsterId => Instance.MonsterId;

	public virtual float Duration => Instance.Duration;

	public static IRedNameMonsterTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IRedNameMonsterTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRedNameMonsterTip
		{
			Instance = instance.Value
		};
	}
}
