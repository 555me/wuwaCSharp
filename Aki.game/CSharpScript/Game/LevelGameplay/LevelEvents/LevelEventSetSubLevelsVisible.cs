using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.World.Controller;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetSubLevelsVisible : LevelEventBase
{
	public LevelEventSetSubLevelsVisible(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ExecuteNew(inParams, context);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			return;
		}
		ClientPreEnableSubLevels val = (ClientPreEnableSubLevels)(object)((inParams is ClientPreEnableSubLevels) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为.LevelEventSetSubLevelsVisible 参数不正确", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SubLevelController.Instance.SetSubLevelVisible(new SetSubLevelVisibleParams
		{
			ActionParams = val,
			Context = context,
			ActionId = Id,
			GroupId = GroupId,
			FinishCallback = (bool _) =>
			{
				FinishExecute(value: true);
			}
		});
	}
}
