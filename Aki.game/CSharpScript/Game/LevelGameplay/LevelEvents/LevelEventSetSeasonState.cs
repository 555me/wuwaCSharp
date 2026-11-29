using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Season;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetSeasonState : LevelEventBase
{
	public LevelEventSetSeasonState(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ClientSetSeasonState val = (ClientSetSeasonState)(object)((inParams is ClientSetSeasonState) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		SeasonController.Instance.ApplyConfig(val.VolumeId, val.Config, (bool success) =>
		{
			FinishExecute(success);
		});
	}
}
