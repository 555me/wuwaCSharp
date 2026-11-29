using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class UnlockDungeonEntry : ActionParams
{
	private IUnlockDungeonEntry Instance;

	public virtual int DungeonEntryId => Instance.DungeonEntryId;

	public static UnlockDungeonEntry Create(IUnlockDungeonEntry? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new UnlockDungeonEntry
		{
			Instance = instance.Value
		};
	}
}
