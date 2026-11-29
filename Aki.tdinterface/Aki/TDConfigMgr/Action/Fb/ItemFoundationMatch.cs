using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ItemFoundationMatch : ActionParams
{
	private IItemFoundationMatch Instance;

	public virtual int MatchEntityId => Instance.MatchEntityId;

	public static ItemFoundationMatch Create(IItemFoundationMatch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ItemFoundationMatch
		{
			Instance = instance.Value
		};
	}
}
