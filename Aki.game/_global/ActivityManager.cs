using System;
using System.Collections.Generic;
using Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using Aki.Game.Module.Activity.ActivityContent.MechaSync;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.ActivityPOI;
using CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;
using CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;
using CSharpScript.Game.Module.Activity.ActivityContent.Coop;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;
using CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.Activity.ActivityContent.LineCross;
using CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;
using CSharpScript.Game.Module.Activity.ActivityContent.MainLineReward;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;
using CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;
using CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;
using CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;
using CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity;
using CSharpScript.Game.Module.BossPiling;
using CSharpScript.Game.Module.DreamLink;
using CSharpScript.Game.Module.Giant.Activity;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.SolarSchool;
using CSharpScript.Game.Module.VillageInfr;

public class ActivityManager : IStaticVariableResetter
{
	private static Dictionary<ActivityType, IActivityControllerBase> ActivityControllerInstance;

	static ActivityManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ActivityControllerInstance = new Dictionary<ActivityType, IActivityControllerBase>();
	}

	public static void ResetStaticDefaultValue()
	{
		ActivityControllerInstance = null;
	}

	public static void Init()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		InitActivityController();
		foreach (ActivityType value2 in Enum.GetValues(typeof(ActivityType)))
		{
			if (!ActivityControllerInstance.TryGetValue(value2, out IActivityControllerBase _))
			{
				Log.Instance.Warn((ELogModule)202, (ELogAuthor)28, "没有注册活动类型", new ReadOnlySpan<(string, object)>(("type", (object)value2)));
			}
		}
	}

	private static void InitActivityController()
	{
		ActivityControllerInstance[(ActivityType)0] = ActivityRunController.Instance;
		ActivityControllerInstance[(ActivityType)1] = ActivityCollectionController.Instance;
		ActivityControllerInstance[(ActivityType)2] = ActivitySevenDaySignController.Instance;
		ActivityControllerInstance[(ActivityType)4] = ActivityNoviceJourneyController.Instance;
		ActivityControllerInstance[(ActivityType)110] = ActivityNewbieCourseV2Controller.Instance;
		ActivityControllerInstance[(ActivityType)200] = ActivityUniversalController.Instance;
		ActivityControllerInstance[(ActivityType)3] = ActivityTowerGuideController.Instance;
		ActivityControllerInstance[(ActivityType)5] = ActivityBeginnerBookController.Instance;
		ActivityControllerInstance[(ActivityType)6] = ActivityRogueController.Instance;
		ActivityControllerInstance[(ActivityType)8] = ActivityRoleTrialController.Instance;
		ActivityControllerInstance[(ActivityType)9] = ActivityMowingController.Instance;
		ActivityControllerInstance[(ActivityType)7] = ActivityDoubleRewardController.Instance;
		ActivityControllerInstance[(ActivityType)11] = ActivityPhantomCollectController.Instance;
		ActivityControllerInstance[(ActivityType)12] = ActivityDailyAdventureController.Instance;
		ActivityControllerInstance[(ActivityType)13] = ActivityLongShanController.Instance;
		ActivityControllerInstance[(ActivityType)14] = BossRushController.Instance;
		ActivityControllerInstance[(ActivityType)15] = ActivityTurntableController.Instance;
		ActivityControllerInstance[(ActivityType)20] = ActivityTimePointRewardController.Instance;
		ActivityControllerInstance[(ActivityType)16] = FragmentMemoryActivityController.Instance;
		ActivityControllerInstance[(ActivityType)19] = TowerDefenseController.Instance;
		ActivityControllerInstance[(ActivityType)17] = ActivityMoonChasingController.Instance;
		ActivityControllerInstance[(ActivityType)21] = ActivityLoopTowerController.Instance;
		ActivityControllerInstance[(ActivityType)39] = ActivityShipTowerController.Instance;
		ActivityControllerInstance[(ActivityType)120] = ActivityRoleTowerController.Instance;
		ActivityControllerInstance[(ActivityType)47] = ActivityDangoMonopolyController.Instance;
		ActivityControllerInstance[(ActivityType)54] = ActivityMoraleController.Instance;
		ActivityControllerInstance[(ActivityType)43] = ActivityMapExploreController.Instance;
		ActivityControllerInstance[(ActivityType)50] = ActivityRegressController.Instance;
		ActivityControllerInstance[(ActivityType)22] = ActivityRoleGiveController.Instance;
		ActivityControllerInstance[(ActivityType)24] = ActivityCorniceMeetingController.Instance;
		ActivityControllerInstance[(ActivityType)23] = ActivityMowingRiskController.Instance;
		ActivityControllerInstance[(ActivityType)25] = ActivityBlackCoastController.Instance;
		ActivityControllerInstance[(ActivityType)26] = DreamLinkController.Instance;
		ActivityControllerInstance[(ActivityType)73] = ArtemisActivityController.Instance;
		ActivityControllerInstance[(ActivityType)90] = DropCatchActivityController.Instance;
		ActivityControllerInstance[(ActivityType)27] = ActivityScratchTicketController.Instance;
		ActivityControllerInstance[(ActivityType)28] = ActivityVersionPreheatController.Instance;
		ActivityControllerInstance[(ActivityType)29] = MowingTowerController.Instance;
		ActivityControllerInstance[(ActivityType)30] = ActivityDirectTrainController.Instance;
		ActivityControllerInstance[(ActivityType)107] = DirectTrainActivityController.Instance;
		ActivityControllerInstance[(ActivityType)32] = ActivityMapTravelController.Instance;
		ActivityControllerInstance[(ActivityType)33] = FarmGoldController.Instance;
		ActivityControllerInstance[(ActivityType)31] = ActivitySpring25Controller.Instance;
		ActivityControllerInstance[(ActivityType)34] = ActivityLordGymController.Instance;
		ActivityControllerInstance[(ActivityType)35] = RoleSkinTrialController.Instance;
		ActivityControllerInstance[(ActivityType)36] = WeeklyRogueController.Instance;
		ActivityControllerInstance[(ActivityType)37] = ActivityFishingController.Instance;
		ActivityControllerInstance[(ActivityType)38] = ActivitySolarSpeedController.Instance;
		ActivityControllerInstance[(ActivityType)40] = BabelTowerController.Instance;
		ActivityControllerInstance[(ActivityType)42] = RacingBetsController.Instance;
		ActivityControllerInstance[(ActivityType)55] = FloroRanchController.Instance;
		ActivityControllerInstance[(ActivityType)45] = ActivityPermanentRogueController.Instance;
		ActivityControllerInstance[(ActivityType)53] = BeginnerCarnivalController.Instance;
		ActivityControllerInstance[(ActivityType)75] = ActivityRoleSkinRewardController.Instance;
		ActivityControllerInstance[(ActivityType)97] = AnniversaryActivityController.Instance;
		ActivityControllerInstance[(ActivityType)44] = DangoAbyssActivityController.Instance;
		ActivityControllerInstance[(ActivityType)41] = AvignonController.Instance;
		ActivityControllerInstance[(ActivityType)48] = CiacconaActivityController.Instance;
		ActivityControllerInstance[(ActivityType)46] = ActivityInviteNewbieController.Instance;
		ActivityControllerInstance[(ActivityType)49] = ActivityLinkageController.Instance;
		ActivityControllerInstance[(ActivityType)103] = LinkageRewardActivityController.Instance;
		ActivityControllerInstance[(ActivityType)51] = CumulativeShopController.Instance;
		ActivityControllerInstance[(ActivityType)52] = PhantomArenaController.Instance;
		ActivityControllerInstance[(ActivityType)62] = HonamiStoryController.Instance;
		ActivityControllerInstance[(ActivityType)56] = LifePointDrawActivityController.Instance;
		ActivityControllerInstance[(ActivityType)57] = ActivityTrapDefenseController.Instance;
		ActivityControllerInstance[(ActivityType)59] = ActivityFunPlayController.Instance;
		ActivityControllerInstance[(ActivityType)58] = ActivitySoarController.Instance;
		ActivityControllerInstance[(ActivityType)61] = LineCrossActivityController.Instance;
		ActivityControllerInstance[(ActivityType)63] = SurvivorsActivityController.Instance;
		ActivityControllerInstance[(ActivityType)60] = MoonSignInController.Instance;
		ActivityControllerInstance[(ActivityType)64] = FightPhotoController.Instance;
		ActivityControllerInstance[(ActivityType)79] = ActivityEncircleController.Instance;
		ActivityControllerInstance[(ActivityType)65] = ActivityPrizeDrawingController.Instance;
		ActivityControllerInstance[(ActivityType)68] = InfrastructureController.Instance;
		ActivityControllerInstance[(ActivityType)92] = VillageInfrController.Instance;
		ActivityControllerInstance[(ActivityType)67] = ActivityPreWarmController.Instance;
		ActivityControllerInstance[(ActivityType)71] = CoopActivityController.Instance;
		ActivityControllerInstance[(ActivityType)69] = AdvanceNoticeController.Instance;
		ActivityControllerInstance[(ActivityType)74] = ActivityMotorLinkageController.Instance;
		ActivityControllerInstance[(ActivityType)70] = PhantomArenaController.Instance;
		ActivityControllerInstance[(ActivityType)76] = ActivityRoadBookController.Instance;
		ActivityControllerInstance[(ActivityType)105] = ActivityRealmBetweenController.Instance;
		ActivityControllerInstance[(ActivityType)122] = ActivityArchipelagoController.Instance;
		ActivityControllerInstance[(ActivityType)72] = PhantomArenaGuideController.Instance;
		ActivityControllerInstance[(ActivityType)91] = ActivityTetrisController.Instance;
		ActivityControllerInstance[(ActivityType)116] = ActivityMatchThreeController.Instance;
		ActivityControllerInstance[(ActivityType)77] = WheelTowerController.Instance;
		ActivityControllerInstance[(ActivityType)82] = MotorParkourController.Instance;
		ActivityControllerInstance[(ActivityType)84] = CommonH5Controller.Instance;
		ActivityControllerInstance[(ActivityType)81] = SpringManorController.Instance;
		ActivityControllerInstance[(ActivityType)80] = ActivityNewPlayerSupportController.Instance;
		ActivityControllerInstance[(ActivityType)115] = ActivityMotorGiftController.Instance;
		ActivityControllerInstance[(ActivityType)108] = ActivityNewPlayerSupportActivityV2Controller.Instance;
		ActivityControllerInstance[(ActivityType)78] = MotorFightController.Instance;
		ActivityControllerInstance[(ActivityType)83] = TotalTopUpController.Instance;
		ActivityControllerInstance[(ActivityType)104] = RoleGiftController.Instance;
		ActivityControllerInstance[(ActivityType)96] = WuWuLogisticsActivityController.Instance;
		ActivityControllerInstance[(ActivityType)101] = MotorDecalLinkController.Instance;
		ActivityControllerInstance[(ActivityType)86] = ActivityFlagChallengeController.Instance;
		ActivityControllerInstance[(ActivityType)85] = ActivityMotorDevelopController.Instance;
		ActivityControllerInstance[(ActivityType)89] = ActivityFeiXuePreheatController.Instance;
		ActivityControllerInstance[(ActivityType)87] = RhythmShipController.Instance;
		ActivityControllerInstance[(ActivityType)98] = BossPilingController.Instance;
		ActivityControllerInstance[(ActivityType)99] = GolemHackingController.Instance;
		ActivityControllerInstance[(ActivityType)100] = CyberPunkController.Instance;
		ActivityControllerInstance[(ActivityType)102] = MultiMotorController.Instance;
		ActivityControllerInstance[(ActivityType)94] = PinballController.Instance;
		ActivityControllerInstance[(ActivityType)93] = KurotatoActivityController.Instance;
		ActivityControllerInstance[(ActivityType)106] = SheriffController.Instance;
		ActivityControllerInstance[(ActivityType)130] = ActivityMainLineRewardController.Instance;
		ActivityControllerInstance[(ActivityType)111] = NewbieMainController.Instance;
		ActivityControllerInstance[(ActivityType)109] = ActivityNewcomerJourneyController.Instance;
		ActivityControllerInstance[(ActivityType)114] = GuQinActivityController.Instance;
		ActivityControllerInstance[(ActivityType)112] = RoverlikeActivityController.Instance;
		ActivityControllerInstance[(ActivityType)113] = ActivityDangoBrawlController.Instance;
		ActivityControllerInstance[(ActivityType)10] = ActivityPoiController.Instance;
		ActivityControllerInstance[(ActivityType)118] = GiantActivityController.Instance;
		ActivityControllerInstance[(ActivityType)117] = SolarSchoolController.Instance;
		ActivityControllerInstance[(ActivityType)123] = ActivityRedNameMonsterController.Instance;
		ActivityControllerInstance[(ActivityType)125] = ActivityMechaSyncController.Instance;
		ActivityControllerInstance[(ActivityType)121] = DiceGameController.Instance;
		ActivityControllerInstance[(ActivityType)126] = ActivityGeographController.Instance;
	}

	public static IActivityControllerBase GetActivityController(ActivityType type)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityControllerInstance.TryGetValue(type, out IActivityControllerBase value))
		{
			return value;
		}
		return null;
	}

	public static IActivityControllerBase? GetActivityController(int type)
	{
		return ActivityControllerInstance.GetValueOrDefault((ActivityType)type);
	}

	public static void Clear()
	{
		ActivityControllerInstance.Clear();
	}
}
