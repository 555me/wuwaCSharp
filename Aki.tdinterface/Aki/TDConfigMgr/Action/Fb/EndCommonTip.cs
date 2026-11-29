using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EndCommonTip : ActionParams
{
	private IEndCommonTip Instance;

	public virtual string Token => Instance.Token;

	public static EndCommonTip Create(IEndCommonTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EndCommonTip
		{
			Instance = instance.Value
		};
	}
}
