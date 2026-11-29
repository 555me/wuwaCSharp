using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ReignsCallCard : ActionParams
{
	private IReignsCallCard Instance;

	public virtual int CardId => Instance.CardId;

	public static ReignsCallCard Create(IReignsCallCard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReignsCallCard
		{
			Instance = instance.Value
		};
	}
}
