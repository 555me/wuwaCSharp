using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Season;

public static class SeasonDefine
{
	public const string SeasonMpcPath = "/Game/Aki/Render/Shaders/Scene/Interaction/MPC_SceneInteraction.MPC_SceneInteraction";

	public const string SeasonTimelineParamName = "SeasonTransitionTimeLine";

	public const string SeasonAudioStateGroup = "game_scene_season";

	public const string SeasonAudioRtpc = "season_mpc_value";

	public static double GetSeasonTimelineValue(ESeason season)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		return (int)season switch
		{
			0 => 0.25, 
			1 => 0.5, 
			2 => 0.75, 
			3 => 0.0, 
			_ => 0.0, 
		};
	}

	public static ESeason GetNextSeasonInLoop(ESeason season)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		return (int)season switch
		{
			0 => (ESeason)1, 
			1 => (ESeason)2, 
			2 => (ESeason)3, 
			3 => (ESeason)0, 
			_ => (ESeason)0, 
		};
	}

	public static string FormatSeason(ESeason season)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		return (int)season switch
		{
			0 => "春", 
			1 => "夏", 
			2 => "秋", 
			3 => "冬", 
			_ => $"未知({season})", 
		};
	}

	public static string GetSeasonAudioName(ESeason season)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		return (int)season switch
		{
			0 => "spring", 
			1 => "summer", 
			2 => "autumn", 
			3 => "winter", 
			_ => "winter", 
		};
	}

	public static string FormatLoopPhase(ESeasonLoopPhase phase)
	{
		return phase switch
		{
			ESeasonLoopPhase.Hold => "Hold", 
			ESeasonLoopPhase.Transition => "Transition", 
			_ => $"未知({phase})", 
		};
	}

	public static string FormatDriverPhase(ESeasonDriverPhase phase)
	{
		return phase switch
		{
			ESeasonDriverPhase.Idle => "Idle", 
			ESeasonDriverPhase.Looping => "Looping", 
			ESeasonDriverPhase.Switching => "Switching", 
			_ => $"未知({phase})", 
		};
	}
}
