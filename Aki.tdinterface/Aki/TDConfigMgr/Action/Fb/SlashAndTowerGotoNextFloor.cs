using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SlashAndTowerGotoNextFloor : ActionParams
{
	private ISlashAndTowerGotoNextFloor Instance;

	public static SlashAndTowerGotoNextFloor Create(ISlashAndTowerGotoNextFloor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SlashAndTowerGotoNextFloor
		{
			Instance = instance.Value
		};
	}
}
