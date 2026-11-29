using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SendBattleTag : ActionParams
{
	private ISendBattleTag Instance;

	public virtual int TagConfigId => Instance.TagConfigId;

	public static SendBattleTag Create(ISendBattleTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SendBattleTag
		{
			Instance = instance.Value
		};
	}
}
