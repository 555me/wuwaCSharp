using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class BossPilingRandomBuff : ActionParams
{
	private IBossPilingRandomBuff Instance;

	public virtual int BuffPoolId => Instance.BuffPoolId;

	public static BossPilingRandomBuff Create(IBossPilingRandomBuff? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BossPilingRandomBuff
		{
			Instance = instance.Value
		};
	}
}
