using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoPilot;

namespace CSharpScript.Game.Ui;

public class AutoPilotInputDistribute : InputDistributeSetup
{
	private readonly List<string> TagNames = new List<string>();

	public override bool OnRefresh()
	{
		if (AutoPilotModel.Instance?.GetIsInAutoPilot() == true)
		{
			if (AutoPilotModel.Instance?.GetIsInMovieMode() == true)
			{
				TagNames.Clear();
				TagNames.Add("UiInputRoot");
				TagNames.Add("FightInputRoot.FightInput.ActionInput.VehicleMusicInputTag");
				SetInputDistributeTags(TagNames);
				Log.Instance.Info((ELogModule)31, (ELogAuthor)88, "[InputDistribute] 自动巡航电影模式下允许的输入", new ReadOnlySpan<(string, object)>(("tagNames", (object)TagNames)));
				return true;
			}
			TagNames.Clear();
			TagNames.Add("UiInputRoot");
			TagNames.Add("FightInputRoot.FightInput.AxisInput.CameraInput");
			TagNames.Add("FightInputRoot.FightInput.ActionInput.VehicleMusicInputTag");
			if (AutoPilotModel.Instance.IsAllowExitByMove)
			{
				TagNames.Add("FightInputRoot.FightInput.AxisInput.MoveInput");
			}
			SetInputDistributeTags(TagNames);
			Log.Instance.Info((ELogModule)31, (ELogAuthor)88, "[InputDistribute] 自动巡航下允许的输入", new ReadOnlySpan<(string, object)>(("tagNames", (object)TagNames)));
			return true;
		}
		return false;
	}
}
