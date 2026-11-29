using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DangoAbyssCreateRewardTreasureBox : ActionParams
{
	private IDangoAbyssCreateRewardTreasureBox Instance;

	public static DangoAbyssCreateRewardTreasureBox Create(IDangoAbyssCreateRewardTreasureBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DangoAbyssCreateRewardTreasureBox
		{
			Instance = instance.Value
		};
	}
}
