using System.Collections.Generic;
using CSharpScript.Game.Module.AdventureGuide;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public static class DungeonExitHandlerDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDungeonSubType, InstanceDungeonExitHandlerBase> DungeonExitHandlerMap = new Dictionary<EDungeonSubType, InstanceDungeonExitHandlerBase>
	{
		[EDungeonSubType.TowerDefense] = new TowerDefenseExitHandler(),
		[EDungeonSubType.BabelTower] = new BattleBabelTowerExitHandler(),
		[EDungeonSubType.ShipTower] = new BattleShipTowerExitHandler(),
		[EDungeonSubType.RogueRes] = new MapRogueExitHandler(),
		[EDungeonSubType.Roguelike] = new RoguelikeExitHandler(),
		[EDungeonSubType.WeeklyRogue] = new RoguelikeExitHandler(),
		[EDungeonSubType.NewSingleTower] = new TowerExitHandler(),
		[EDungeonSubType.NewLoopTower] = new TowerExitHandler(),
		[EDungeonSubType.FightPhoto] = new FightPhotoExitHandler(),
		[EDungeonSubType.RoleTrial] = new RoleTrialExitHandler(),
		[EDungeonSubType.RoleTeach] = new RoleTeachingExitHandler(),
		[EDungeonSubType.LordInInstance] = new LordInInstanceExitHandler(),
		[EDungeonSubType.HonamiStory] = new HonamiStoryExitHandler(),
		[EDungeonSubType.Boss] = new LordInInstanceExitHandler(),
		[EDungeonSubType.LordGym] = new LordGymExitHandler(),
		[EDungeonSubType.NewTowerClimbing] = new WheelTowerExitHandler(),
		[EDungeonSubType.MotorcycleArrow] = new MotorFightExitHandler(),
		[EDungeonSubType.RhythmShip] = new RhythmShipExitHandler(),
		[EDungeonSubType.FlagChallenge] = new FlagChallengeExitHandler(),
		[EDungeonSubType.BossPiling] = new BossPilingExitHandler(),
		[EDungeonSubType.AdamSmasher] = new AdamSmasherExitHandler(),
		[EDungeonSubType.MultiMotor] = new MultiMotorExitHandler(),
		[EDungeonSubType.Kurotato] = new KurotatoExitHandler(),
		[EDungeonSubType.PlayInstShare] = new LordInInstanceExitHandler(),
		[EDungeonSubType.MonsterSettlementInstShare] = new LordInInstanceExitHandler(),
		[EDungeonSubType.NightmareLordInstShare] = new LordInInstanceExitHandler(),
		[EDungeonSubType.LordInstShare] = new LordInInstanceExitHandler(),
		[EDungeonSubType.SilentAreaInstShare] = new LordInInstanceExitHandler(),
		[EDungeonSubType.DangoBrawl] = new DangoBrawlExitHandler(),
		[EDungeonSubType.RoverRogue] = new RoverlikeExitHandler(),
		[EDungeonSubType.RoleTower] = new RoleTowerExitHandler()
	};
}
