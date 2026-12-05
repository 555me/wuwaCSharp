using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Avg;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;

public class PinballAvgUtils
{
	public static string GetSpineAnimation(EPlotAvgCharacterSpineDirection direction, EAvgRoleAnimationType animationType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		return direction switch
		{
			EPlotAvgCharacterSpineDirection.Left => (int)animationType switch
			{
				0 => "Idle_Fight_B", 
				1 => "victor_B", 
				2 => "touch_B", 
				_ => "Idle_Fight_B", 
			}, 
			EPlotAvgCharacterSpineDirection.Right => (int)animationType switch
			{
				0 => "Idle_Fight", 
				1 => "victor", 
				2 => "touch", 
				3 => "Burst01", 
				4 => "dead", 
				5 => "revive", 
				6 => "Burst02", 
				_ => "Idle_Fight", 
			}, 
			_ => "Idle_Fight_B", 
		};
	}

	public static string GetSpineAnimationAkEvent(string animation)
	{
		switch (animation)
		{
		case "victor_B":
		case "victor":
			return "play_ui_catapultstory_avg_role_win";
		case "touch_B":
		case "touch":
			return "play_ui_catapultstory_avg_role_touch";
		case "dead":
			return "play_ui_catapultstory_avg_role_marble";
		case "revive":
			return "play_ui_catapultstory_avg_role_people";
		case "Burst01":
		case "Burst02":
			return "play_ui_catapultstory_avg_role_skill";
		default:
			return "";
		}
	}

	public static string GetMoveAkEvent(float moveSpeed)
	{
		if (moveSpeed < 313f)
		{
			return "play_ui_catapultstory_avg_role_move_slow";
		}
		return "play_ui_catapultstory_avg_role_move_fast";
	}
}
