using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public class LoadingDefine
{
	public interface IDungeonLoadingData
	{
		EWorldDungeonSubType? WorldSubType { get; set; }

		EUiViewName View { get; set; }

		bool? IgnoreExitLoading { get; set; }

		Func<int, bool>? Filter { get; set; }
	}

	public class DungeonLoadingData : IDungeonLoadingData
	{
		public EWorldDungeonSubType? WorldSubType { get; set; }

		public EUiViewName View { get; set; }

		public bool? IgnoreExitLoading { get; set; }

		public Func<int, bool>? Filter { get; set; }
	}

	[StaticVariableRuleIgnore]
	public static readonly EUiViewName[] loadingViewList = new EUiViewName[7]
	{
		EUiViewName.LoadingView,
		EUiViewName.RacingBetsLoadingView,
		EUiViewName.DangoAbyssWorldLoadingView,
		EUiViewName.RoleLoadingView,
		EUiViewName.PhantomArenaCardBattleLoadingView,
		EUiViewName.DarkTideLoadingView,
		EUiViewName.DiceGameBattleLoadingView
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDungeonSubType, IDungeonLoadingData> dungeonToLoadingViewMap = new Dictionary<EDungeonSubType, IDungeonLoadingData>
	{
		[EDungeonSubType.RacingBets] = new DungeonLoadingData
		{
			View = EUiViewName.RacingBetsLoadingView
		},
		[EDungeonSubType.DangoMonopoly] = new DungeonLoadingData
		{
			View = EUiViewName.RacingBetsLoadingView
		},
		[EDungeonSubType.DangoAbyssSmallWorld] = new DungeonLoadingData
		{
			View = EUiViewName.DangoAbyssWorldLoadingView
		},
		[EDungeonSubType.WorldInstance] = new DungeonLoadingData
		{
			WorldSubType = EWorldDungeonSubType.DangoSmallWorld,
			View = EUiViewName.DangoAbyssWorldLoadingView
		},
		[EDungeonSubType.TetrisGame] = new DungeonLoadingData
		{
			View = EUiViewName.TetrisGameLoading,
			IgnoreExitLoading = true
		},
		[EDungeonSubType.PhantomArena] = new DungeonLoadingData
		{
			View = EUiViewName.PhantomArenaCardBattleLoadingView,
			IgnoreExitLoading = true
		},
		[EDungeonSubType.LordGym] = new DungeonLoadingData
		{
			View = EUiViewName.LordGymLoadingView,
			Filter = IsThirdLordGymInstance
		},
		[EDungeonSubType.NewTowerClimbing] = new DungeonLoadingData
		{
			View = EUiViewName.WheelTowerLoadingView,
			IgnoreExitLoading = true
		},
		[EDungeonSubType.PinballBattle] = new DungeonLoadingData
		{
			View = EUiViewName.PinballLoadingView,
			IgnoreExitLoading = true
		},
		[EDungeonSubType.DiceGame] = new DungeonLoadingData
		{
			View = EUiViewName.DiceGameBattleLoadingView,
			IgnoreExitLoading = true
		},
		[EDungeonSubType.DarkTide] = new DungeonLoadingData
		{
			View = EUiViewName.DarkTideLoadingView,
			IgnoreExitLoading = true
		}
	};

	private static bool IsThirdLordGymInstance(int instanceId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<LordGymEntranceSet> configList = ConfigLordGymEntranceSetAll.GetConfigList(true);
		if (configList == null)
		{
			return false;
		}
		foreach (LordGymEntranceSet item in configList)
		{
			LordGymEntranceSet current = item;
			if (current.DungeonId == instanceId)
			{
				return current.Id == 200103;
			}
		}
		return false;
	}
}
