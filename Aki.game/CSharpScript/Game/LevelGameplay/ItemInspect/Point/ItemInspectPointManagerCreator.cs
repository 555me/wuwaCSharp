using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Point;

public static class ItemInspectPointManagerCreator
{
	public static ItemInspectPointManager? createPointManager(ISequenceUnlockPoints config)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		ItemInspectPointManager itemInspectPointManager = null;
		if ((int)((IInteractPointConfig)config).Type == 0)
		{
			itemInspectPointManager = new SequenceUnlockPointManager();
		}
		if (itemInspectPointManager == null)
		{
			return null;
		}
		itemInspectPointManager.Init(config);
		return itemInspectPointManager;
	}
}
