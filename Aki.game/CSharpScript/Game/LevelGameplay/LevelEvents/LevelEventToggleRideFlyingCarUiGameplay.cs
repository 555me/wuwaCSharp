using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.RideFlyingCar;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventToggleRideFlyingCarUiGameplay : LevelEventBase
{
	public LevelEventToggleRideFlyingCarUiGameplay(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ToggleRideFlyingCarUiGameplay val = (ToggleRideFlyingCarUiGameplay)(object)((inParams is ToggleRideFlyingCarUiGameplay) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)27, "飞车玩法开关行为参数不合法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IToggleRideFlyingCarUiGameplayConfig config = val.Config;
		IEnableRideFlyingCarUiGameplay val2 = (IEnableRideFlyingCarUiGameplay)(object)((config is IEnableRideFlyingCarUiGameplay) ? config : null);
		if (val2 == null)
		{
			if (config is IDisableRideFlyingCarUiGameplay)
			{
				RideFlyingCarController.Instance.DisableGameplay();
			}
			else
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)27, "飞车玩法开关配置不合法", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			RideFlyingCarController.Instance.EnableGameplay(val2);
		}
	}
}
