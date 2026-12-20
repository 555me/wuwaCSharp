using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ActivityData : IMessage<ActivityData>, IMessage, IEquatable<ActivityData>, IDeepCloneable<ActivityData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		ParkourActivity = 10,
		SignActivity = 11,
		NewBieCourseActivity = 12,
		DoubleInstActivityReward = 13,
		HarvestActivity = 14,
		RoleTrialInfoActivity = 15,
		PhantomCollectActivity = 16,
		GatherActivityInfo = 17,
		DailyAdventureActivityData = 18,
		RoguelikeActivityData = 19,
		LongShanActivityData = 20,
		TurntableActivityData = 21,
		BossRushActivityData = 22,
		TrackMoonActivityTaskData = 23,
		TimePointRewardActivityData = 24,
		TowerDefenceActivityData = 25,
		CircumFluenceTaskData = 26,
		TraceMoonPhaseData = 27,
		CorniceMeetingData = 28,
		RiskHarvestActivityInfo = 29,
		BlackCoastThemeActivityData = 31,
		RogueWhiteCatData = 32,
		ScratchCardActivityInfo = 34,
		PreheatSignActivityInfo = 35,
		MowTowerActivityInfo = 36,
		FarmGoldInfo = 37,
		SpringSignInfo = 38,
		MapTravelActivityInfo = 39,
		RoleSkinTrialInfoActivity = 40,
		FishingActivityInfo = 41,
		RogueWeeklyData = 43,
		TeamParkourLevelActivityInfo = 44,
		BabelActivityInfo = 45,
		RacingBetsData = 46,
		ExploreActivityInfo = 47,
		RogueResActivityData = 48,
		AvignonActivityInfo = 49,
		AbyssInfo = 50,
		H5CircumFluenceData = 51,
		DangoMonopolyActivityData = 52,
		CiacconaActivityPbData = 53,
		ActivityLinkageData = 54,
		RegressData = 55,
		ConsumptiveActivityInfo = 56,
		PhantomBattleActivityInfo = 57,
		NewbieCarnivalData = 58,
		MoraleActivityData = 59,
		FloroRanchActivityData = 60,
		LifePointChallenge = 61,
		TrapDefenseActivityInfo = 62,
		FunPlayActivityInfo = 63,
		JinzhouFlyData = 64,
		LineCrossActivityData = 65,
		MoonPhaseActivityData = 66,
		HonamiStoryActivityInfo = 71,
		PhotoFightActivityData = 72,
		SurvivorsActivityData = 73,
		WuWuKujiActivityInfo = 74,
		AdvertisingPageInfo = 75,
		ArtemisActivityInfo = 76,
		RoleCoopActivityData = 77,
		MotorCycleIpActivityData = 78,
		PhantomBattleRecordActivityInfo = 79,
		InfrThemeActivityPb = 80,
		RoadBookActivityInfo = 81,
		PhantomBattleGuideActivity = 82,
		NewTowerClimbingActivityData = 83,
		NewPlayerSupportActivityData = 84,
		MotorParkourActivityInfo = 85,
		SpringFestivalActivityInfo = 86,
		TotalTopUpActivityInfo = 87,
		MotorFightActivityPb = 88,
		H5ViewActivityData = 89,
		SkinRewardActivityData = 90,
		EncircleActivityPb = 91,
		MotorDevelopActivityData = 92,
		FlagChallengeActivityInfo = 93,
		FeiXuePreheatActivityInfo = 94,
		RhythmActivityPb = 95,
		DropCatchActivityInfo = 96,
		TetrisActivityInfo = 97,
		PinballActivityData = 98,
		BossPilingActivityInfo = 99,
		ThemeCelebration = 100,
		WuWuWeekActivity = 101,
		MotorDecalActivityData = 102,
		LinkageCheckInActivityData = 103,
		RoleGiftActivityData = 104,
		KurotatoActivityData = 105,
		GolemCrackActivityInfo = 106,
		EdgeRunnerActivityInfo = 107,
		OnlineMotorActivityData = 108,
		RealmBetweenActivityInfo = 109,
		ThroughTrainSummaryActivityData = 110,
		NewbieMainActivityPb = 111,
		NewbieCourseV2ActivityPb = 112,
		NewbieAdventureV2Pb = 113,
		NewPlayerSupportActivityV2Pb = 114,
		ThroughTrainActivityData = 115,
		RoverRogueActivityData = 116,
		DangoBrawlActivityInfo = 117,
		QingXiaoActivityInfo = 118,
		MatchThreeActivityInfo = 120,
		GiantActivityInfo = 121,
		DiceGameActivityData = 122,
		SolarSchoolActivityPb = 123,
		RoleTowerActivityData = 125,
		ArchipelagoActivityInfo = 126,
		MechaSyncActivityInfo = 127,
		GeographActivityInfo = 128,
		MainlineRewardActivityInfo = 132
	}

	private static readonly MessageParser<ActivityData> _parser = new MessageParser<ActivityData>((Func<ActivityData>)(() => new ActivityData()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TypeFieldNumber = 2;

	private ActivityType type_;

	public const int BeginShowTimeFieldNumber = 3;

	private long beginShowTime_;

	public const int EndShowTimeFieldNumber = 4;

	private long endShowTime_;

	public const int BeginOpenTimeFieldNumber = 5;

	private long beginOpenTime_;

	public const int EndOpenTimeFieldNumber = 6;

	private long endOpenTime_;

	public const int IsUnlockFieldNumber = 7;

	private bool isUnlock_;

	public const int CompletePreQuestsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_completePreQuests_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> completePreQuests_ = new RepeatedField<int>();

	public const int IsFirstOpenFieldNumber = 9;

	private bool isFirstOpen_;

	public const int FinishConditionsFieldNumber = 30;

	private static readonly FieldCodec<int> _repeated_finishConditions_codec = FieldCodec.ForInt32(242u);

	private readonly RepeatedField<int> finishConditions_ = new RepeatedField<int>();

	public const int ActivityOpenTypeFieldNumber = 33;

	private ActivityOpenType activityOpenType_;

	public const int CanPreOpenFieldNumber = 42;

	private bool canPreOpen_;

	public const int LimitBeginTimeFieldNumber = 67;

	private long limitBeginTime_;

	public const int LimitEndTimeFieldNumber = 68;

	private long limitEndTime_;

	public const int LimitRewardBeginTimeFieldNumber = 69;

	private long limitRewardBeginTime_;

	public const int LimitRewardEndTimeFieldNumber = 70;

	private long limitRewardEndTime_;

	public const int ParkourActivityFieldNumber = 10;

	public const int SignActivityFieldNumber = 11;

	public const int NewBieCourseActivityFieldNumber = 12;

	public const int DoubleInstActivityRewardFieldNumber = 13;

	public const int HarvestActivityFieldNumber = 14;

	public const int RoleTrialInfoActivityFieldNumber = 15;

	public const int PhantomCollectActivityFieldNumber = 16;

	public const int GatherActivityInfoFieldNumber = 17;

	public const int DailyAdventureActivityDataFieldNumber = 18;

	public const int RoguelikeActivityDataFieldNumber = 19;

	public const int LongShanActivityDataFieldNumber = 20;

	public const int TurntableActivityDataFieldNumber = 21;

	public const int BossRushActivityDataFieldNumber = 22;

	public const int TrackMoonActivityTaskDataFieldNumber = 23;

	public const int TimePointRewardActivityDataFieldNumber = 24;

	public const int TowerDefenceActivityDataFieldNumber = 25;

	public const int CircumFluenceTaskDataFieldNumber = 26;

	public const int TraceMoonPhaseDataFieldNumber = 27;

	public const int CorniceMeetingDataFieldNumber = 28;

	public const int RiskHarvestActivityInfoFieldNumber = 29;

	public const int BlackCoastThemeActivityDataFieldNumber = 31;

	public const int RogueWhiteCatDataFieldNumber = 32;

	public const int ScratchCardActivityInfoFieldNumber = 34;

	public const int PreheatSignActivityInfoFieldNumber = 35;

	public const int MowTowerActivityInfoFieldNumber = 36;

	public const int FarmGoldInfoFieldNumber = 37;

	public const int SpringSignInfoFieldNumber = 38;

	public const int MapTravelActivityInfoFieldNumber = 39;

	public const int RoleSkinTrialInfoActivityFieldNumber = 40;

	public const int FishingActivityInfoFieldNumber = 41;

	public const int RogueWeeklyDataFieldNumber = 43;

	public const int TeamParkourLevelActivityInfoFieldNumber = 44;

	public const int BabelActivityInfoFieldNumber = 45;

	public const int RacingBetsDataFieldNumber = 46;

	public const int ExploreActivityInfoFieldNumber = 47;

	public const int RogueResActivityDataFieldNumber = 48;

	public const int AvignonActivityInfoFieldNumber = 49;

	public const int AbyssInfoFieldNumber = 50;

	public const int H5CircumFluenceDataFieldNumber = 51;

	public const int DangoMonopolyActivityDataFieldNumber = 52;

	public const int CiacconaActivityPbDataFieldNumber = 53;

	public const int ActivityLinkageDataFieldNumber = 54;

	public const int RegressDataFieldNumber = 55;

	public const int ConsumptiveActivityInfoFieldNumber = 56;

	public const int PhantomBattleActivityInfoFieldNumber = 57;

	public const int NewbieCarnivalDataFieldNumber = 58;

	public const int MoraleActivityDataFieldNumber = 59;

	public const int FloroRanchActivityDataFieldNumber = 60;

	public const int LifePointChallengeFieldNumber = 61;

	public const int TrapDefenseActivityInfoFieldNumber = 62;

	public const int FunPlayActivityInfoFieldNumber = 63;

	public const int JinzhouFlyDataFieldNumber = 64;

	public const int LineCrossActivityDataFieldNumber = 65;

	public const int MoonPhaseActivityDataFieldNumber = 66;

	public const int HonamiStoryActivityInfoFieldNumber = 71;

	public const int PhotoFightActivityDataFieldNumber = 72;

	public const int SurvivorsActivityDataFieldNumber = 73;

	public const int WuWuKujiActivityInfoFieldNumber = 74;

	public const int AdvertisingPageInfoFieldNumber = 75;

	public const int ArtemisActivityInfoFieldNumber = 76;

	public const int RoleCoopActivityDataFieldNumber = 77;

	public const int MotorCycleIpActivityDataFieldNumber = 78;

	public const int PhantomBattleRecordActivityInfoFieldNumber = 79;

	public const int InfrThemeActivityPbFieldNumber = 80;

	public const int RoadBookActivityInfoFieldNumber = 81;

	public const int PhantomBattleGuideActivityFieldNumber = 82;

	public const int NewTowerClimbingActivityDataFieldNumber = 83;

	public const int NewPlayerSupportActivityDataFieldNumber = 84;

	public const int MotorParkourActivityInfoFieldNumber = 85;

	public const int SpringFestivalActivityInfoFieldNumber = 86;

	public const int TotalTopUpActivityInfoFieldNumber = 87;

	public const int MotorFightActivityPbFieldNumber = 88;

	public const int H5ViewActivityDataFieldNumber = 89;

	public const int SkinRewardActivityDataFieldNumber = 90;

	public const int EncircleActivityPbFieldNumber = 91;

	public const int MotorDevelopActivityDataFieldNumber = 92;

	public const int FlagChallengeActivityInfoFieldNumber = 93;

	public const int FeiXuePreheatActivityInfoFieldNumber = 94;

	public const int RhythmActivityPbFieldNumber = 95;

	public const int DropCatchActivityInfoFieldNumber = 96;

	public const int TetrisActivityInfoFieldNumber = 97;

	public const int PinballActivityDataFieldNumber = 98;

	public const int BossPilingActivityInfoFieldNumber = 99;

	public const int ThemeCelebrationFieldNumber = 100;

	public const int WuWuWeekActivityFieldNumber = 101;

	public const int MotorDecalActivityDataFieldNumber = 102;

	public const int LinkageCheckInActivityDataFieldNumber = 103;

	public const int RoleGiftActivityDataFieldNumber = 104;

	public const int KurotatoActivityDataFieldNumber = 105;

	public const int GolemCrackActivityInfoFieldNumber = 106;

	public const int EdgeRunnerActivityInfoFieldNumber = 107;

	public const int OnlineMotorActivityDataFieldNumber = 108;

	public const int RealmBetweenActivityInfoFieldNumber = 109;

	public const int ThroughTrainSummaryActivityDataFieldNumber = 110;

	public const int NewbieMainActivityPbFieldNumber = 111;

	public const int NewbieCourseV2ActivityPbFieldNumber = 112;

	public const int NewbieAdventureV2PbFieldNumber = 113;

	public const int NewPlayerSupportActivityV2PbFieldNumber = 114;

	public const int ThroughTrainActivityDataFieldNumber = 115;

	public const int RoverRogueActivityDataFieldNumber = 116;

	public const int DangoBrawlActivityInfoFieldNumber = 117;

	public const int QingXiaoActivityInfoFieldNumber = 118;

	public const int MatchThreeActivityInfoFieldNumber = 120;

	public const int GiantActivityInfoFieldNumber = 121;

	public const int DiceGameActivityDataFieldNumber = 122;

	public const int SolarSchoolActivityPbFieldNumber = 123;

	public const int RoleTowerActivityDataFieldNumber = 125;

	public const int ArchipelagoActivityInfoFieldNumber = 126;

	public const int MechaSyncActivityInfoFieldNumber = 127;

	public const int GeographActivityInfoFieldNumber = 128;

	public const int MainlineRewardActivityInfoFieldNumber = 132;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ActivityData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginShowTime
	{
		get
		{
			return beginShowTime_;
		}
		set
		{
			beginShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndShowTime
	{
		get
		{
			return endShowTime_;
		}
		set
		{
			endShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginOpenTime
	{
		get
		{
			return beginOpenTime_;
		}
		set
		{
			beginOpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndOpenTime
	{
		get
		{
			return endOpenTime_;
		}
		set
		{
			endOpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CompletePreQuests => completePreQuests_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFirstOpen
	{
		get
		{
			return isFirstOpen_;
		}
		set
		{
			isFirstOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FinishConditions => finishConditions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityOpenType ActivityOpenType
	{
		get
		{
			return activityOpenType_;
		}
		set
		{
			activityOpenType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanPreOpen
	{
		get
		{
			return canPreOpen_;
		}
		set
		{
			canPreOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitBeginTime
	{
		get
		{
			return limitBeginTime_;
		}
		set
		{
			limitBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitEndTime
	{
		get
		{
			return limitEndTime_;
		}
		set
		{
			limitEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitRewardBeginTime
	{
		get
		{
			return limitRewardBeginTime_;
		}
		set
		{
			limitRewardBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitRewardEndTime
	{
		get
		{
			return limitRewardEndTime_;
		}
		set
		{
			limitRewardEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParkourActivity ParkourActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.ParkourActivity)
			{
				return null;
			}
			return (ParkourActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ParkourActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignActivity SignActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.SignActivity)
			{
				return null;
			}
			return (SignActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SignActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewBieCourseActivity NewBieCourseActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewBieCourseActivity)
			{
				return null;
			}
			return (NewBieCourseActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewBieCourseActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DoubleInstActivityReward DoubleInstActivityReward
	{
		get
		{
			if (dataCase_ != DataOneofCase.DoubleInstActivityReward)
			{
				return null;
			}
			return (DoubleInstActivityReward)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DoubleInstActivityReward : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivity HarvestActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.HarvestActivity)
			{
				return null;
			}
			return (HarvestActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.HarvestActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialInfoActivity RoleTrialInfoActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleTrialInfoActivity)
			{
				return null;
			}
			return (RoleTrialInfoActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleTrialInfoActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomCollectActivity PhantomCollectActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.PhantomCollectActivity)
			{
				return null;
			}
			return (PhantomCollectActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PhantomCollectActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GatherActivityInfo GatherActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.GatherActivityInfo)
			{
				return null;
			}
			return (GatherActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GatherActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyAdventureActivityData DailyAdventureActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.DailyAdventureActivityData)
			{
				return null;
			}
			return (DailyAdventureActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DailyAdventureActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeActivityData RoguelikeActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoguelikeActivityData)
			{
				return null;
			}
			return (RoguelikeActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoguelikeActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanActivity LongShanActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.LongShanActivityData)
			{
				return null;
			}
			return (LongShanActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LongShanActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TurntableActivityData TurntableActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.TurntableActivityData)
			{
				return null;
			}
			return (TurntableActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TurntableActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushActivityData BossRushActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.BossRushActivityData)
			{
				return null;
			}
			return (BossRushActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BossRushActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTaskData TrackMoonActivityTaskData
	{
		get
		{
			if (dataCase_ != DataOneofCase.TrackMoonActivityTaskData)
			{
				return null;
			}
			return (ActivityTaskData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TrackMoonActivityTaskData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimePointRewardActivityData TimePointRewardActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.TimePointRewardActivityData)
			{
				return null;
			}
			return (TimePointRewardActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TimePointRewardActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceActivityInfo TowerDefenceActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.TowerDefenceActivityData)
			{
				return null;
			}
			return (TowerDefenceActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TowerDefenceActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CircumFluenceData CircumFluenceTaskData
	{
		get
		{
			if (dataCase_ != DataOneofCase.CircumFluenceTaskData)
			{
				return null;
			}
			return (CircumFluenceData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CircumFluenceTaskData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TraceMoonPhaseData TraceMoonPhaseData
	{
		get
		{
			if (dataCase_ != DataOneofCase.TraceMoonPhaseData)
			{
				return null;
			}
			return (TraceMoonPhaseData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TraceMoonPhaseData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingData CorniceMeetingData
	{
		get
		{
			if (dataCase_ != DataOneofCase.CorniceMeetingData)
			{
				return null;
			}
			return (CorniceMeetingData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CorniceMeetingData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestActivityInfo RiskHarvestActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.RiskHarvestActivityInfo)
			{
				return null;
			}
			return (RiskHarvestActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RiskHarvestActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackCoastThemeActivity BlackCoastThemeActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.BlackCoastThemeActivityData)
			{
				return null;
			}
			return (BlackCoastThemeActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BlackCoastThemeActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWhiteCatData RogueWhiteCatData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueWhiteCatData)
			{
				return null;
			}
			return (RogueWhiteCatData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueWhiteCatData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardActivityInfo ScratchCardActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.ScratchCardActivityInfo)
			{
				return null;
			}
			return (ScratchCardActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ScratchCardActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignActivityInfo PreheatSignActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.PreheatSignActivityInfo)
			{
				return null;
			}
			return (PreheatSignActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PreheatSignActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerActivityInfo MowTowerActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.MowTowerActivityInfo)
			{
				return null;
			}
			return (MowTowerActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MowTowerActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldInfo FarmGoldInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.FarmGoldInfo)
			{
				return null;
			}
			return (FarmGoldInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FarmGoldInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringSignInfo SpringSignInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.SpringSignInfo)
			{
				return null;
			}
			return (SpringSignInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SpringSignInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapTravelActivityInfo MapTravelActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.MapTravelActivityInfo)
			{
				return null;
			}
			return (MapTravelActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MapTravelActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialInfoActivity RoleSkinTrialInfoActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleSkinTrialInfoActivity)
			{
				return null;
			}
			return (RoleSkinTrialInfoActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleSkinTrialInfoActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityInfo FishingActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.FishingActivityInfo)
			{
				return null;
			}
			return (FishingActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FishingActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyData RogueWeeklyData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueWeeklyData)
			{
				return null;
			}
			return (RogueWeeklyData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueWeeklyData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamParkourLevelActivityInfo TeamParkourLevelActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.TeamParkourLevelActivityInfo)
			{
				return null;
			}
			return (TeamParkourLevelActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TeamParkourLevelActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityInfo BabelActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.BabelActivityInfo)
			{
				return null;
			}
			return (BabelActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BabelActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsActivityData RacingBetsData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RacingBetsData)
			{
				return null;
			}
			return (RacingBetsActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RacingBetsData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreActivityInfo ExploreActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.ExploreActivityInfo)
			{
				return null;
			}
			return (ExploreActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ExploreActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResActivityData RogueResActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RogueResActivityData)
			{
				return null;
			}
			return (RogueResActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RogueResActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvignonActivityInfo AvignonActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.AvignonActivityInfo)
			{
				return null;
			}
			return (AvignonActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AvignonActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssInfo AbyssInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.AbyssInfo)
			{
				return null;
			}
			return (AbyssInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AbyssInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5CircumFluenceActivityData H5CircumFluenceData
	{
		get
		{
			if (dataCase_ != DataOneofCase.H5CircumFluenceData)
			{
				return null;
			}
			return (H5CircumFluenceActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.H5CircumFluenceData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyActivityPbData DangoMonopolyActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.DangoMonopolyActivityData)
			{
				return null;
			}
			return (DangoMonopolyActivityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DangoMonopolyActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaActivityPbData CiacconaActivityPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.CiacconaActivityPbData)
			{
				return null;
			}
			return (CiacconaActivityPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CiacconaActivityPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityLinkageData ActivityLinkageData
	{
		get
		{
			if (dataCase_ != DataOneofCase.ActivityLinkageData)
			{
				return null;
			}
			return (ActivityLinkageData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ActivityLinkageData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressData RegressData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RegressData)
			{
				return null;
			}
			return (RegressData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RegressData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveActivityInfo ConsumptiveActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.ConsumptiveActivityInfo)
			{
				return null;
			}
			return (ConsumptiveActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ConsumptiveActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleActivityInfo PhantomBattleActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.PhantomBattleActivityInfo)
			{
				return null;
			}
			return (PhantomBattleActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PhantomBattleActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCarnivalData NewbieCarnivalData
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewbieCarnivalData)
			{
				return null;
			}
			return (NewbieCarnivalData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewbieCarnivalData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleActivityData MoraleActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MoraleActivityData)
			{
				return null;
			}
			return (MoraleActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MoraleActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchActivityData FloroRanchActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.FloroRanchActivityData)
			{
				return null;
			}
			return (FloroRanchActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FloroRanchActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LifePointChallengeActivityData LifePointChallenge
	{
		get
		{
			if (dataCase_ != DataOneofCase.LifePointChallenge)
			{
				return null;
			}
			return (LifePointChallengeActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LifePointChallenge : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseActivityInfo TrapDefenseActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.TrapDefenseActivityInfo)
			{
				return null;
			}
			return (TrapDefenseActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TrapDefenseActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayActivityInfo FunPlayActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.FunPlayActivityInfo)
			{
				return null;
			}
			return (FunPlayActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FunPlayActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JinzhouFlyData JinzhouFlyData
	{
		get
		{
			if (dataCase_ != DataOneofCase.JinzhouFlyData)
			{
				return null;
			}
			return (JinzhouFlyData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.JinzhouFlyData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LineCrossActivityData LineCrossActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.LineCrossActivityData)
			{
				return null;
			}
			return (LineCrossActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LineCrossActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoonPhaseActivityData MoonPhaseActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MoonPhaseActivityData)
			{
				return null;
			}
			return (MoonPhaseActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MoonPhaseActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryActivityInfo HonamiStoryActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.HonamiStoryActivityInfo)
			{
				return null;
			}
			return (HonamiStoryActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.HonamiStoryActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightActivityPb PhotoFightActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.PhotoFightActivityData)
			{
				return null;
			}
			return (PhotoFightActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PhotoFightActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsActivityData SurvivorsActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SurvivorsActivityData)
			{
				return null;
			}
			return (SurvivorsActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SurvivorsActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuKujiActivityPb WuWuKujiActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.WuWuKujiActivityInfo)
			{
				return null;
			}
			return (WuWuKujiActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.WuWuKujiActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdvertisingPageData AdvertisingPageInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.AdvertisingPageInfo)
			{
				return null;
			}
			return (AdvertisingPageData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AdvertisingPageInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArtemisActivityInfo ArtemisActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.ArtemisActivityInfo)
			{
				return null;
			}
			return (ArtemisActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ArtemisActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleCoopActivityData RoleCoopActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleCoopActivityData)
			{
				return null;
			}
			return (RoleCoopActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleCoopActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorCycleIpActivityData MotorCycleIpActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MotorCycleIpActivityData)
			{
				return null;
			}
			return (MotorCycleIpActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MotorCycleIpActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleActivityInfo PhantomBattleRecordActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.PhantomBattleRecordActivityInfo)
			{
				return null;
			}
			return (PhantomBattleActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PhantomBattleRecordActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrThemeActivityPb InfrThemeActivityPb
	{
		get
		{
			if (dataCase_ != DataOneofCase.InfrThemeActivityPb)
			{
				return null;
			}
			return (InfrThemeActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.InfrThemeActivityPb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadBookActivityInfo RoadBookActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoadBookActivityInfo)
			{
				return null;
			}
			return (RoadBookActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoadBookActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGuideActivity PhantomBattleGuideActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.PhantomBattleGuideActivity)
			{
				return null;
			}
			return (PhantomBattleGuideActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PhantomBattleGuideActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingActivityData NewTowerClimbingActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewTowerClimbingActivityData)
			{
				return null;
			}
			return (NewTowerClimbingActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewTowerClimbingActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityData NewPlayerSupportActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewPlayerSupportActivityData)
			{
				return null;
			}
			return (NewPlayerSupportActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewPlayerSupportActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourActivityInfo MotorParkourActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.MotorParkourActivityInfo)
			{
				return null;
			}
			return (MotorParkourActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MotorParkourActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalActivityInfo SpringFestivalActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.SpringFestivalActivityInfo)
			{
				return null;
			}
			return (SpringFestivalActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SpringFestivalActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TotalTopUpActivityInfo TotalTopUpActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.TotalTopUpActivityInfo)
			{
				return null;
			}
			return (TotalTopUpActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TotalTopUpActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightActivityPb MotorFightActivityPb
	{
		get
		{
			if (dataCase_ != DataOneofCase.MotorFightActivityPb)
			{
				return null;
			}
			return (MotorFightActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MotorFightActivityPb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5ViewActivityData H5ViewActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.H5ViewActivityData)
			{
				return null;
			}
			return (H5ViewActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.H5ViewActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkinRewardActivityData SkinRewardActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SkinRewardActivityData)
			{
				return null;
			}
			return (SkinRewardActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SkinRewardActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EncircleActivityPb EncircleActivityPb
	{
		get
		{
			if (dataCase_ != DataOneofCase.EncircleActivityPb)
			{
				return null;
			}
			return (EncircleActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EncircleActivityPb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorDevelopActivityData MotorDevelopActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MotorDevelopActivityData)
			{
				return null;
			}
			return (MotorDevelopActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MotorDevelopActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeActivityInfo FlagChallengeActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.FlagChallengeActivityInfo)
			{
				return null;
			}
			return (FlagChallengeActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FlagChallengeActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeiXuePreheatActivityInfo FeiXuePreheatActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.FeiXuePreheatActivityInfo)
			{
				return null;
			}
			return (FeiXuePreheatActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FeiXuePreheatActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmActivityPb RhythmActivityPb
	{
		get
		{
			if (dataCase_ != DataOneofCase.RhythmActivityPb)
			{
				return null;
			}
			return (RhythmActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RhythmActivityPb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropCatchActivityInfo DropCatchActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.DropCatchActivityInfo)
			{
				return null;
			}
			return (DropCatchActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DropCatchActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TetrisActivityInfo TetrisActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.TetrisActivityInfo)
			{
				return null;
			}
			return (TetrisActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TetrisActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballActivityData PinballActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.PinballActivityData)
			{
				return null;
			}
			return (PinballActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PinballActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingActivityInfo BossPilingActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.BossPilingActivityInfo)
			{
				return null;
			}
			return (BossPilingActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BossPilingActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThemeCelebration ThemeCelebration
	{
		get
		{
			if (dataCase_ != DataOneofCase.ThemeCelebration)
			{
				return null;
			}
			return (ThemeCelebration)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ThemeCelebration : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WuWuWeekActivity WuWuWeekActivity
	{
		get
		{
			if (dataCase_ != DataOneofCase.WuWuWeekActivity)
			{
				return null;
			}
			return (WuWuWeekActivity)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.WuWuWeekActivity : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorDecalActivityData MotorDecalActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MotorDecalActivityData)
			{
				return null;
			}
			return (MotorDecalActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MotorDecalActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInActivityData LinkageCheckInActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.LinkageCheckInActivityData)
			{
				return null;
			}
			return (LinkageCheckInActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LinkageCheckInActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleGiftActivityData RoleGiftActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleGiftActivityData)
			{
				return null;
			}
			return (RoleGiftActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleGiftActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoActivityData KurotatoActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.KurotatoActivityData)
			{
				return null;
			}
			return (KurotatoActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.KurotatoActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GolemCrackActivityInfo GolemCrackActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.GolemCrackActivityInfo)
			{
				return null;
			}
			return (GolemCrackActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GolemCrackActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerActivityInfo EdgeRunnerActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.EdgeRunnerActivityInfo)
			{
				return null;
			}
			return (EdgeRunnerActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EdgeRunnerActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorActivityData OnlineMotorActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.OnlineMotorActivityData)
			{
				return null;
			}
			return (OnlineMotorActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.OnlineMotorActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RealmBetweenActivityInfo RealmBetweenActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.RealmBetweenActivityInfo)
			{
				return null;
			}
			return (RealmBetweenActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RealmBetweenActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThroughTrainSummaryActivityData ThroughTrainSummaryActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.ThroughTrainSummaryActivityData)
			{
				return null;
			}
			return (ThroughTrainSummaryActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ThroughTrainSummaryActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainActivityPb NewbieMainActivityPb
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewbieMainActivityPb)
			{
				return null;
			}
			return (NewbieMainActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewbieMainActivityPb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCourseV2ActivityPb NewbieCourseV2ActivityPb
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewbieCourseV2ActivityPb)
			{
				return null;
			}
			return (NewbieCourseV2ActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewbieCourseV2ActivityPb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieAdventureV2Pb NewbieAdventureV2Pb
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewbieAdventureV2Pb)
			{
				return null;
			}
			return (NewbieAdventureV2Pb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewbieAdventureV2Pb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportActivityV2Pb NewPlayerSupportActivityV2Pb
	{
		get
		{
			if (dataCase_ != DataOneofCase.NewPlayerSupportActivityV2Pb)
			{
				return null;
			}
			return (NewPlayerSupportActivityV2Pb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NewPlayerSupportActivityV2Pb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThroughTrainActivityData ThroughTrainActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.ThroughTrainActivityData)
			{
				return null;
			}
			return (ThroughTrainActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ThroughTrainActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueActivityData RoverRogueActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoverRogueActivityData)
			{
				return null;
			}
			return (RoverRogueActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoverRogueActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlActivityInfo DangoBrawlActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.DangoBrawlActivityInfo)
			{
				return null;
			}
			return (DangoBrawlActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DangoBrawlActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QingXiaoActivityInfo QingXiaoActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.QingXiaoActivityInfo)
			{
				return null;
			}
			return (QingXiaoActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.QingXiaoActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchThreeActivityInfo MatchThreeActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.MatchThreeActivityInfo)
			{
				return null;
			}
			return (MatchThreeActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MatchThreeActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantActivityInfo GiantActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.GiantActivityInfo)
			{
				return null;
			}
			return (GiantActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GiantActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameActivityData DiceGameActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.DiceGameActivityData)
			{
				return null;
			}
			return (DiceGameActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DiceGameActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolActivityPb SolarSchoolActivityPb
	{
		get
		{
			if (dataCase_ != DataOneofCase.SolarSchoolActivityPb)
			{
				return null;
			}
			return (SolarSchoolActivityPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SolarSchoolActivityPb : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerActivityData RoleTowerActivityData
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoleTowerActivityData)
			{
				return null;
			}
			return (RoleTowerActivityData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoleTowerActivityData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArchipelagoActivityInfo ArchipelagoActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.ArchipelagoActivityInfo)
			{
				return null;
			}
			return (ArchipelagoActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ArchipelagoActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncActivityInfo MechaSyncActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.MechaSyncActivityInfo)
			{
				return null;
			}
			return (MechaSyncActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MechaSyncActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeographActivityInfo GeographActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.GeographActivityInfo)
			{
				return null;
			}
			return (GeographActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GeographActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MainlineRewardActivityInfo MainlineRewardActivityInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.MainlineRewardActivityInfo)
			{
				return null;
			}
			return (MainlineRewardActivityInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MainlineRewardActivityInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static ActivityData Create()
	{
		return new ActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityData(ActivityData other)
		: this()
	{
		id_ = other.id_;
		type_ = other.type_;
		beginShowTime_ = other.beginShowTime_;
		endShowTime_ = other.endShowTime_;
		beginOpenTime_ = other.beginOpenTime_;
		endOpenTime_ = other.endOpenTime_;
		isUnlock_ = other.isUnlock_;
		completePreQuests_ = other.completePreQuests_.Clone();
		isFirstOpen_ = other.isFirstOpen_;
		finishConditions_ = other.finishConditions_.Clone();
		activityOpenType_ = other.activityOpenType_;
		canPreOpen_ = other.canPreOpen_;
		limitBeginTime_ = other.limitBeginTime_;
		limitEndTime_ = other.limitEndTime_;
		limitRewardBeginTime_ = other.limitRewardBeginTime_;
		limitRewardEndTime_ = other.limitRewardEndTime_;
		switch (other.DataCase)
		{
		case DataOneofCase.ParkourActivity:
			ParkourActivity = other.ParkourActivity.Clone();
			break;
		case DataOneofCase.SignActivity:
			SignActivity = other.SignActivity.Clone();
			break;
		case DataOneofCase.NewBieCourseActivity:
			NewBieCourseActivity = other.NewBieCourseActivity.Clone();
			break;
		case DataOneofCase.DoubleInstActivityReward:
			DoubleInstActivityReward = other.DoubleInstActivityReward.Clone();
			break;
		case DataOneofCase.HarvestActivity:
			HarvestActivity = other.HarvestActivity.Clone();
			break;
		case DataOneofCase.RoleTrialInfoActivity:
			RoleTrialInfoActivity = other.RoleTrialInfoActivity.Clone();
			break;
		case DataOneofCase.PhantomCollectActivity:
			PhantomCollectActivity = other.PhantomCollectActivity.Clone();
			break;
		case DataOneofCase.GatherActivityInfo:
			GatherActivityInfo = other.GatherActivityInfo.Clone();
			break;
		case DataOneofCase.DailyAdventureActivityData:
			DailyAdventureActivityData = other.DailyAdventureActivityData.Clone();
			break;
		case DataOneofCase.RoguelikeActivityData:
			RoguelikeActivityData = other.RoguelikeActivityData.Clone();
			break;
		case DataOneofCase.LongShanActivityData:
			LongShanActivityData = other.LongShanActivityData.Clone();
			break;
		case DataOneofCase.TurntableActivityData:
			TurntableActivityData = other.TurntableActivityData.Clone();
			break;
		case DataOneofCase.BossRushActivityData:
			BossRushActivityData = other.BossRushActivityData.Clone();
			break;
		case DataOneofCase.TrackMoonActivityTaskData:
			TrackMoonActivityTaskData = other.TrackMoonActivityTaskData.Clone();
			break;
		case DataOneofCase.TimePointRewardActivityData:
			TimePointRewardActivityData = other.TimePointRewardActivityData.Clone();
			break;
		case DataOneofCase.TowerDefenceActivityData:
			TowerDefenceActivityData = other.TowerDefenceActivityData.Clone();
			break;
		case DataOneofCase.CircumFluenceTaskData:
			CircumFluenceTaskData = other.CircumFluenceTaskData.Clone();
			break;
		case DataOneofCase.TraceMoonPhaseData:
			TraceMoonPhaseData = other.TraceMoonPhaseData.Clone();
			break;
		case DataOneofCase.CorniceMeetingData:
			CorniceMeetingData = other.CorniceMeetingData.Clone();
			break;
		case DataOneofCase.RiskHarvestActivityInfo:
			RiskHarvestActivityInfo = other.RiskHarvestActivityInfo.Clone();
			break;
		case DataOneofCase.BlackCoastThemeActivityData:
			BlackCoastThemeActivityData = other.BlackCoastThemeActivityData.Clone();
			break;
		case DataOneofCase.RogueWhiteCatData:
			RogueWhiteCatData = other.RogueWhiteCatData.Clone();
			break;
		case DataOneofCase.ScratchCardActivityInfo:
			ScratchCardActivityInfo = other.ScratchCardActivityInfo.Clone();
			break;
		case DataOneofCase.PreheatSignActivityInfo:
			PreheatSignActivityInfo = other.PreheatSignActivityInfo.Clone();
			break;
		case DataOneofCase.MowTowerActivityInfo:
			MowTowerActivityInfo = other.MowTowerActivityInfo.Clone();
			break;
		case DataOneofCase.FarmGoldInfo:
			FarmGoldInfo = other.FarmGoldInfo.Clone();
			break;
		case DataOneofCase.SpringSignInfo:
			SpringSignInfo = other.SpringSignInfo.Clone();
			break;
		case DataOneofCase.MapTravelActivityInfo:
			MapTravelActivityInfo = other.MapTravelActivityInfo.Clone();
			break;
		case DataOneofCase.RoleSkinTrialInfoActivity:
			RoleSkinTrialInfoActivity = other.RoleSkinTrialInfoActivity.Clone();
			break;
		case DataOneofCase.FishingActivityInfo:
			FishingActivityInfo = other.FishingActivityInfo.Clone();
			break;
		case DataOneofCase.RogueWeeklyData:
			RogueWeeklyData = other.RogueWeeklyData.Clone();
			break;
		case DataOneofCase.TeamParkourLevelActivityInfo:
			TeamParkourLevelActivityInfo = other.TeamParkourLevelActivityInfo.Clone();
			break;
		case DataOneofCase.BabelActivityInfo:
			BabelActivityInfo = other.BabelActivityInfo.Clone();
			break;
		case DataOneofCase.RacingBetsData:
			RacingBetsData = other.RacingBetsData.Clone();
			break;
		case DataOneofCase.ExploreActivityInfo:
			ExploreActivityInfo = other.ExploreActivityInfo.Clone();
			break;
		case DataOneofCase.RogueResActivityData:
			RogueResActivityData = other.RogueResActivityData.Clone();
			break;
		case DataOneofCase.AvignonActivityInfo:
			AvignonActivityInfo = other.AvignonActivityInfo.Clone();
			break;
		case DataOneofCase.AbyssInfo:
			AbyssInfo = other.AbyssInfo.Clone();
			break;
		case DataOneofCase.H5CircumFluenceData:
			H5CircumFluenceData = other.H5CircumFluenceData.Clone();
			break;
		case DataOneofCase.DangoMonopolyActivityData:
			DangoMonopolyActivityData = other.DangoMonopolyActivityData.Clone();
			break;
		case DataOneofCase.CiacconaActivityPbData:
			CiacconaActivityPbData = other.CiacconaActivityPbData.Clone();
			break;
		case DataOneofCase.ActivityLinkageData:
			ActivityLinkageData = other.ActivityLinkageData.Clone();
			break;
		case DataOneofCase.RegressData:
			RegressData = other.RegressData.Clone();
			break;
		case DataOneofCase.ConsumptiveActivityInfo:
			ConsumptiveActivityInfo = other.ConsumptiveActivityInfo.Clone();
			break;
		case DataOneofCase.PhantomBattleActivityInfo:
			PhantomBattleActivityInfo = other.PhantomBattleActivityInfo.Clone();
			break;
		case DataOneofCase.NewbieCarnivalData:
			NewbieCarnivalData = other.NewbieCarnivalData.Clone();
			break;
		case DataOneofCase.MoraleActivityData:
			MoraleActivityData = other.MoraleActivityData.Clone();
			break;
		case DataOneofCase.FloroRanchActivityData:
			FloroRanchActivityData = other.FloroRanchActivityData.Clone();
			break;
		case DataOneofCase.LifePointChallenge:
			LifePointChallenge = other.LifePointChallenge.Clone();
			break;
		case DataOneofCase.TrapDefenseActivityInfo:
			TrapDefenseActivityInfo = other.TrapDefenseActivityInfo.Clone();
			break;
		case DataOneofCase.FunPlayActivityInfo:
			FunPlayActivityInfo = other.FunPlayActivityInfo.Clone();
			break;
		case DataOneofCase.JinzhouFlyData:
			JinzhouFlyData = other.JinzhouFlyData.Clone();
			break;
		case DataOneofCase.LineCrossActivityData:
			LineCrossActivityData = other.LineCrossActivityData.Clone();
			break;
		case DataOneofCase.MoonPhaseActivityData:
			MoonPhaseActivityData = other.MoonPhaseActivityData.Clone();
			break;
		case DataOneofCase.HonamiStoryActivityInfo:
			HonamiStoryActivityInfo = other.HonamiStoryActivityInfo.Clone();
			break;
		case DataOneofCase.PhotoFightActivityData:
			PhotoFightActivityData = other.PhotoFightActivityData.Clone();
			break;
		case DataOneofCase.SurvivorsActivityData:
			SurvivorsActivityData = other.SurvivorsActivityData.Clone();
			break;
		case DataOneofCase.WuWuKujiActivityInfo:
			WuWuKujiActivityInfo = other.WuWuKujiActivityInfo.Clone();
			break;
		case DataOneofCase.AdvertisingPageInfo:
			AdvertisingPageInfo = other.AdvertisingPageInfo.Clone();
			break;
		case DataOneofCase.ArtemisActivityInfo:
			ArtemisActivityInfo = other.ArtemisActivityInfo.Clone();
			break;
		case DataOneofCase.RoleCoopActivityData:
			RoleCoopActivityData = other.RoleCoopActivityData.Clone();
			break;
		case DataOneofCase.MotorCycleIpActivityData:
			MotorCycleIpActivityData = other.MotorCycleIpActivityData.Clone();
			break;
		case DataOneofCase.PhantomBattleRecordActivityInfo:
			PhantomBattleRecordActivityInfo = other.PhantomBattleRecordActivityInfo.Clone();
			break;
		case DataOneofCase.InfrThemeActivityPb:
			InfrThemeActivityPb = other.InfrThemeActivityPb.Clone();
			break;
		case DataOneofCase.RoadBookActivityInfo:
			RoadBookActivityInfo = other.RoadBookActivityInfo.Clone();
			break;
		case DataOneofCase.PhantomBattleGuideActivity:
			PhantomBattleGuideActivity = other.PhantomBattleGuideActivity.Clone();
			break;
		case DataOneofCase.NewTowerClimbingActivityData:
			NewTowerClimbingActivityData = other.NewTowerClimbingActivityData.Clone();
			break;
		case DataOneofCase.NewPlayerSupportActivityData:
			NewPlayerSupportActivityData = other.NewPlayerSupportActivityData.Clone();
			break;
		case DataOneofCase.MotorParkourActivityInfo:
			MotorParkourActivityInfo = other.MotorParkourActivityInfo.Clone();
			break;
		case DataOneofCase.SpringFestivalActivityInfo:
			SpringFestivalActivityInfo = other.SpringFestivalActivityInfo.Clone();
			break;
		case DataOneofCase.TotalTopUpActivityInfo:
			TotalTopUpActivityInfo = other.TotalTopUpActivityInfo.Clone();
			break;
		case DataOneofCase.MotorFightActivityPb:
			MotorFightActivityPb = other.MotorFightActivityPb.Clone();
			break;
		case DataOneofCase.H5ViewActivityData:
			H5ViewActivityData = other.H5ViewActivityData.Clone();
			break;
		case DataOneofCase.SkinRewardActivityData:
			SkinRewardActivityData = other.SkinRewardActivityData.Clone();
			break;
		case DataOneofCase.EncircleActivityPb:
			EncircleActivityPb = other.EncircleActivityPb.Clone();
			break;
		case DataOneofCase.MotorDevelopActivityData:
			MotorDevelopActivityData = other.MotorDevelopActivityData.Clone();
			break;
		case DataOneofCase.FlagChallengeActivityInfo:
			FlagChallengeActivityInfo = other.FlagChallengeActivityInfo.Clone();
			break;
		case DataOneofCase.FeiXuePreheatActivityInfo:
			FeiXuePreheatActivityInfo = other.FeiXuePreheatActivityInfo.Clone();
			break;
		case DataOneofCase.RhythmActivityPb:
			RhythmActivityPb = other.RhythmActivityPb.Clone();
			break;
		case DataOneofCase.DropCatchActivityInfo:
			DropCatchActivityInfo = other.DropCatchActivityInfo.Clone();
			break;
		case DataOneofCase.TetrisActivityInfo:
			TetrisActivityInfo = other.TetrisActivityInfo.Clone();
			break;
		case DataOneofCase.PinballActivityData:
			PinballActivityData = other.PinballActivityData.Clone();
			break;
		case DataOneofCase.BossPilingActivityInfo:
			BossPilingActivityInfo = other.BossPilingActivityInfo.Clone();
			break;
		case DataOneofCase.ThemeCelebration:
			ThemeCelebration = other.ThemeCelebration.Clone();
			break;
		case DataOneofCase.WuWuWeekActivity:
			WuWuWeekActivity = other.WuWuWeekActivity.Clone();
			break;
		case DataOneofCase.MotorDecalActivityData:
			MotorDecalActivityData = other.MotorDecalActivityData.Clone();
			break;
		case DataOneofCase.LinkageCheckInActivityData:
			LinkageCheckInActivityData = other.LinkageCheckInActivityData.Clone();
			break;
		case DataOneofCase.RoleGiftActivityData:
			RoleGiftActivityData = other.RoleGiftActivityData.Clone();
			break;
		case DataOneofCase.KurotatoActivityData:
			KurotatoActivityData = other.KurotatoActivityData.Clone();
			break;
		case DataOneofCase.GolemCrackActivityInfo:
			GolemCrackActivityInfo = other.GolemCrackActivityInfo.Clone();
			break;
		case DataOneofCase.EdgeRunnerActivityInfo:
			EdgeRunnerActivityInfo = other.EdgeRunnerActivityInfo.Clone();
			break;
		case DataOneofCase.OnlineMotorActivityData:
			OnlineMotorActivityData = other.OnlineMotorActivityData.Clone();
			break;
		case DataOneofCase.RealmBetweenActivityInfo:
			RealmBetweenActivityInfo = other.RealmBetweenActivityInfo.Clone();
			break;
		case DataOneofCase.ThroughTrainSummaryActivityData:
			ThroughTrainSummaryActivityData = other.ThroughTrainSummaryActivityData.Clone();
			break;
		case DataOneofCase.NewbieMainActivityPb:
			NewbieMainActivityPb = other.NewbieMainActivityPb.Clone();
			break;
		case DataOneofCase.NewbieCourseV2ActivityPb:
			NewbieCourseV2ActivityPb = other.NewbieCourseV2ActivityPb.Clone();
			break;
		case DataOneofCase.NewbieAdventureV2Pb:
			NewbieAdventureV2Pb = other.NewbieAdventureV2Pb.Clone();
			break;
		case DataOneofCase.NewPlayerSupportActivityV2Pb:
			NewPlayerSupportActivityV2Pb = other.NewPlayerSupportActivityV2Pb.Clone();
			break;
		case DataOneofCase.ThroughTrainActivityData:
			ThroughTrainActivityData = other.ThroughTrainActivityData.Clone();
			break;
		case DataOneofCase.RoverRogueActivityData:
			RoverRogueActivityData = other.RoverRogueActivityData.Clone();
			break;
		case DataOneofCase.DangoBrawlActivityInfo:
			DangoBrawlActivityInfo = other.DangoBrawlActivityInfo.Clone();
			break;
		case DataOneofCase.QingXiaoActivityInfo:
			QingXiaoActivityInfo = other.QingXiaoActivityInfo.Clone();
			break;
		case DataOneofCase.MatchThreeActivityInfo:
			MatchThreeActivityInfo = other.MatchThreeActivityInfo.Clone();
			break;
		case DataOneofCase.GiantActivityInfo:
			GiantActivityInfo = other.GiantActivityInfo.Clone();
			break;
		case DataOneofCase.DiceGameActivityData:
			DiceGameActivityData = other.DiceGameActivityData.Clone();
			break;
		case DataOneofCase.SolarSchoolActivityPb:
			SolarSchoolActivityPb = other.SolarSchoolActivityPb.Clone();
			break;
		case DataOneofCase.RoleTowerActivityData:
			RoleTowerActivityData = other.RoleTowerActivityData.Clone();
			break;
		case DataOneofCase.ArchipelagoActivityInfo:
			ArchipelagoActivityInfo = other.ArchipelagoActivityInfo.Clone();
			break;
		case DataOneofCase.MechaSyncActivityInfo:
			MechaSyncActivityInfo = other.MechaSyncActivityInfo.Clone();
			break;
		case DataOneofCase.GeographActivityInfo:
			GeographActivityInfo = other.GeographActivityInfo.Clone();
			break;
		case DataOneofCase.MainlineRewardActivityInfo:
			MainlineRewardActivityInfo = other.MainlineRewardActivityInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityData Clone()
	{
		return new ActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (BeginShowTime != other.BeginShowTime)
		{
			return false;
		}
		if (EndShowTime != other.EndShowTime)
		{
			return false;
		}
		if (BeginOpenTime != other.BeginOpenTime)
		{
			return false;
		}
		if (EndOpenTime != other.EndOpenTime)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (!completePreQuests_.Equals(other.completePreQuests_))
		{
			return false;
		}
		if (IsFirstOpen != other.IsFirstOpen)
		{
			return false;
		}
		if (!finishConditions_.Equals(other.finishConditions_))
		{
			return false;
		}
		if (ActivityOpenType != other.ActivityOpenType)
		{
			return false;
		}
		if (CanPreOpen != other.CanPreOpen)
		{
			return false;
		}
		if (LimitBeginTime != other.LimitBeginTime)
		{
			return false;
		}
		if (LimitEndTime != other.LimitEndTime)
		{
			return false;
		}
		if (LimitRewardBeginTime != other.LimitRewardBeginTime)
		{
			return false;
		}
		if (LimitRewardEndTime != other.LimitRewardEndTime)
		{
			return false;
		}
		if (!object.Equals(ParkourActivity, other.ParkourActivity))
		{
			return false;
		}
		if (!object.Equals(SignActivity, other.SignActivity))
		{
			return false;
		}
		if (!object.Equals(NewBieCourseActivity, other.NewBieCourseActivity))
		{
			return false;
		}
		if (!object.Equals(DoubleInstActivityReward, other.DoubleInstActivityReward))
		{
			return false;
		}
		if (!object.Equals(HarvestActivity, other.HarvestActivity))
		{
			return false;
		}
		if (!object.Equals(RoleTrialInfoActivity, other.RoleTrialInfoActivity))
		{
			return false;
		}
		if (!object.Equals(PhantomCollectActivity, other.PhantomCollectActivity))
		{
			return false;
		}
		if (!object.Equals(GatherActivityInfo, other.GatherActivityInfo))
		{
			return false;
		}
		if (!object.Equals(DailyAdventureActivityData, other.DailyAdventureActivityData))
		{
			return false;
		}
		if (!object.Equals(RoguelikeActivityData, other.RoguelikeActivityData))
		{
			return false;
		}
		if (!object.Equals(LongShanActivityData, other.LongShanActivityData))
		{
			return false;
		}
		if (!object.Equals(TurntableActivityData, other.TurntableActivityData))
		{
			return false;
		}
		if (!object.Equals(BossRushActivityData, other.BossRushActivityData))
		{
			return false;
		}
		if (!object.Equals(TrackMoonActivityTaskData, other.TrackMoonActivityTaskData))
		{
			return false;
		}
		if (!object.Equals(TimePointRewardActivityData, other.TimePointRewardActivityData))
		{
			return false;
		}
		if (!object.Equals(TowerDefenceActivityData, other.TowerDefenceActivityData))
		{
			return false;
		}
		if (!object.Equals(CircumFluenceTaskData, other.CircumFluenceTaskData))
		{
			return false;
		}
		if (!object.Equals(TraceMoonPhaseData, other.TraceMoonPhaseData))
		{
			return false;
		}
		if (!object.Equals(CorniceMeetingData, other.CorniceMeetingData))
		{
			return false;
		}
		if (!object.Equals(RiskHarvestActivityInfo, other.RiskHarvestActivityInfo))
		{
			return false;
		}
		if (!object.Equals(BlackCoastThemeActivityData, other.BlackCoastThemeActivityData))
		{
			return false;
		}
		if (!object.Equals(RogueWhiteCatData, other.RogueWhiteCatData))
		{
			return false;
		}
		if (!object.Equals(ScratchCardActivityInfo, other.ScratchCardActivityInfo))
		{
			return false;
		}
		if (!object.Equals(PreheatSignActivityInfo, other.PreheatSignActivityInfo))
		{
			return false;
		}
		if (!object.Equals(MowTowerActivityInfo, other.MowTowerActivityInfo))
		{
			return false;
		}
		if (!object.Equals(FarmGoldInfo, other.FarmGoldInfo))
		{
			return false;
		}
		if (!object.Equals(SpringSignInfo, other.SpringSignInfo))
		{
			return false;
		}
		if (!object.Equals(MapTravelActivityInfo, other.MapTravelActivityInfo))
		{
			return false;
		}
		if (!object.Equals(RoleSkinTrialInfoActivity, other.RoleSkinTrialInfoActivity))
		{
			return false;
		}
		if (!object.Equals(FishingActivityInfo, other.FishingActivityInfo))
		{
			return false;
		}
		if (!object.Equals(RogueWeeklyData, other.RogueWeeklyData))
		{
			return false;
		}
		if (!object.Equals(TeamParkourLevelActivityInfo, other.TeamParkourLevelActivityInfo))
		{
			return false;
		}
		if (!object.Equals(BabelActivityInfo, other.BabelActivityInfo))
		{
			return false;
		}
		if (!object.Equals(RacingBetsData, other.RacingBetsData))
		{
			return false;
		}
		if (!object.Equals(ExploreActivityInfo, other.ExploreActivityInfo))
		{
			return false;
		}
		if (!object.Equals(RogueResActivityData, other.RogueResActivityData))
		{
			return false;
		}
		if (!object.Equals(AvignonActivityInfo, other.AvignonActivityInfo))
		{
			return false;
		}
		if (!object.Equals(AbyssInfo, other.AbyssInfo))
		{
			return false;
		}
		if (!object.Equals(H5CircumFluenceData, other.H5CircumFluenceData))
		{
			return false;
		}
		if (!object.Equals(DangoMonopolyActivityData, other.DangoMonopolyActivityData))
		{
			return false;
		}
		if (!object.Equals(CiacconaActivityPbData, other.CiacconaActivityPbData))
		{
			return false;
		}
		if (!object.Equals(ActivityLinkageData, other.ActivityLinkageData))
		{
			return false;
		}
		if (!object.Equals(RegressData, other.RegressData))
		{
			return false;
		}
		if (!object.Equals(ConsumptiveActivityInfo, other.ConsumptiveActivityInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleActivityInfo, other.PhantomBattleActivityInfo))
		{
			return false;
		}
		if (!object.Equals(NewbieCarnivalData, other.NewbieCarnivalData))
		{
			return false;
		}
		if (!object.Equals(MoraleActivityData, other.MoraleActivityData))
		{
			return false;
		}
		if (!object.Equals(FloroRanchActivityData, other.FloroRanchActivityData))
		{
			return false;
		}
		if (!object.Equals(LifePointChallenge, other.LifePointChallenge))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseActivityInfo, other.TrapDefenseActivityInfo))
		{
			return false;
		}
		if (!object.Equals(FunPlayActivityInfo, other.FunPlayActivityInfo))
		{
			return false;
		}
		if (!object.Equals(JinzhouFlyData, other.JinzhouFlyData))
		{
			return false;
		}
		if (!object.Equals(LineCrossActivityData, other.LineCrossActivityData))
		{
			return false;
		}
		if (!object.Equals(MoonPhaseActivityData, other.MoonPhaseActivityData))
		{
			return false;
		}
		if (!object.Equals(HonamiStoryActivityInfo, other.HonamiStoryActivityInfo))
		{
			return false;
		}
		if (!object.Equals(PhotoFightActivityData, other.PhotoFightActivityData))
		{
			return false;
		}
		if (!object.Equals(SurvivorsActivityData, other.SurvivorsActivityData))
		{
			return false;
		}
		if (!object.Equals(WuWuKujiActivityInfo, other.WuWuKujiActivityInfo))
		{
			return false;
		}
		if (!object.Equals(AdvertisingPageInfo, other.AdvertisingPageInfo))
		{
			return false;
		}
		if (!object.Equals(ArtemisActivityInfo, other.ArtemisActivityInfo))
		{
			return false;
		}
		if (!object.Equals(RoleCoopActivityData, other.RoleCoopActivityData))
		{
			return false;
		}
		if (!object.Equals(MotorCycleIpActivityData, other.MotorCycleIpActivityData))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleRecordActivityInfo, other.PhantomBattleRecordActivityInfo))
		{
			return false;
		}
		if (!object.Equals(InfrThemeActivityPb, other.InfrThemeActivityPb))
		{
			return false;
		}
		if (!object.Equals(RoadBookActivityInfo, other.RoadBookActivityInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleGuideActivity, other.PhantomBattleGuideActivity))
		{
			return false;
		}
		if (!object.Equals(NewTowerClimbingActivityData, other.NewTowerClimbingActivityData))
		{
			return false;
		}
		if (!object.Equals(NewPlayerSupportActivityData, other.NewPlayerSupportActivityData))
		{
			return false;
		}
		if (!object.Equals(MotorParkourActivityInfo, other.MotorParkourActivityInfo))
		{
			return false;
		}
		if (!object.Equals(SpringFestivalActivityInfo, other.SpringFestivalActivityInfo))
		{
			return false;
		}
		if (!object.Equals(TotalTopUpActivityInfo, other.TotalTopUpActivityInfo))
		{
			return false;
		}
		if (!object.Equals(MotorFightActivityPb, other.MotorFightActivityPb))
		{
			return false;
		}
		if (!object.Equals(H5ViewActivityData, other.H5ViewActivityData))
		{
			return false;
		}
		if (!object.Equals(SkinRewardActivityData, other.SkinRewardActivityData))
		{
			return false;
		}
		if (!object.Equals(EncircleActivityPb, other.EncircleActivityPb))
		{
			return false;
		}
		if (!object.Equals(MotorDevelopActivityData, other.MotorDevelopActivityData))
		{
			return false;
		}
		if (!object.Equals(FlagChallengeActivityInfo, other.FlagChallengeActivityInfo))
		{
			return false;
		}
		if (!object.Equals(FeiXuePreheatActivityInfo, other.FeiXuePreheatActivityInfo))
		{
			return false;
		}
		if (!object.Equals(RhythmActivityPb, other.RhythmActivityPb))
		{
			return false;
		}
		if (!object.Equals(DropCatchActivityInfo, other.DropCatchActivityInfo))
		{
			return false;
		}
		if (!object.Equals(TetrisActivityInfo, other.TetrisActivityInfo))
		{
			return false;
		}
		if (!object.Equals(PinballActivityData, other.PinballActivityData))
		{
			return false;
		}
		if (!object.Equals(BossPilingActivityInfo, other.BossPilingActivityInfo))
		{
			return false;
		}
		if (!object.Equals(ThemeCelebration, other.ThemeCelebration))
		{
			return false;
		}
		if (!object.Equals(WuWuWeekActivity, other.WuWuWeekActivity))
		{
			return false;
		}
		if (!object.Equals(MotorDecalActivityData, other.MotorDecalActivityData))
		{
			return false;
		}
		if (!object.Equals(LinkageCheckInActivityData, other.LinkageCheckInActivityData))
		{
			return false;
		}
		if (!object.Equals(RoleGiftActivityData, other.RoleGiftActivityData))
		{
			return false;
		}
		if (!object.Equals(KurotatoActivityData, other.KurotatoActivityData))
		{
			return false;
		}
		if (!object.Equals(GolemCrackActivityInfo, other.GolemCrackActivityInfo))
		{
			return false;
		}
		if (!object.Equals(EdgeRunnerActivityInfo, other.EdgeRunnerActivityInfo))
		{
			return false;
		}
		if (!object.Equals(OnlineMotorActivityData, other.OnlineMotorActivityData))
		{
			return false;
		}
		if (!object.Equals(RealmBetweenActivityInfo, other.RealmBetweenActivityInfo))
		{
			return false;
		}
		if (!object.Equals(ThroughTrainSummaryActivityData, other.ThroughTrainSummaryActivityData))
		{
			return false;
		}
		if (!object.Equals(NewbieMainActivityPb, other.NewbieMainActivityPb))
		{
			return false;
		}
		if (!object.Equals(NewbieCourseV2ActivityPb, other.NewbieCourseV2ActivityPb))
		{
			return false;
		}
		if (!object.Equals(NewbieAdventureV2Pb, other.NewbieAdventureV2Pb))
		{
			return false;
		}
		if (!object.Equals(NewPlayerSupportActivityV2Pb, other.NewPlayerSupportActivityV2Pb))
		{
			return false;
		}
		if (!object.Equals(ThroughTrainActivityData, other.ThroughTrainActivityData))
		{
			return false;
		}
		if (!object.Equals(RoverRogueActivityData, other.RoverRogueActivityData))
		{
			return false;
		}
		if (!object.Equals(DangoBrawlActivityInfo, other.DangoBrawlActivityInfo))
		{
			return false;
		}
		if (!object.Equals(QingXiaoActivityInfo, other.QingXiaoActivityInfo))
		{
			return false;
		}
		if (!object.Equals(MatchThreeActivityInfo, other.MatchThreeActivityInfo))
		{
			return false;
		}
		if (!object.Equals(GiantActivityInfo, other.GiantActivityInfo))
		{
			return false;
		}
		if (!object.Equals(DiceGameActivityData, other.DiceGameActivityData))
		{
			return false;
		}
		if (!object.Equals(SolarSchoolActivityPb, other.SolarSchoolActivityPb))
		{
			return false;
		}
		if (!object.Equals(RoleTowerActivityData, other.RoleTowerActivityData))
		{
			return false;
		}
		if (!object.Equals(ArchipelagoActivityInfo, other.ArchipelagoActivityInfo))
		{
			return false;
		}
		if (!object.Equals(MechaSyncActivityInfo, other.MechaSyncActivityInfo))
		{
			return false;
		}
		if (!object.Equals(GeographActivityInfo, other.GeographActivityInfo))
		{
			return false;
		}
		if (!object.Equals(MainlineRewardActivityInfo, other.MainlineRewardActivityInfo))
		{
			return false;
		}
		if (DataCase != other.DataCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Type != ActivityType.Parkour)
		{
			num ^= Type.GetHashCode();
		}
		if (BeginShowTime != 0L)
		{
			num ^= BeginShowTime.GetHashCode();
		}
		if (EndShowTime != 0L)
		{
			num ^= EndShowTime.GetHashCode();
		}
		if (BeginOpenTime != 0L)
		{
			num ^= BeginOpenTime.GetHashCode();
		}
		if (EndOpenTime != 0L)
		{
			num ^= EndOpenTime.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		num ^= ((object)completePreQuests_).GetHashCode();
		if (IsFirstOpen)
		{
			num ^= IsFirstOpen.GetHashCode();
		}
		num ^= ((object)finishConditions_).GetHashCode();
		if (ActivityOpenType != ActivityOpenType.TimeLimited)
		{
			num ^= ActivityOpenType.GetHashCode();
		}
		if (CanPreOpen)
		{
			num ^= CanPreOpen.GetHashCode();
		}
		if (LimitBeginTime != 0L)
		{
			num ^= LimitBeginTime.GetHashCode();
		}
		if (LimitEndTime != 0L)
		{
			num ^= LimitEndTime.GetHashCode();
		}
		if (LimitRewardBeginTime != 0L)
		{
			num ^= LimitRewardBeginTime.GetHashCode();
		}
		if (LimitRewardEndTime != 0L)
		{
			num ^= LimitRewardEndTime.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ParkourActivity)
		{
			num ^= ParkourActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SignActivity)
		{
			num ^= SignActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewBieCourseActivity)
		{
			num ^= NewBieCourseActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DoubleInstActivityReward)
		{
			num ^= DoubleInstActivityReward.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.HarvestActivity)
		{
			num ^= HarvestActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleTrialInfoActivity)
		{
			num ^= RoleTrialInfoActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PhantomCollectActivity)
		{
			num ^= PhantomCollectActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GatherActivityInfo)
		{
			num ^= GatherActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DailyAdventureActivityData)
		{
			num ^= DailyAdventureActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoguelikeActivityData)
		{
			num ^= RoguelikeActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LongShanActivityData)
		{
			num ^= LongShanActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TurntableActivityData)
		{
			num ^= TurntableActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BossRushActivityData)
		{
			num ^= BossRushActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TrackMoonActivityTaskData)
		{
			num ^= TrackMoonActivityTaskData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TimePointRewardActivityData)
		{
			num ^= TimePointRewardActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TowerDefenceActivityData)
		{
			num ^= TowerDefenceActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CircumFluenceTaskData)
		{
			num ^= CircumFluenceTaskData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TraceMoonPhaseData)
		{
			num ^= TraceMoonPhaseData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CorniceMeetingData)
		{
			num ^= CorniceMeetingData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RiskHarvestActivityInfo)
		{
			num ^= RiskHarvestActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BlackCoastThemeActivityData)
		{
			num ^= BlackCoastThemeActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueWhiteCatData)
		{
			num ^= RogueWhiteCatData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ScratchCardActivityInfo)
		{
			num ^= ScratchCardActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PreheatSignActivityInfo)
		{
			num ^= PreheatSignActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MowTowerActivityInfo)
		{
			num ^= MowTowerActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FarmGoldInfo)
		{
			num ^= FarmGoldInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SpringSignInfo)
		{
			num ^= SpringSignInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MapTravelActivityInfo)
		{
			num ^= MapTravelActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleSkinTrialInfoActivity)
		{
			num ^= RoleSkinTrialInfoActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FishingActivityInfo)
		{
			num ^= FishingActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyData)
		{
			num ^= RogueWeeklyData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TeamParkourLevelActivityInfo)
		{
			num ^= TeamParkourLevelActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BabelActivityInfo)
		{
			num ^= BabelActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RacingBetsData)
		{
			num ^= RacingBetsData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ExploreActivityInfo)
		{
			num ^= ExploreActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RogueResActivityData)
		{
			num ^= RogueResActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.AvignonActivityInfo)
		{
			num ^= AvignonActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.AbyssInfo)
		{
			num ^= AbyssInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.H5CircumFluenceData)
		{
			num ^= H5CircumFluenceData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DangoMonopolyActivityData)
		{
			num ^= DangoMonopolyActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CiacconaActivityPbData)
		{
			num ^= CiacconaActivityPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ActivityLinkageData)
		{
			num ^= ActivityLinkageData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RegressData)
		{
			num ^= RegressData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ConsumptiveActivityInfo)
		{
			num ^= ConsumptiveActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PhantomBattleActivityInfo)
		{
			num ^= PhantomBattleActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewbieCarnivalData)
		{
			num ^= NewbieCarnivalData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MoraleActivityData)
		{
			num ^= MoraleActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FloroRanchActivityData)
		{
			num ^= FloroRanchActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LifePointChallenge)
		{
			num ^= LifePointChallenge.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TrapDefenseActivityInfo)
		{
			num ^= TrapDefenseActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FunPlayActivityInfo)
		{
			num ^= FunPlayActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.JinzhouFlyData)
		{
			num ^= JinzhouFlyData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LineCrossActivityData)
		{
			num ^= LineCrossActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MoonPhaseActivityData)
		{
			num ^= MoonPhaseActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.HonamiStoryActivityInfo)
		{
			num ^= HonamiStoryActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PhotoFightActivityData)
		{
			num ^= PhotoFightActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SurvivorsActivityData)
		{
			num ^= SurvivorsActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.WuWuKujiActivityInfo)
		{
			num ^= WuWuKujiActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.AdvertisingPageInfo)
		{
			num ^= AdvertisingPageInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ArtemisActivityInfo)
		{
			num ^= ArtemisActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleCoopActivityData)
		{
			num ^= RoleCoopActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MotorCycleIpActivityData)
		{
			num ^= MotorCycleIpActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PhantomBattleRecordActivityInfo)
		{
			num ^= PhantomBattleRecordActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.InfrThemeActivityPb)
		{
			num ^= InfrThemeActivityPb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoadBookActivityInfo)
		{
			num ^= RoadBookActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PhantomBattleGuideActivity)
		{
			num ^= PhantomBattleGuideActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewTowerClimbingActivityData)
		{
			num ^= NewTowerClimbingActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewPlayerSupportActivityData)
		{
			num ^= NewPlayerSupportActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MotorParkourActivityInfo)
		{
			num ^= MotorParkourActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SpringFestivalActivityInfo)
		{
			num ^= SpringFestivalActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TotalTopUpActivityInfo)
		{
			num ^= TotalTopUpActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MotorFightActivityPb)
		{
			num ^= MotorFightActivityPb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.H5ViewActivityData)
		{
			num ^= H5ViewActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SkinRewardActivityData)
		{
			num ^= SkinRewardActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EncircleActivityPb)
		{
			num ^= EncircleActivityPb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MotorDevelopActivityData)
		{
			num ^= MotorDevelopActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FlagChallengeActivityInfo)
		{
			num ^= FlagChallengeActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FeiXuePreheatActivityInfo)
		{
			num ^= FeiXuePreheatActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RhythmActivityPb)
		{
			num ^= RhythmActivityPb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DropCatchActivityInfo)
		{
			num ^= DropCatchActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TetrisActivityInfo)
		{
			num ^= TetrisActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PinballActivityData)
		{
			num ^= PinballActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BossPilingActivityInfo)
		{
			num ^= BossPilingActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ThemeCelebration)
		{
			num ^= ThemeCelebration.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.WuWuWeekActivity)
		{
			num ^= WuWuWeekActivity.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MotorDecalActivityData)
		{
			num ^= MotorDecalActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LinkageCheckInActivityData)
		{
			num ^= LinkageCheckInActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleGiftActivityData)
		{
			num ^= RoleGiftActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.KurotatoActivityData)
		{
			num ^= KurotatoActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GolemCrackActivityInfo)
		{
			num ^= GolemCrackActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EdgeRunnerActivityInfo)
		{
			num ^= EdgeRunnerActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.OnlineMotorActivityData)
		{
			num ^= OnlineMotorActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RealmBetweenActivityInfo)
		{
			num ^= RealmBetweenActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ThroughTrainSummaryActivityData)
		{
			num ^= ThroughTrainSummaryActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewbieMainActivityPb)
		{
			num ^= NewbieMainActivityPb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewbieCourseV2ActivityPb)
		{
			num ^= NewbieCourseV2ActivityPb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewbieAdventureV2Pb)
		{
			num ^= NewbieAdventureV2Pb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NewPlayerSupportActivityV2Pb)
		{
			num ^= NewPlayerSupportActivityV2Pb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ThroughTrainActivityData)
		{
			num ^= ThroughTrainActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoverRogueActivityData)
		{
			num ^= RoverRogueActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DangoBrawlActivityInfo)
		{
			num ^= DangoBrawlActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.QingXiaoActivityInfo)
		{
			num ^= QingXiaoActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MatchThreeActivityInfo)
		{
			num ^= MatchThreeActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GiantActivityInfo)
		{
			num ^= GiantActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DiceGameActivityData)
		{
			num ^= DiceGameActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SolarSchoolActivityPb)
		{
			num ^= SolarSchoolActivityPb.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoleTowerActivityData)
		{
			num ^= RoleTowerActivityData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ArchipelagoActivityInfo)
		{
			num ^= ArchipelagoActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MechaSyncActivityInfo)
		{
			num ^= MechaSyncActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GeographActivityInfo)
		{
			num ^= GeographActivityInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MainlineRewardActivityInfo)
		{
			num ^= MainlineRewardActivityInfo.GetHashCode();
		}
		num ^= (int)dataCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Type != ActivityType.Parkour)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (BeginShowTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(BeginShowTime);
		}
		if (EndShowTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(EndShowTime);
		}
		if (BeginOpenTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EndOpenTime);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsUnlock);
		}
		completePreQuests_.WriteTo(ref output, _repeated_completePreQuests_codec);
		if (IsFirstOpen)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsFirstOpen);
		}
		if (dataCase_ == DataOneofCase.ParkourActivity)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)ParkourActivity);
		}
		if (dataCase_ == DataOneofCase.SignActivity)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SignActivity);
		}
		if (dataCase_ == DataOneofCase.NewBieCourseActivity)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)NewBieCourseActivity);
		}
		if (dataCase_ == DataOneofCase.DoubleInstActivityReward)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)DoubleInstActivityReward);
		}
		if (dataCase_ == DataOneofCase.HarvestActivity)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)HarvestActivity);
		}
		if (dataCase_ == DataOneofCase.RoleTrialInfoActivity)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)RoleTrialInfoActivity);
		}
		if (dataCase_ == DataOneofCase.PhantomCollectActivity)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)PhantomCollectActivity);
		}
		if (dataCase_ == DataOneofCase.GatherActivityInfo)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)GatherActivityInfo);
		}
		if (dataCase_ == DataOneofCase.DailyAdventureActivityData)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)DailyAdventureActivityData);
		}
		if (dataCase_ == DataOneofCase.RoguelikeActivityData)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)RoguelikeActivityData);
		}
		if (dataCase_ == DataOneofCase.LongShanActivityData)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)LongShanActivityData);
		}
		if (dataCase_ == DataOneofCase.TurntableActivityData)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)TurntableActivityData);
		}
		if (dataCase_ == DataOneofCase.BossRushActivityData)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)BossRushActivityData);
		}
		if (dataCase_ == DataOneofCase.TrackMoonActivityTaskData)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)TrackMoonActivityTaskData);
		}
		if (dataCase_ == DataOneofCase.TimePointRewardActivityData)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)TimePointRewardActivityData);
		}
		if (dataCase_ == DataOneofCase.TowerDefenceActivityData)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)TowerDefenceActivityData);
		}
		if (dataCase_ == DataOneofCase.CircumFluenceTaskData)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)CircumFluenceTaskData);
		}
		if (dataCase_ == DataOneofCase.TraceMoonPhaseData)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)TraceMoonPhaseData);
		}
		if (dataCase_ == DataOneofCase.CorniceMeetingData)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)CorniceMeetingData);
		}
		if (dataCase_ == DataOneofCase.RiskHarvestActivityInfo)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)RiskHarvestActivityInfo);
		}
		finishConditions_.WriteTo(ref output, _repeated_finishConditions_codec);
		if (dataCase_ == DataOneofCase.BlackCoastThemeActivityData)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)BlackCoastThemeActivityData);
		}
		if (dataCase_ == DataOneofCase.RogueWhiteCatData)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)RogueWhiteCatData);
		}
		if (ActivityOpenType != ActivityOpenType.TimeLimited)
		{
			output.WriteRawTag((byte)136, (byte)2);
			output.WriteEnum((int)ActivityOpenType);
		}
		if (dataCase_ == DataOneofCase.ScratchCardActivityInfo)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)ScratchCardActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PreheatSignActivityInfo)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)PreheatSignActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MowTowerActivityInfo)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)MowTowerActivityInfo);
		}
		if (dataCase_ == DataOneofCase.FarmGoldInfo)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)FarmGoldInfo);
		}
		if (dataCase_ == DataOneofCase.SpringSignInfo)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)SpringSignInfo);
		}
		if (dataCase_ == DataOneofCase.MapTravelActivityInfo)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)MapTravelActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RoleSkinTrialInfoActivity)
		{
			output.WriteRawTag((byte)194, (byte)2);
			output.WriteMessage((IMessage)(object)RoleSkinTrialInfoActivity);
		}
		if (dataCase_ == DataOneofCase.FishingActivityInfo)
		{
			output.WriteRawTag((byte)202, (byte)2);
			output.WriteMessage((IMessage)(object)FishingActivityInfo);
		}
		if (CanPreOpen)
		{
			output.WriteRawTag((byte)208, (byte)2);
			output.WriteBool(CanPreOpen);
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyData)
		{
			output.WriteRawTag((byte)218, (byte)2);
			output.WriteMessage((IMessage)(object)RogueWeeklyData);
		}
		if (dataCase_ == DataOneofCase.TeamParkourLevelActivityInfo)
		{
			output.WriteRawTag((byte)226, (byte)2);
			output.WriteMessage((IMessage)(object)TeamParkourLevelActivityInfo);
		}
		if (dataCase_ == DataOneofCase.BabelActivityInfo)
		{
			output.WriteRawTag((byte)234, (byte)2);
			output.WriteMessage((IMessage)(object)BabelActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RacingBetsData)
		{
			output.WriteRawTag((byte)242, (byte)2);
			output.WriteMessage((IMessage)(object)RacingBetsData);
		}
		if (dataCase_ == DataOneofCase.ExploreActivityInfo)
		{
			output.WriteRawTag((byte)250, (byte)2);
			output.WriteMessage((IMessage)(object)ExploreActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RogueResActivityData)
		{
			output.WriteRawTag((byte)130, (byte)3);
			output.WriteMessage((IMessage)(object)RogueResActivityData);
		}
		if (dataCase_ == DataOneofCase.AvignonActivityInfo)
		{
			output.WriteRawTag((byte)138, (byte)3);
			output.WriteMessage((IMessage)(object)AvignonActivityInfo);
		}
		if (dataCase_ == DataOneofCase.AbyssInfo)
		{
			output.WriteRawTag((byte)146, (byte)3);
			output.WriteMessage((IMessage)(object)AbyssInfo);
		}
		if (dataCase_ == DataOneofCase.H5CircumFluenceData)
		{
			output.WriteRawTag((byte)154, (byte)3);
			output.WriteMessage((IMessage)(object)H5CircumFluenceData);
		}
		if (dataCase_ == DataOneofCase.DangoMonopolyActivityData)
		{
			output.WriteRawTag((byte)162, (byte)3);
			output.WriteMessage((IMessage)(object)DangoMonopolyActivityData);
		}
		if (dataCase_ == DataOneofCase.CiacconaActivityPbData)
		{
			output.WriteRawTag((byte)170, (byte)3);
			output.WriteMessage((IMessage)(object)CiacconaActivityPbData);
		}
		if (dataCase_ == DataOneofCase.ActivityLinkageData)
		{
			output.WriteRawTag((byte)178, (byte)3);
			output.WriteMessage((IMessage)(object)ActivityLinkageData);
		}
		if (dataCase_ == DataOneofCase.RegressData)
		{
			output.WriteRawTag((byte)186, (byte)3);
			output.WriteMessage((IMessage)(object)RegressData);
		}
		if (dataCase_ == DataOneofCase.ConsumptiveActivityInfo)
		{
			output.WriteRawTag((byte)194, (byte)3);
			output.WriteMessage((IMessage)(object)ConsumptiveActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PhantomBattleActivityInfo)
		{
			output.WriteRawTag((byte)202, (byte)3);
			output.WriteMessage((IMessage)(object)PhantomBattleActivityInfo);
		}
		if (dataCase_ == DataOneofCase.NewbieCarnivalData)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteMessage((IMessage)(object)NewbieCarnivalData);
		}
		if (dataCase_ == DataOneofCase.MoraleActivityData)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)MoraleActivityData);
		}
		if (dataCase_ == DataOneofCase.FloroRanchActivityData)
		{
			output.WriteRawTag((byte)226, (byte)3);
			output.WriteMessage((IMessage)(object)FloroRanchActivityData);
		}
		if (dataCase_ == DataOneofCase.LifePointChallenge)
		{
			output.WriteRawTag((byte)234, (byte)3);
			output.WriteMessage((IMessage)(object)LifePointChallenge);
		}
		if (dataCase_ == DataOneofCase.TrapDefenseActivityInfo)
		{
			output.WriteRawTag((byte)242, (byte)3);
			output.WriteMessage((IMessage)(object)TrapDefenseActivityInfo);
		}
		if (dataCase_ == DataOneofCase.FunPlayActivityInfo)
		{
			output.WriteRawTag((byte)250, (byte)3);
			output.WriteMessage((IMessage)(object)FunPlayActivityInfo);
		}
		if (dataCase_ == DataOneofCase.JinzhouFlyData)
		{
			output.WriteRawTag((byte)130, (byte)4);
			output.WriteMessage((IMessage)(object)JinzhouFlyData);
		}
		if (dataCase_ == DataOneofCase.LineCrossActivityData)
		{
			output.WriteRawTag((byte)138, (byte)4);
			output.WriteMessage((IMessage)(object)LineCrossActivityData);
		}
		if (dataCase_ == DataOneofCase.MoonPhaseActivityData)
		{
			output.WriteRawTag((byte)146, (byte)4);
			output.WriteMessage((IMessage)(object)MoonPhaseActivityData);
		}
		if (LimitBeginTime != 0L)
		{
			output.WriteRawTag((byte)152, (byte)4);
			output.WriteInt64(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			output.WriteRawTag((byte)160, (byte)4);
			output.WriteInt64(LimitEndTime);
		}
		if (LimitRewardBeginTime != 0L)
		{
			output.WriteRawTag((byte)168, (byte)4);
			output.WriteInt64(LimitRewardBeginTime);
		}
		if (LimitRewardEndTime != 0L)
		{
			output.WriteRawTag((byte)176, (byte)4);
			output.WriteInt64(LimitRewardEndTime);
		}
		if (dataCase_ == DataOneofCase.HonamiStoryActivityInfo)
		{
			output.WriteRawTag((byte)186, (byte)4);
			output.WriteMessage((IMessage)(object)HonamiStoryActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PhotoFightActivityData)
		{
			output.WriteRawTag((byte)194, (byte)4);
			output.WriteMessage((IMessage)(object)PhotoFightActivityData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsActivityData)
		{
			output.WriteRawTag((byte)202, (byte)4);
			output.WriteMessage((IMessage)(object)SurvivorsActivityData);
		}
		if (dataCase_ == DataOneofCase.WuWuKujiActivityInfo)
		{
			output.WriteRawTag((byte)210, (byte)4);
			output.WriteMessage((IMessage)(object)WuWuKujiActivityInfo);
		}
		if (dataCase_ == DataOneofCase.AdvertisingPageInfo)
		{
			output.WriteRawTag((byte)218, (byte)4);
			output.WriteMessage((IMessage)(object)AdvertisingPageInfo);
		}
		if (dataCase_ == DataOneofCase.ArtemisActivityInfo)
		{
			output.WriteRawTag((byte)226, (byte)4);
			output.WriteMessage((IMessage)(object)ArtemisActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RoleCoopActivityData)
		{
			output.WriteRawTag((byte)234, (byte)4);
			output.WriteMessage((IMessage)(object)RoleCoopActivityData);
		}
		if (dataCase_ == DataOneofCase.MotorCycleIpActivityData)
		{
			output.WriteRawTag((byte)242, (byte)4);
			output.WriteMessage((IMessage)(object)MotorCycleIpActivityData);
		}
		if (dataCase_ == DataOneofCase.PhantomBattleRecordActivityInfo)
		{
			output.WriteRawTag((byte)250, (byte)4);
			output.WriteMessage((IMessage)(object)PhantomBattleRecordActivityInfo);
		}
		if (dataCase_ == DataOneofCase.InfrThemeActivityPb)
		{
			output.WriteRawTag((byte)130, (byte)5);
			output.WriteMessage((IMessage)(object)InfrThemeActivityPb);
		}
		if (dataCase_ == DataOneofCase.RoadBookActivityInfo)
		{
			output.WriteRawTag((byte)138, (byte)5);
			output.WriteMessage((IMessage)(object)RoadBookActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PhantomBattleGuideActivity)
		{
			output.WriteRawTag((byte)146, (byte)5);
			output.WriteMessage((IMessage)(object)PhantomBattleGuideActivity);
		}
		if (dataCase_ == DataOneofCase.NewTowerClimbingActivityData)
		{
			output.WriteRawTag((byte)154, (byte)5);
			output.WriteMessage((IMessage)(object)NewTowerClimbingActivityData);
		}
		if (dataCase_ == DataOneofCase.NewPlayerSupportActivityData)
		{
			output.WriteRawTag((byte)162, (byte)5);
			output.WriteMessage((IMessage)(object)NewPlayerSupportActivityData);
		}
		if (dataCase_ == DataOneofCase.MotorParkourActivityInfo)
		{
			output.WriteRawTag((byte)170, (byte)5);
			output.WriteMessage((IMessage)(object)MotorParkourActivityInfo);
		}
		if (dataCase_ == DataOneofCase.SpringFestivalActivityInfo)
		{
			output.WriteRawTag((byte)178, (byte)5);
			output.WriteMessage((IMessage)(object)SpringFestivalActivityInfo);
		}
		if (dataCase_ == DataOneofCase.TotalTopUpActivityInfo)
		{
			output.WriteRawTag((byte)186, (byte)5);
			output.WriteMessage((IMessage)(object)TotalTopUpActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MotorFightActivityPb)
		{
			output.WriteRawTag((byte)194, (byte)5);
			output.WriteMessage((IMessage)(object)MotorFightActivityPb);
		}
		if (dataCase_ == DataOneofCase.H5ViewActivityData)
		{
			output.WriteRawTag((byte)202, (byte)5);
			output.WriteMessage((IMessage)(object)H5ViewActivityData);
		}
		if (dataCase_ == DataOneofCase.SkinRewardActivityData)
		{
			output.WriteRawTag((byte)210, (byte)5);
			output.WriteMessage((IMessage)(object)SkinRewardActivityData);
		}
		if (dataCase_ == DataOneofCase.EncircleActivityPb)
		{
			output.WriteRawTag((byte)218, (byte)5);
			output.WriteMessage((IMessage)(object)EncircleActivityPb);
		}
		if (dataCase_ == DataOneofCase.MotorDevelopActivityData)
		{
			output.WriteRawTag((byte)226, (byte)5);
			output.WriteMessage((IMessage)(object)MotorDevelopActivityData);
		}
		if (dataCase_ == DataOneofCase.FlagChallengeActivityInfo)
		{
			output.WriteRawTag((byte)234, (byte)5);
			output.WriteMessage((IMessage)(object)FlagChallengeActivityInfo);
		}
		if (dataCase_ == DataOneofCase.FeiXuePreheatActivityInfo)
		{
			output.WriteRawTag((byte)242, (byte)5);
			output.WriteMessage((IMessage)(object)FeiXuePreheatActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RhythmActivityPb)
		{
			output.WriteRawTag((byte)250, (byte)5);
			output.WriteMessage((IMessage)(object)RhythmActivityPb);
		}
		if (dataCase_ == DataOneofCase.DropCatchActivityInfo)
		{
			output.WriteRawTag((byte)130, (byte)6);
			output.WriteMessage((IMessage)(object)DropCatchActivityInfo);
		}
		if (dataCase_ == DataOneofCase.TetrisActivityInfo)
		{
			output.WriteRawTag((byte)138, (byte)6);
			output.WriteMessage((IMessage)(object)TetrisActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PinballActivityData)
		{
			output.WriteRawTag((byte)146, (byte)6);
			output.WriteMessage((IMessage)(object)PinballActivityData);
		}
		if (dataCase_ == DataOneofCase.BossPilingActivityInfo)
		{
			output.WriteRawTag((byte)154, (byte)6);
			output.WriteMessage((IMessage)(object)BossPilingActivityInfo);
		}
		if (dataCase_ == DataOneofCase.ThemeCelebration)
		{
			output.WriteRawTag((byte)162, (byte)6);
			output.WriteMessage((IMessage)(object)ThemeCelebration);
		}
		if (dataCase_ == DataOneofCase.WuWuWeekActivity)
		{
			output.WriteRawTag((byte)170, (byte)6);
			output.WriteMessage((IMessage)(object)WuWuWeekActivity);
		}
		if (dataCase_ == DataOneofCase.MotorDecalActivityData)
		{
			output.WriteRawTag((byte)178, (byte)6);
			output.WriteMessage((IMessage)(object)MotorDecalActivityData);
		}
		if (dataCase_ == DataOneofCase.LinkageCheckInActivityData)
		{
			output.WriteRawTag((byte)186, (byte)6);
			output.WriteMessage((IMessage)(object)LinkageCheckInActivityData);
		}
		if (dataCase_ == DataOneofCase.RoleGiftActivityData)
		{
			output.WriteRawTag((byte)194, (byte)6);
			output.WriteMessage((IMessage)(object)RoleGiftActivityData);
		}
		if (dataCase_ == DataOneofCase.KurotatoActivityData)
		{
			output.WriteRawTag((byte)202, (byte)6);
			output.WriteMessage((IMessage)(object)KurotatoActivityData);
		}
		if (dataCase_ == DataOneofCase.GolemCrackActivityInfo)
		{
			output.WriteRawTag((byte)210, (byte)6);
			output.WriteMessage((IMessage)(object)GolemCrackActivityInfo);
		}
		if (dataCase_ == DataOneofCase.EdgeRunnerActivityInfo)
		{
			output.WriteRawTag((byte)218, (byte)6);
			output.WriteMessage((IMessage)(object)EdgeRunnerActivityInfo);
		}
		if (dataCase_ == DataOneofCase.OnlineMotorActivityData)
		{
			output.WriteRawTag((byte)226, (byte)6);
			output.WriteMessage((IMessage)(object)OnlineMotorActivityData);
		}
		if (dataCase_ == DataOneofCase.RealmBetweenActivityInfo)
		{
			output.WriteRawTag((byte)234, (byte)6);
			output.WriteMessage((IMessage)(object)RealmBetweenActivityInfo);
		}
		if (dataCase_ == DataOneofCase.ThroughTrainSummaryActivityData)
		{
			output.WriteRawTag((byte)242, (byte)6);
			output.WriteMessage((IMessage)(object)ThroughTrainSummaryActivityData);
		}
		if (dataCase_ == DataOneofCase.NewbieMainActivityPb)
		{
			output.WriteRawTag((byte)250, (byte)6);
			output.WriteMessage((IMessage)(object)NewbieMainActivityPb);
		}
		if (dataCase_ == DataOneofCase.NewbieCourseV2ActivityPb)
		{
			output.WriteRawTag((byte)130, (byte)7);
			output.WriteMessage((IMessage)(object)NewbieCourseV2ActivityPb);
		}
		if (dataCase_ == DataOneofCase.NewbieAdventureV2Pb)
		{
			output.WriteRawTag((byte)138, (byte)7);
			output.WriteMessage((IMessage)(object)NewbieAdventureV2Pb);
		}
		if (dataCase_ == DataOneofCase.NewPlayerSupportActivityV2Pb)
		{
			output.WriteRawTag((byte)146, (byte)7);
			output.WriteMessage((IMessage)(object)NewPlayerSupportActivityV2Pb);
		}
		if (dataCase_ == DataOneofCase.ThroughTrainActivityData)
		{
			output.WriteRawTag((byte)154, (byte)7);
			output.WriteMessage((IMessage)(object)ThroughTrainActivityData);
		}
		if (dataCase_ == DataOneofCase.RoverRogueActivityData)
		{
			output.WriteRawTag((byte)162, (byte)7);
			output.WriteMessage((IMessage)(object)RoverRogueActivityData);
		}
		if (dataCase_ == DataOneofCase.DangoBrawlActivityInfo)
		{
			output.WriteRawTag((byte)170, (byte)7);
			output.WriteMessage((IMessage)(object)DangoBrawlActivityInfo);
		}
		if (dataCase_ == DataOneofCase.QingXiaoActivityInfo)
		{
			output.WriteRawTag((byte)178, (byte)7);
			output.WriteMessage((IMessage)(object)QingXiaoActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MatchThreeActivityInfo)
		{
			output.WriteRawTag((byte)194, (byte)7);
			output.WriteMessage((IMessage)(object)MatchThreeActivityInfo);
		}
		if (dataCase_ == DataOneofCase.GiantActivityInfo)
		{
			output.WriteRawTag((byte)202, (byte)7);
			output.WriteMessage((IMessage)(object)GiantActivityInfo);
		}
		if (dataCase_ == DataOneofCase.DiceGameActivityData)
		{
			output.WriteRawTag((byte)210, (byte)7);
			output.WriteMessage((IMessage)(object)DiceGameActivityData);
		}
		if (dataCase_ == DataOneofCase.SolarSchoolActivityPb)
		{
			output.WriteRawTag((byte)218, (byte)7);
			output.WriteMessage((IMessage)(object)SolarSchoolActivityPb);
		}
		if (dataCase_ == DataOneofCase.RoleTowerActivityData)
		{
			output.WriteRawTag((byte)234, (byte)7);
			output.WriteMessage((IMessage)(object)RoleTowerActivityData);
		}
		if (dataCase_ == DataOneofCase.ArchipelagoActivityInfo)
		{
			output.WriteRawTag((byte)242, (byte)7);
			output.WriteMessage((IMessage)(object)ArchipelagoActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MechaSyncActivityInfo)
		{
			output.WriteRawTag((byte)250, (byte)7);
			output.WriteMessage((IMessage)(object)MechaSyncActivityInfo);
		}
		if (dataCase_ == DataOneofCase.GeographActivityInfo)
		{
			output.WriteRawTag((byte)130, (byte)8);
			output.WriteMessage((IMessage)(object)GeographActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MainlineRewardActivityInfo)
		{
			output.WriteRawTag((byte)162, (byte)8);
			output.WriteMessage((IMessage)(object)MainlineRewardActivityInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Type != ActivityType.Parkour)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (BeginShowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginShowTime);
		}
		if (EndShowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndShowTime);
		}
		if (BeginOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndOpenTime);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		num += completePreQuests_.CalculateSize(_repeated_completePreQuests_codec);
		if (IsFirstOpen)
		{
			num += 2;
		}
		num += finishConditions_.CalculateSize(_repeated_finishConditions_codec);
		if (ActivityOpenType != ActivityOpenType.TimeLimited)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ActivityOpenType);
		}
		if (CanPreOpen)
		{
			num += 3;
		}
		if (LimitBeginTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LimitEndTime);
		}
		if (LimitRewardBeginTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LimitRewardBeginTime);
		}
		if (LimitRewardEndTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LimitRewardEndTime);
		}
		if (dataCase_ == DataOneofCase.ParkourActivity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ParkourActivity);
		}
		if (dataCase_ == DataOneofCase.SignActivity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SignActivity);
		}
		if (dataCase_ == DataOneofCase.NewBieCourseActivity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewBieCourseActivity);
		}
		if (dataCase_ == DataOneofCase.DoubleInstActivityReward)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DoubleInstActivityReward);
		}
		if (dataCase_ == DataOneofCase.HarvestActivity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HarvestActivity);
		}
		if (dataCase_ == DataOneofCase.RoleTrialInfoActivity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTrialInfoActivity);
		}
		if (dataCase_ == DataOneofCase.PhantomCollectActivity)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomCollectActivity);
		}
		if (dataCase_ == DataOneofCase.GatherActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GatherActivityInfo);
		}
		if (dataCase_ == DataOneofCase.DailyAdventureActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DailyAdventureActivityData);
		}
		if (dataCase_ == DataOneofCase.RoguelikeActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoguelikeActivityData);
		}
		if (dataCase_ == DataOneofCase.LongShanActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LongShanActivityData);
		}
		if (dataCase_ == DataOneofCase.TurntableActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TurntableActivityData);
		}
		if (dataCase_ == DataOneofCase.BossRushActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BossRushActivityData);
		}
		if (dataCase_ == DataOneofCase.TrackMoonActivityTaskData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrackMoonActivityTaskData);
		}
		if (dataCase_ == DataOneofCase.TimePointRewardActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimePointRewardActivityData);
		}
		if (dataCase_ == DataOneofCase.TowerDefenceActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TowerDefenceActivityData);
		}
		if (dataCase_ == DataOneofCase.CircumFluenceTaskData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CircumFluenceTaskData);
		}
		if (dataCase_ == DataOneofCase.TraceMoonPhaseData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TraceMoonPhaseData);
		}
		if (dataCase_ == DataOneofCase.CorniceMeetingData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CorniceMeetingData);
		}
		if (dataCase_ == DataOneofCase.RiskHarvestActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RiskHarvestActivityInfo);
		}
		if (dataCase_ == DataOneofCase.BlackCoastThemeActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BlackCoastThemeActivityData);
		}
		if (dataCase_ == DataOneofCase.RogueWhiteCatData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWhiteCatData);
		}
		if (dataCase_ == DataOneofCase.ScratchCardActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ScratchCardActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PreheatSignActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PreheatSignActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MowTowerActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MowTowerActivityInfo);
		}
		if (dataCase_ == DataOneofCase.FarmGoldInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FarmGoldInfo);
		}
		if (dataCase_ == DataOneofCase.SpringSignInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SpringSignInfo);
		}
		if (dataCase_ == DataOneofCase.MapTravelActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MapTravelActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RoleSkinTrialInfoActivity)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleSkinTrialInfoActivity);
		}
		if (dataCase_ == DataOneofCase.FishingActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FishingActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RogueWeeklyData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWeeklyData);
		}
		if (dataCase_ == DataOneofCase.TeamParkourLevelActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TeamParkourLevelActivityInfo);
		}
		if (dataCase_ == DataOneofCase.BabelActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BabelActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RacingBetsData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RacingBetsData);
		}
		if (dataCase_ == DataOneofCase.ExploreActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExploreActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RogueResActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResActivityData);
		}
		if (dataCase_ == DataOneofCase.AvignonActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AvignonActivityInfo);
		}
		if (dataCase_ == DataOneofCase.AbyssInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AbyssInfo);
		}
		if (dataCase_ == DataOneofCase.H5CircumFluenceData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)H5CircumFluenceData);
		}
		if (dataCase_ == DataOneofCase.DangoMonopolyActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DangoMonopolyActivityData);
		}
		if (dataCase_ == DataOneofCase.CiacconaActivityPbData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CiacconaActivityPbData);
		}
		if (dataCase_ == DataOneofCase.ActivityLinkageData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityLinkageData);
		}
		if (dataCase_ == DataOneofCase.RegressData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RegressData);
		}
		if (dataCase_ == DataOneofCase.ConsumptiveActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConsumptiveActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PhantomBattleActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleActivityInfo);
		}
		if (dataCase_ == DataOneofCase.NewbieCarnivalData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewbieCarnivalData);
		}
		if (dataCase_ == DataOneofCase.MoraleActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoraleActivityData);
		}
		if (dataCase_ == DataOneofCase.FloroRanchActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FloroRanchActivityData);
		}
		if (dataCase_ == DataOneofCase.LifePointChallenge)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LifePointChallenge);
		}
		if (dataCase_ == DataOneofCase.TrapDefenseActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseActivityInfo);
		}
		if (dataCase_ == DataOneofCase.FunPlayActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FunPlayActivityInfo);
		}
		if (dataCase_ == DataOneofCase.JinzhouFlyData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)JinzhouFlyData);
		}
		if (dataCase_ == DataOneofCase.LineCrossActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LineCrossActivityData);
		}
		if (dataCase_ == DataOneofCase.MoonPhaseActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoonPhaseActivityData);
		}
		if (dataCase_ == DataOneofCase.HonamiStoryActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PhotoFightActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhotoFightActivityData);
		}
		if (dataCase_ == DataOneofCase.SurvivorsActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsActivityData);
		}
		if (dataCase_ == DataOneofCase.WuWuKujiActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WuWuKujiActivityInfo);
		}
		if (dataCase_ == DataOneofCase.AdvertisingPageInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AdvertisingPageInfo);
		}
		if (dataCase_ == DataOneofCase.ArtemisActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ArtemisActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RoleCoopActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleCoopActivityData);
		}
		if (dataCase_ == DataOneofCase.MotorCycleIpActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorCycleIpActivityData);
		}
		if (dataCase_ == DataOneofCase.PhantomBattleRecordActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleRecordActivityInfo);
		}
		if (dataCase_ == DataOneofCase.InfrThemeActivityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InfrThemeActivityPb);
		}
		if (dataCase_ == DataOneofCase.RoadBookActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoadBookActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PhantomBattleGuideActivity)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleGuideActivity);
		}
		if (dataCase_ == DataOneofCase.NewTowerClimbingActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewTowerClimbingActivityData);
		}
		if (dataCase_ == DataOneofCase.NewPlayerSupportActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewPlayerSupportActivityData);
		}
		if (dataCase_ == DataOneofCase.MotorParkourActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorParkourActivityInfo);
		}
		if (dataCase_ == DataOneofCase.SpringFestivalActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SpringFestivalActivityInfo);
		}
		if (dataCase_ == DataOneofCase.TotalTopUpActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TotalTopUpActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MotorFightActivityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorFightActivityPb);
		}
		if (dataCase_ == DataOneofCase.H5ViewActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)H5ViewActivityData);
		}
		if (dataCase_ == DataOneofCase.SkinRewardActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkinRewardActivityData);
		}
		if (dataCase_ == DataOneofCase.EncircleActivityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EncircleActivityPb);
		}
		if (dataCase_ == DataOneofCase.MotorDevelopActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorDevelopActivityData);
		}
		if (dataCase_ == DataOneofCase.FlagChallengeActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlagChallengeActivityInfo);
		}
		if (dataCase_ == DataOneofCase.FeiXuePreheatActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FeiXuePreheatActivityInfo);
		}
		if (dataCase_ == DataOneofCase.RhythmActivityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RhythmActivityPb);
		}
		if (dataCase_ == DataOneofCase.DropCatchActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DropCatchActivityInfo);
		}
		if (dataCase_ == DataOneofCase.TetrisActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TetrisActivityInfo);
		}
		if (dataCase_ == DataOneofCase.PinballActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PinballActivityData);
		}
		if (dataCase_ == DataOneofCase.BossPilingActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BossPilingActivityInfo);
		}
		if (dataCase_ == DataOneofCase.ThemeCelebration)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ThemeCelebration);
		}
		if (dataCase_ == DataOneofCase.WuWuWeekActivity)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WuWuWeekActivity);
		}
		if (dataCase_ == DataOneofCase.MotorDecalActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorDecalActivityData);
		}
		if (dataCase_ == DataOneofCase.LinkageCheckInActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LinkageCheckInActivityData);
		}
		if (dataCase_ == DataOneofCase.RoleGiftActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleGiftActivityData);
		}
		if (dataCase_ == DataOneofCase.KurotatoActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoActivityData);
		}
		if (dataCase_ == DataOneofCase.GolemCrackActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GolemCrackActivityInfo);
		}
		if (dataCase_ == DataOneofCase.EdgeRunnerActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EdgeRunnerActivityInfo);
		}
		if (dataCase_ == DataOneofCase.OnlineMotorActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OnlineMotorActivityData);
		}
		if (dataCase_ == DataOneofCase.RealmBetweenActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RealmBetweenActivityInfo);
		}
		if (dataCase_ == DataOneofCase.ThroughTrainSummaryActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ThroughTrainSummaryActivityData);
		}
		if (dataCase_ == DataOneofCase.NewbieMainActivityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewbieMainActivityPb);
		}
		if (dataCase_ == DataOneofCase.NewbieCourseV2ActivityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewbieCourseV2ActivityPb);
		}
		if (dataCase_ == DataOneofCase.NewbieAdventureV2Pb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewbieAdventureV2Pb);
		}
		if (dataCase_ == DataOneofCase.NewPlayerSupportActivityV2Pb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewPlayerSupportActivityV2Pb);
		}
		if (dataCase_ == DataOneofCase.ThroughTrainActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ThroughTrainActivityData);
		}
		if (dataCase_ == DataOneofCase.RoverRogueActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoverRogueActivityData);
		}
		if (dataCase_ == DataOneofCase.DangoBrawlActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DangoBrawlActivityInfo);
		}
		if (dataCase_ == DataOneofCase.QingXiaoActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QingXiaoActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MatchThreeActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MatchThreeActivityInfo);
		}
		if (dataCase_ == DataOneofCase.GiantActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GiantActivityInfo);
		}
		if (dataCase_ == DataOneofCase.DiceGameActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DiceGameActivityData);
		}
		if (dataCase_ == DataOneofCase.SolarSchoolActivityPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SolarSchoolActivityPb);
		}
		if (dataCase_ == DataOneofCase.RoleTowerActivityData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTowerActivityData);
		}
		if (dataCase_ == DataOneofCase.ArchipelagoActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ArchipelagoActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MechaSyncActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MechaSyncActivityInfo);
		}
		if (dataCase_ == DataOneofCase.GeographActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GeographActivityInfo);
		}
		if (dataCase_ == DataOneofCase.MainlineRewardActivityInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MainlineRewardActivityInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.Type != ActivityType.Parkour)
		{
			Type = other.Type;
		}
		if (other.BeginShowTime != 0L)
		{
			BeginShowTime = other.BeginShowTime;
		}
		if (other.EndShowTime != 0L)
		{
			EndShowTime = other.EndShowTime;
		}
		if (other.BeginOpenTime != 0L)
		{
			BeginOpenTime = other.BeginOpenTime;
		}
		if (other.EndOpenTime != 0L)
		{
			EndOpenTime = other.EndOpenTime;
		}
		if (other.IsUnlock)
		{
			IsUnlock = other.IsUnlock;
		}
		completePreQuests_.Add((IEnumerable<int>)other.completePreQuests_);
		if (other.IsFirstOpen)
		{
			IsFirstOpen = other.IsFirstOpen;
		}
		finishConditions_.Add((IEnumerable<int>)other.finishConditions_);
		if (other.ActivityOpenType != ActivityOpenType.TimeLimited)
		{
			ActivityOpenType = other.ActivityOpenType;
		}
		if (other.CanPreOpen)
		{
			CanPreOpen = other.CanPreOpen;
		}
		if (other.LimitBeginTime != 0L)
		{
			LimitBeginTime = other.LimitBeginTime;
		}
		if (other.LimitEndTime != 0L)
		{
			LimitEndTime = other.LimitEndTime;
		}
		if (other.LimitRewardBeginTime != 0L)
		{
			LimitRewardBeginTime = other.LimitRewardBeginTime;
		}
		if (other.LimitRewardEndTime != 0L)
		{
			LimitRewardEndTime = other.LimitRewardEndTime;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.ParkourActivity:
			if (ParkourActivity == null)
			{
				ParkourActivity = new ParkourActivity();
			}
			ParkourActivity.MergeFrom(other.ParkourActivity);
			break;
		case DataOneofCase.SignActivity:
			if (SignActivity == null)
			{
				SignActivity = new SignActivity();
			}
			SignActivity.MergeFrom(other.SignActivity);
			break;
		case DataOneofCase.NewBieCourseActivity:
			if (NewBieCourseActivity == null)
			{
				NewBieCourseActivity = new NewBieCourseActivity();
			}
			NewBieCourseActivity.MergeFrom(other.NewBieCourseActivity);
			break;
		case DataOneofCase.DoubleInstActivityReward:
			if (DoubleInstActivityReward == null)
			{
				DoubleInstActivityReward = new DoubleInstActivityReward();
			}
			DoubleInstActivityReward.MergeFrom(other.DoubleInstActivityReward);
			break;
		case DataOneofCase.HarvestActivity:
			if (HarvestActivity == null)
			{
				HarvestActivity = new HarvestActivity();
			}
			HarvestActivity.MergeFrom(other.HarvestActivity);
			break;
		case DataOneofCase.RoleTrialInfoActivity:
			if (RoleTrialInfoActivity == null)
			{
				RoleTrialInfoActivity = new RoleTrialInfoActivity();
			}
			RoleTrialInfoActivity.MergeFrom(other.RoleTrialInfoActivity);
			break;
		case DataOneofCase.PhantomCollectActivity:
			if (PhantomCollectActivity == null)
			{
				PhantomCollectActivity = new PhantomCollectActivity();
			}
			PhantomCollectActivity.MergeFrom(other.PhantomCollectActivity);
			break;
		case DataOneofCase.GatherActivityInfo:
			if (GatherActivityInfo == null)
			{
				GatherActivityInfo = new GatherActivityInfo();
			}
			GatherActivityInfo.MergeFrom(other.GatherActivityInfo);
			break;
		case DataOneofCase.DailyAdventureActivityData:
			if (DailyAdventureActivityData == null)
			{
				DailyAdventureActivityData = new DailyAdventureActivityData();
			}
			DailyAdventureActivityData.MergeFrom(other.DailyAdventureActivityData);
			break;
		case DataOneofCase.RoguelikeActivityData:
			if (RoguelikeActivityData == null)
			{
				RoguelikeActivityData = new RoguelikeActivityData();
			}
			RoguelikeActivityData.MergeFrom(other.RoguelikeActivityData);
			break;
		case DataOneofCase.LongShanActivityData:
			if (LongShanActivityData == null)
			{
				LongShanActivityData = new LongShanActivity();
			}
			LongShanActivityData.MergeFrom(other.LongShanActivityData);
			break;
		case DataOneofCase.TurntableActivityData:
			if (TurntableActivityData == null)
			{
				TurntableActivityData = new TurntableActivityData();
			}
			TurntableActivityData.MergeFrom(other.TurntableActivityData);
			break;
		case DataOneofCase.BossRushActivityData:
			if (BossRushActivityData == null)
			{
				BossRushActivityData = new BossRushActivityData();
			}
			BossRushActivityData.MergeFrom(other.BossRushActivityData);
			break;
		case DataOneofCase.TrackMoonActivityTaskData:
			if (TrackMoonActivityTaskData == null)
			{
				TrackMoonActivityTaskData = new ActivityTaskData();
			}
			TrackMoonActivityTaskData.MergeFrom(other.TrackMoonActivityTaskData);
			break;
		case DataOneofCase.TimePointRewardActivityData:
			if (TimePointRewardActivityData == null)
			{
				TimePointRewardActivityData = new TimePointRewardActivityData();
			}
			TimePointRewardActivityData.MergeFrom(other.TimePointRewardActivityData);
			break;
		case DataOneofCase.TowerDefenceActivityData:
			if (TowerDefenceActivityData == null)
			{
				TowerDefenceActivityData = new TowerDefenceActivityInfo();
			}
			TowerDefenceActivityData.MergeFrom(other.TowerDefenceActivityData);
			break;
		case DataOneofCase.CircumFluenceTaskData:
			if (CircumFluenceTaskData == null)
			{
				CircumFluenceTaskData = new CircumFluenceData();
			}
			CircumFluenceTaskData.MergeFrom(other.CircumFluenceTaskData);
			break;
		case DataOneofCase.TraceMoonPhaseData:
			if (TraceMoonPhaseData == null)
			{
				TraceMoonPhaseData = new TraceMoonPhaseData();
			}
			TraceMoonPhaseData.MergeFrom(other.TraceMoonPhaseData);
			break;
		case DataOneofCase.CorniceMeetingData:
			if (CorniceMeetingData == null)
			{
				CorniceMeetingData = new CorniceMeetingData();
			}
			CorniceMeetingData.MergeFrom(other.CorniceMeetingData);
			break;
		case DataOneofCase.RiskHarvestActivityInfo:
			if (RiskHarvestActivityInfo == null)
			{
				RiskHarvestActivityInfo = new RiskHarvestActivityInfo();
			}
			RiskHarvestActivityInfo.MergeFrom(other.RiskHarvestActivityInfo);
			break;
		case DataOneofCase.BlackCoastThemeActivityData:
			if (BlackCoastThemeActivityData == null)
			{
				BlackCoastThemeActivityData = new BlackCoastThemeActivity();
			}
			BlackCoastThemeActivityData.MergeFrom(other.BlackCoastThemeActivityData);
			break;
		case DataOneofCase.RogueWhiteCatData:
			if (RogueWhiteCatData == null)
			{
				RogueWhiteCatData = new RogueWhiteCatData();
			}
			RogueWhiteCatData.MergeFrom(other.RogueWhiteCatData);
			break;
		case DataOneofCase.ScratchCardActivityInfo:
			if (ScratchCardActivityInfo == null)
			{
				ScratchCardActivityInfo = new ScratchCardActivityInfo();
			}
			ScratchCardActivityInfo.MergeFrom(other.ScratchCardActivityInfo);
			break;
		case DataOneofCase.PreheatSignActivityInfo:
			if (PreheatSignActivityInfo == null)
			{
				PreheatSignActivityInfo = new PreheatSignActivityInfo();
			}
			PreheatSignActivityInfo.MergeFrom(other.PreheatSignActivityInfo);
			break;
		case DataOneofCase.MowTowerActivityInfo:
			if (MowTowerActivityInfo == null)
			{
				MowTowerActivityInfo = new MowTowerActivityInfo();
			}
			MowTowerActivityInfo.MergeFrom(other.MowTowerActivityInfo);
			break;
		case DataOneofCase.FarmGoldInfo:
			if (FarmGoldInfo == null)
			{
				FarmGoldInfo = new FarmGoldInfo();
			}
			FarmGoldInfo.MergeFrom(other.FarmGoldInfo);
			break;
		case DataOneofCase.SpringSignInfo:
			if (SpringSignInfo == null)
			{
				SpringSignInfo = new SpringSignInfo();
			}
			SpringSignInfo.MergeFrom(other.SpringSignInfo);
			break;
		case DataOneofCase.MapTravelActivityInfo:
			if (MapTravelActivityInfo == null)
			{
				MapTravelActivityInfo = new MapTravelActivityInfo();
			}
			MapTravelActivityInfo.MergeFrom(other.MapTravelActivityInfo);
			break;
		case DataOneofCase.RoleSkinTrialInfoActivity:
			if (RoleSkinTrialInfoActivity == null)
			{
				RoleSkinTrialInfoActivity = new RoleSkinTrialInfoActivity();
			}
			RoleSkinTrialInfoActivity.MergeFrom(other.RoleSkinTrialInfoActivity);
			break;
		case DataOneofCase.FishingActivityInfo:
			if (FishingActivityInfo == null)
			{
				FishingActivityInfo = new FishingActivityInfo();
			}
			FishingActivityInfo.MergeFrom(other.FishingActivityInfo);
			break;
		case DataOneofCase.RogueWeeklyData:
			if (RogueWeeklyData == null)
			{
				RogueWeeklyData = new RogueWeeklyData();
			}
			RogueWeeklyData.MergeFrom(other.RogueWeeklyData);
			break;
		case DataOneofCase.TeamParkourLevelActivityInfo:
			if (TeamParkourLevelActivityInfo == null)
			{
				TeamParkourLevelActivityInfo = new TeamParkourLevelActivityInfo();
			}
			TeamParkourLevelActivityInfo.MergeFrom(other.TeamParkourLevelActivityInfo);
			break;
		case DataOneofCase.BabelActivityInfo:
			if (BabelActivityInfo == null)
			{
				BabelActivityInfo = new BabelActivityInfo();
			}
			BabelActivityInfo.MergeFrom(other.BabelActivityInfo);
			break;
		case DataOneofCase.RacingBetsData:
			if (RacingBetsData == null)
			{
				RacingBetsData = new RacingBetsActivityData();
			}
			RacingBetsData.MergeFrom(other.RacingBetsData);
			break;
		case DataOneofCase.ExploreActivityInfo:
			if (ExploreActivityInfo == null)
			{
				ExploreActivityInfo = new ExploreActivityInfo();
			}
			ExploreActivityInfo.MergeFrom(other.ExploreActivityInfo);
			break;
		case DataOneofCase.RogueResActivityData:
			if (RogueResActivityData == null)
			{
				RogueResActivityData = new RogueResActivityData();
			}
			RogueResActivityData.MergeFrom(other.RogueResActivityData);
			break;
		case DataOneofCase.AvignonActivityInfo:
			if (AvignonActivityInfo == null)
			{
				AvignonActivityInfo = new AvignonActivityInfo();
			}
			AvignonActivityInfo.MergeFrom(other.AvignonActivityInfo);
			break;
		case DataOneofCase.AbyssInfo:
			if (AbyssInfo == null)
			{
				AbyssInfo = new AbyssInfo();
			}
			AbyssInfo.MergeFrom(other.AbyssInfo);
			break;
		case DataOneofCase.H5CircumFluenceData:
			if (H5CircumFluenceData == null)
			{
				H5CircumFluenceData = new H5CircumFluenceActivityData();
			}
			H5CircumFluenceData.MergeFrom(other.H5CircumFluenceData);
			break;
		case DataOneofCase.DangoMonopolyActivityData:
			if (DangoMonopolyActivityData == null)
			{
				DangoMonopolyActivityData = new DangoMonopolyActivityPbData();
			}
			DangoMonopolyActivityData.MergeFrom(other.DangoMonopolyActivityData);
			break;
		case DataOneofCase.CiacconaActivityPbData:
			if (CiacconaActivityPbData == null)
			{
				CiacconaActivityPbData = new CiacconaActivityPbData();
			}
			CiacconaActivityPbData.MergeFrom(other.CiacconaActivityPbData);
			break;
		case DataOneofCase.ActivityLinkageData:
			if (ActivityLinkageData == null)
			{
				ActivityLinkageData = new ActivityLinkageData();
			}
			ActivityLinkageData.MergeFrom(other.ActivityLinkageData);
			break;
		case DataOneofCase.RegressData:
			if (RegressData == null)
			{
				RegressData = new RegressData();
			}
			RegressData.MergeFrom(other.RegressData);
			break;
		case DataOneofCase.ConsumptiveActivityInfo:
			if (ConsumptiveActivityInfo == null)
			{
				ConsumptiveActivityInfo = new ConsumptiveActivityInfo();
			}
			ConsumptiveActivityInfo.MergeFrom(other.ConsumptiveActivityInfo);
			break;
		case DataOneofCase.PhantomBattleActivityInfo:
			if (PhantomBattleActivityInfo == null)
			{
				PhantomBattleActivityInfo = new PhantomBattleActivityInfo();
			}
			PhantomBattleActivityInfo.MergeFrom(other.PhantomBattleActivityInfo);
			break;
		case DataOneofCase.NewbieCarnivalData:
			if (NewbieCarnivalData == null)
			{
				NewbieCarnivalData = new NewbieCarnivalData();
			}
			NewbieCarnivalData.MergeFrom(other.NewbieCarnivalData);
			break;
		case DataOneofCase.MoraleActivityData:
			if (MoraleActivityData == null)
			{
				MoraleActivityData = new MoraleActivityData();
			}
			MoraleActivityData.MergeFrom(other.MoraleActivityData);
			break;
		case DataOneofCase.FloroRanchActivityData:
			if (FloroRanchActivityData == null)
			{
				FloroRanchActivityData = new FloroRanchActivityData();
			}
			FloroRanchActivityData.MergeFrom(other.FloroRanchActivityData);
			break;
		case DataOneofCase.LifePointChallenge:
			if (LifePointChallenge == null)
			{
				LifePointChallenge = new LifePointChallengeActivityData();
			}
			LifePointChallenge.MergeFrom(other.LifePointChallenge);
			break;
		case DataOneofCase.TrapDefenseActivityInfo:
			if (TrapDefenseActivityInfo == null)
			{
				TrapDefenseActivityInfo = new TrapDefenseActivityInfo();
			}
			TrapDefenseActivityInfo.MergeFrom(other.TrapDefenseActivityInfo);
			break;
		case DataOneofCase.FunPlayActivityInfo:
			if (FunPlayActivityInfo == null)
			{
				FunPlayActivityInfo = new FunPlayActivityInfo();
			}
			FunPlayActivityInfo.MergeFrom(other.FunPlayActivityInfo);
			break;
		case DataOneofCase.JinzhouFlyData:
			if (JinzhouFlyData == null)
			{
				JinzhouFlyData = new JinzhouFlyData();
			}
			JinzhouFlyData.MergeFrom(other.JinzhouFlyData);
			break;
		case DataOneofCase.LineCrossActivityData:
			if (LineCrossActivityData == null)
			{
				LineCrossActivityData = new LineCrossActivityData();
			}
			LineCrossActivityData.MergeFrom(other.LineCrossActivityData);
			break;
		case DataOneofCase.MoonPhaseActivityData:
			if (MoonPhaseActivityData == null)
			{
				MoonPhaseActivityData = new MoonPhaseActivityData();
			}
			MoonPhaseActivityData.MergeFrom(other.MoonPhaseActivityData);
			break;
		case DataOneofCase.HonamiStoryActivityInfo:
			if (HonamiStoryActivityInfo == null)
			{
				HonamiStoryActivityInfo = new HonamiStoryActivityInfo();
			}
			HonamiStoryActivityInfo.MergeFrom(other.HonamiStoryActivityInfo);
			break;
		case DataOneofCase.PhotoFightActivityData:
			if (PhotoFightActivityData == null)
			{
				PhotoFightActivityData = new PhotoFightActivityPb();
			}
			PhotoFightActivityData.MergeFrom(other.PhotoFightActivityData);
			break;
		case DataOneofCase.SurvivorsActivityData:
			if (SurvivorsActivityData == null)
			{
				SurvivorsActivityData = new SurvivorsActivityData();
			}
			SurvivorsActivityData.MergeFrom(other.SurvivorsActivityData);
			break;
		case DataOneofCase.WuWuKujiActivityInfo:
			if (WuWuKujiActivityInfo == null)
			{
				WuWuKujiActivityInfo = new WuWuKujiActivityPb();
			}
			WuWuKujiActivityInfo.MergeFrom(other.WuWuKujiActivityInfo);
			break;
		case DataOneofCase.AdvertisingPageInfo:
			if (AdvertisingPageInfo == null)
			{
				AdvertisingPageInfo = new AdvertisingPageData();
			}
			AdvertisingPageInfo.MergeFrom(other.AdvertisingPageInfo);
			break;
		case DataOneofCase.ArtemisActivityInfo:
			if (ArtemisActivityInfo == null)
			{
				ArtemisActivityInfo = new ArtemisActivityInfo();
			}
			ArtemisActivityInfo.MergeFrom(other.ArtemisActivityInfo);
			break;
		case DataOneofCase.RoleCoopActivityData:
			if (RoleCoopActivityData == null)
			{
				RoleCoopActivityData = new RoleCoopActivityData();
			}
			RoleCoopActivityData.MergeFrom(other.RoleCoopActivityData);
			break;
		case DataOneofCase.MotorCycleIpActivityData:
			if (MotorCycleIpActivityData == null)
			{
				MotorCycleIpActivityData = new MotorCycleIpActivityData();
			}
			MotorCycleIpActivityData.MergeFrom(other.MotorCycleIpActivityData);
			break;
		case DataOneofCase.PhantomBattleRecordActivityInfo:
			if (PhantomBattleRecordActivityInfo == null)
			{
				PhantomBattleRecordActivityInfo = new PhantomBattleActivityInfo();
			}
			PhantomBattleRecordActivityInfo.MergeFrom(other.PhantomBattleRecordActivityInfo);
			break;
		case DataOneofCase.InfrThemeActivityPb:
			if (InfrThemeActivityPb == null)
			{
				InfrThemeActivityPb = new InfrThemeActivityPb();
			}
			InfrThemeActivityPb.MergeFrom(other.InfrThemeActivityPb);
			break;
		case DataOneofCase.RoadBookActivityInfo:
			if (RoadBookActivityInfo == null)
			{
				RoadBookActivityInfo = new RoadBookActivityInfo();
			}
			RoadBookActivityInfo.MergeFrom(other.RoadBookActivityInfo);
			break;
		case DataOneofCase.PhantomBattleGuideActivity:
			if (PhantomBattleGuideActivity == null)
			{
				PhantomBattleGuideActivity = new PhantomBattleGuideActivity();
			}
			PhantomBattleGuideActivity.MergeFrom(other.PhantomBattleGuideActivity);
			break;
		case DataOneofCase.NewTowerClimbingActivityData:
			if (NewTowerClimbingActivityData == null)
			{
				NewTowerClimbingActivityData = new NewTowerClimbingActivityData();
			}
			NewTowerClimbingActivityData.MergeFrom(other.NewTowerClimbingActivityData);
			break;
		case DataOneofCase.NewPlayerSupportActivityData:
			if (NewPlayerSupportActivityData == null)
			{
				NewPlayerSupportActivityData = new NewPlayerSupportActivityData();
			}
			NewPlayerSupportActivityData.MergeFrom(other.NewPlayerSupportActivityData);
			break;
		case DataOneofCase.MotorParkourActivityInfo:
			if (MotorParkourActivityInfo == null)
			{
				MotorParkourActivityInfo = new MotorParkourActivityInfo();
			}
			MotorParkourActivityInfo.MergeFrom(other.MotorParkourActivityInfo);
			break;
		case DataOneofCase.SpringFestivalActivityInfo:
			if (SpringFestivalActivityInfo == null)
			{
				SpringFestivalActivityInfo = new SpringFestivalActivityInfo();
			}
			SpringFestivalActivityInfo.MergeFrom(other.SpringFestivalActivityInfo);
			break;
		case DataOneofCase.TotalTopUpActivityInfo:
			if (TotalTopUpActivityInfo == null)
			{
				TotalTopUpActivityInfo = new TotalTopUpActivityInfo();
			}
			TotalTopUpActivityInfo.MergeFrom(other.TotalTopUpActivityInfo);
			break;
		case DataOneofCase.MotorFightActivityPb:
			if (MotorFightActivityPb == null)
			{
				MotorFightActivityPb = new MotorFightActivityPb();
			}
			MotorFightActivityPb.MergeFrom(other.MotorFightActivityPb);
			break;
		case DataOneofCase.H5ViewActivityData:
			if (H5ViewActivityData == null)
			{
				H5ViewActivityData = new H5ViewActivityData();
			}
			H5ViewActivityData.MergeFrom(other.H5ViewActivityData);
			break;
		case DataOneofCase.SkinRewardActivityData:
			if (SkinRewardActivityData == null)
			{
				SkinRewardActivityData = new SkinRewardActivityData();
			}
			SkinRewardActivityData.MergeFrom(other.SkinRewardActivityData);
			break;
		case DataOneofCase.EncircleActivityPb:
			if (EncircleActivityPb == null)
			{
				EncircleActivityPb = new EncircleActivityPb();
			}
			EncircleActivityPb.MergeFrom(other.EncircleActivityPb);
			break;
		case DataOneofCase.MotorDevelopActivityData:
			if (MotorDevelopActivityData == null)
			{
				MotorDevelopActivityData = new MotorDevelopActivityData();
			}
			MotorDevelopActivityData.MergeFrom(other.MotorDevelopActivityData);
			break;
		case DataOneofCase.FlagChallengeActivityInfo:
			if (FlagChallengeActivityInfo == null)
			{
				FlagChallengeActivityInfo = new FlagChallengeActivityInfo();
			}
			FlagChallengeActivityInfo.MergeFrom(other.FlagChallengeActivityInfo);
			break;
		case DataOneofCase.FeiXuePreheatActivityInfo:
			if (FeiXuePreheatActivityInfo == null)
			{
				FeiXuePreheatActivityInfo = new FeiXuePreheatActivityInfo();
			}
			FeiXuePreheatActivityInfo.MergeFrom(other.FeiXuePreheatActivityInfo);
			break;
		case DataOneofCase.RhythmActivityPb:
			if (RhythmActivityPb == null)
			{
				RhythmActivityPb = new RhythmActivityPb();
			}
			RhythmActivityPb.MergeFrom(other.RhythmActivityPb);
			break;
		case DataOneofCase.DropCatchActivityInfo:
			if (DropCatchActivityInfo == null)
			{
				DropCatchActivityInfo = new DropCatchActivityInfo();
			}
			DropCatchActivityInfo.MergeFrom(other.DropCatchActivityInfo);
			break;
		case DataOneofCase.TetrisActivityInfo:
			if (TetrisActivityInfo == null)
			{
				TetrisActivityInfo = new TetrisActivityInfo();
			}
			TetrisActivityInfo.MergeFrom(other.TetrisActivityInfo);
			break;
		case DataOneofCase.PinballActivityData:
			if (PinballActivityData == null)
			{
				PinballActivityData = new PinballActivityData();
			}
			PinballActivityData.MergeFrom(other.PinballActivityData);
			break;
		case DataOneofCase.BossPilingActivityInfo:
			if (BossPilingActivityInfo == null)
			{
				BossPilingActivityInfo = new BossPilingActivityInfo();
			}
			BossPilingActivityInfo.MergeFrom(other.BossPilingActivityInfo);
			break;
		case DataOneofCase.ThemeCelebration:
			if (ThemeCelebration == null)
			{
				ThemeCelebration = new ThemeCelebration();
			}
			ThemeCelebration.MergeFrom(other.ThemeCelebration);
			break;
		case DataOneofCase.WuWuWeekActivity:
			if (WuWuWeekActivity == null)
			{
				WuWuWeekActivity = new WuWuWeekActivity();
			}
			WuWuWeekActivity.MergeFrom(other.WuWuWeekActivity);
			break;
		case DataOneofCase.MotorDecalActivityData:
			if (MotorDecalActivityData == null)
			{
				MotorDecalActivityData = new MotorDecalActivityData();
			}
			MotorDecalActivityData.MergeFrom(other.MotorDecalActivityData);
			break;
		case DataOneofCase.LinkageCheckInActivityData:
			if (LinkageCheckInActivityData == null)
			{
				LinkageCheckInActivityData = new LinkageCheckInActivityData();
			}
			LinkageCheckInActivityData.MergeFrom(other.LinkageCheckInActivityData);
			break;
		case DataOneofCase.RoleGiftActivityData:
			if (RoleGiftActivityData == null)
			{
				RoleGiftActivityData = new RoleGiftActivityData();
			}
			RoleGiftActivityData.MergeFrom(other.RoleGiftActivityData);
			break;
		case DataOneofCase.KurotatoActivityData:
			if (KurotatoActivityData == null)
			{
				KurotatoActivityData = new KurotatoActivityData();
			}
			KurotatoActivityData.MergeFrom(other.KurotatoActivityData);
			break;
		case DataOneofCase.GolemCrackActivityInfo:
			if (GolemCrackActivityInfo == null)
			{
				GolemCrackActivityInfo = new GolemCrackActivityInfo();
			}
			GolemCrackActivityInfo.MergeFrom(other.GolemCrackActivityInfo);
			break;
		case DataOneofCase.EdgeRunnerActivityInfo:
			if (EdgeRunnerActivityInfo == null)
			{
				EdgeRunnerActivityInfo = new EdgeRunnerActivityInfo();
			}
			EdgeRunnerActivityInfo.MergeFrom(other.EdgeRunnerActivityInfo);
			break;
		case DataOneofCase.OnlineMotorActivityData:
			if (OnlineMotorActivityData == null)
			{
				OnlineMotorActivityData = new OnlineMotorActivityData();
			}
			OnlineMotorActivityData.MergeFrom(other.OnlineMotorActivityData);
			break;
		case DataOneofCase.RealmBetweenActivityInfo:
			if (RealmBetweenActivityInfo == null)
			{
				RealmBetweenActivityInfo = new RealmBetweenActivityInfo();
			}
			RealmBetweenActivityInfo.MergeFrom(other.RealmBetweenActivityInfo);
			break;
		case DataOneofCase.ThroughTrainSummaryActivityData:
			if (ThroughTrainSummaryActivityData == null)
			{
				ThroughTrainSummaryActivityData = new ThroughTrainSummaryActivityData();
			}
			ThroughTrainSummaryActivityData.MergeFrom(other.ThroughTrainSummaryActivityData);
			break;
		case DataOneofCase.NewbieMainActivityPb:
			if (NewbieMainActivityPb == null)
			{
				NewbieMainActivityPb = new NewbieMainActivityPb();
			}
			NewbieMainActivityPb.MergeFrom(other.NewbieMainActivityPb);
			break;
		case DataOneofCase.NewbieCourseV2ActivityPb:
			if (NewbieCourseV2ActivityPb == null)
			{
				NewbieCourseV2ActivityPb = new NewbieCourseV2ActivityPb();
			}
			NewbieCourseV2ActivityPb.MergeFrom(other.NewbieCourseV2ActivityPb);
			break;
		case DataOneofCase.NewbieAdventureV2Pb:
			if (NewbieAdventureV2Pb == null)
			{
				NewbieAdventureV2Pb = new NewbieAdventureV2Pb();
			}
			NewbieAdventureV2Pb.MergeFrom(other.NewbieAdventureV2Pb);
			break;
		case DataOneofCase.NewPlayerSupportActivityV2Pb:
			if (NewPlayerSupportActivityV2Pb == null)
			{
				NewPlayerSupportActivityV2Pb = new NewPlayerSupportActivityV2Pb();
			}
			NewPlayerSupportActivityV2Pb.MergeFrom(other.NewPlayerSupportActivityV2Pb);
			break;
		case DataOneofCase.ThroughTrainActivityData:
			if (ThroughTrainActivityData == null)
			{
				ThroughTrainActivityData = new ThroughTrainActivityData();
			}
			ThroughTrainActivityData.MergeFrom(other.ThroughTrainActivityData);
			break;
		case DataOneofCase.RoverRogueActivityData:
			if (RoverRogueActivityData == null)
			{
				RoverRogueActivityData = new RoverRogueActivityData();
			}
			RoverRogueActivityData.MergeFrom(other.RoverRogueActivityData);
			break;
		case DataOneofCase.DangoBrawlActivityInfo:
			if (DangoBrawlActivityInfo == null)
			{
				DangoBrawlActivityInfo = new DangoBrawlActivityInfo();
			}
			DangoBrawlActivityInfo.MergeFrom(other.DangoBrawlActivityInfo);
			break;
		case DataOneofCase.QingXiaoActivityInfo:
			if (QingXiaoActivityInfo == null)
			{
				QingXiaoActivityInfo = new QingXiaoActivityInfo();
			}
			QingXiaoActivityInfo.MergeFrom(other.QingXiaoActivityInfo);
			break;
		case DataOneofCase.MatchThreeActivityInfo:
			if (MatchThreeActivityInfo == null)
			{
				MatchThreeActivityInfo = new MatchThreeActivityInfo();
			}
			MatchThreeActivityInfo.MergeFrom(other.MatchThreeActivityInfo);
			break;
		case DataOneofCase.GiantActivityInfo:
			if (GiantActivityInfo == null)
			{
				GiantActivityInfo = new GiantActivityInfo();
			}
			GiantActivityInfo.MergeFrom(other.GiantActivityInfo);
			break;
		case DataOneofCase.DiceGameActivityData:
			if (DiceGameActivityData == null)
			{
				DiceGameActivityData = new DiceGameActivityData();
			}
			DiceGameActivityData.MergeFrom(other.DiceGameActivityData);
			break;
		case DataOneofCase.SolarSchoolActivityPb:
			if (SolarSchoolActivityPb == null)
			{
				SolarSchoolActivityPb = new SolarSchoolActivityPb();
			}
			SolarSchoolActivityPb.MergeFrom(other.SolarSchoolActivityPb);
			break;
		case DataOneofCase.RoleTowerActivityData:
			if (RoleTowerActivityData == null)
			{
				RoleTowerActivityData = new RoleTowerActivityData();
			}
			RoleTowerActivityData.MergeFrom(other.RoleTowerActivityData);
			break;
		case DataOneofCase.ArchipelagoActivityInfo:
			if (ArchipelagoActivityInfo == null)
			{
				ArchipelagoActivityInfo = new ArchipelagoActivityInfo();
			}
			ArchipelagoActivityInfo.MergeFrom(other.ArchipelagoActivityInfo);
			break;
		case DataOneofCase.MechaSyncActivityInfo:
			if (MechaSyncActivityInfo == null)
			{
				MechaSyncActivityInfo = new MechaSyncActivityInfo();
			}
			MechaSyncActivityInfo.MergeFrom(other.MechaSyncActivityInfo);
			break;
		case DataOneofCase.GeographActivityInfo:
			if (GeographActivityInfo == null)
			{
				GeographActivityInfo = new GeographActivityInfo();
			}
			GeographActivityInfo.MergeFrom(other.GeographActivityInfo);
			break;
		case DataOneofCase.MainlineRewardActivityInfo:
			if (MainlineRewardActivityInfo == null)
			{
				MainlineRewardActivityInfo = new MainlineRewardActivityInfo();
			}
			MainlineRewardActivityInfo.MergeFrom(other.MainlineRewardActivityInfo);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				Type = (ActivityType)input.ReadEnum();
				break;
			case 24u:
				BeginShowTime = input.ReadInt64();
				break;
			case 32u:
				EndShowTime = input.ReadInt64();
				break;
			case 40u:
				BeginOpenTime = input.ReadInt64();
				break;
			case 48u:
				EndOpenTime = input.ReadInt64();
				break;
			case 56u:
				IsUnlock = input.ReadBool();
				break;
			case 64u:
			case 66u:
				completePreQuests_.AddEntriesFrom(ref input, _repeated_completePreQuests_codec);
				break;
			case 72u:
				IsFirstOpen = input.ReadBool();
				break;
			case 82u:
			{
				ParkourActivity parkourActivity = new ParkourActivity();
				if (dataCase_ == DataOneofCase.ParkourActivity)
				{
					parkourActivity.MergeFrom(ParkourActivity);
				}
				input.ReadMessage((IMessage)(object)parkourActivity);
				ParkourActivity = parkourActivity;
				break;
			}
			case 90u:
			{
				SignActivity signActivity = new SignActivity();
				if (dataCase_ == DataOneofCase.SignActivity)
				{
					signActivity.MergeFrom(SignActivity);
				}
				input.ReadMessage((IMessage)(object)signActivity);
				SignActivity = signActivity;
				break;
			}
			case 98u:
			{
				NewBieCourseActivity newBieCourseActivity = new NewBieCourseActivity();
				if (dataCase_ == DataOneofCase.NewBieCourseActivity)
				{
					newBieCourseActivity.MergeFrom(NewBieCourseActivity);
				}
				input.ReadMessage((IMessage)(object)newBieCourseActivity);
				NewBieCourseActivity = newBieCourseActivity;
				break;
			}
			case 106u:
			{
				DoubleInstActivityReward doubleInstActivityReward = new DoubleInstActivityReward();
				if (dataCase_ == DataOneofCase.DoubleInstActivityReward)
				{
					doubleInstActivityReward.MergeFrom(DoubleInstActivityReward);
				}
				input.ReadMessage((IMessage)(object)doubleInstActivityReward);
				DoubleInstActivityReward = doubleInstActivityReward;
				break;
			}
			case 114u:
			{
				HarvestActivity harvestActivity = new HarvestActivity();
				if (dataCase_ == DataOneofCase.HarvestActivity)
				{
					harvestActivity.MergeFrom(HarvestActivity);
				}
				input.ReadMessage((IMessage)(object)harvestActivity);
				HarvestActivity = harvestActivity;
				break;
			}
			case 122u:
			{
				RoleTrialInfoActivity roleTrialInfoActivity = new RoleTrialInfoActivity();
				if (dataCase_ == DataOneofCase.RoleTrialInfoActivity)
				{
					roleTrialInfoActivity.MergeFrom(RoleTrialInfoActivity);
				}
				input.ReadMessage((IMessage)(object)roleTrialInfoActivity);
				RoleTrialInfoActivity = roleTrialInfoActivity;
				break;
			}
			case 130u:
			{
				PhantomCollectActivity phantomCollectActivity = new PhantomCollectActivity();
				if (dataCase_ == DataOneofCase.PhantomCollectActivity)
				{
					phantomCollectActivity.MergeFrom(PhantomCollectActivity);
				}
				input.ReadMessage((IMessage)(object)phantomCollectActivity);
				PhantomCollectActivity = phantomCollectActivity;
				break;
			}
			case 138u:
			{
				GatherActivityInfo gatherActivityInfo = new GatherActivityInfo();
				if (dataCase_ == DataOneofCase.GatherActivityInfo)
				{
					gatherActivityInfo.MergeFrom(GatherActivityInfo);
				}
				input.ReadMessage((IMessage)(object)gatherActivityInfo);
				GatherActivityInfo = gatherActivityInfo;
				break;
			}
			case 146u:
			{
				DailyAdventureActivityData dailyAdventureActivityData = new DailyAdventureActivityData();
				if (dataCase_ == DataOneofCase.DailyAdventureActivityData)
				{
					dailyAdventureActivityData.MergeFrom(DailyAdventureActivityData);
				}
				input.ReadMessage((IMessage)(object)dailyAdventureActivityData);
				DailyAdventureActivityData = dailyAdventureActivityData;
				break;
			}
			case 154u:
			{
				RoguelikeActivityData roguelikeActivityData = new RoguelikeActivityData();
				if (dataCase_ == DataOneofCase.RoguelikeActivityData)
				{
					roguelikeActivityData.MergeFrom(RoguelikeActivityData);
				}
				input.ReadMessage((IMessage)(object)roguelikeActivityData);
				RoguelikeActivityData = roguelikeActivityData;
				break;
			}
			case 162u:
			{
				LongShanActivity longShanActivity = new LongShanActivity();
				if (dataCase_ == DataOneofCase.LongShanActivityData)
				{
					longShanActivity.MergeFrom(LongShanActivityData);
				}
				input.ReadMessage((IMessage)(object)longShanActivity);
				LongShanActivityData = longShanActivity;
				break;
			}
			case 170u:
			{
				TurntableActivityData turntableActivityData = new TurntableActivityData();
				if (dataCase_ == DataOneofCase.TurntableActivityData)
				{
					turntableActivityData.MergeFrom(TurntableActivityData);
				}
				input.ReadMessage((IMessage)(object)turntableActivityData);
				TurntableActivityData = turntableActivityData;
				break;
			}
			case 178u:
			{
				BossRushActivityData bossRushActivityData = new BossRushActivityData();
				if (dataCase_ == DataOneofCase.BossRushActivityData)
				{
					bossRushActivityData.MergeFrom(BossRushActivityData);
				}
				input.ReadMessage((IMessage)(object)bossRushActivityData);
				BossRushActivityData = bossRushActivityData;
				break;
			}
			case 186u:
			{
				ActivityTaskData activityTaskData = new ActivityTaskData();
				if (dataCase_ == DataOneofCase.TrackMoonActivityTaskData)
				{
					activityTaskData.MergeFrom(TrackMoonActivityTaskData);
				}
				input.ReadMessage((IMessage)(object)activityTaskData);
				TrackMoonActivityTaskData = activityTaskData;
				break;
			}
			case 194u:
			{
				TimePointRewardActivityData timePointRewardActivityData = new TimePointRewardActivityData();
				if (dataCase_ == DataOneofCase.TimePointRewardActivityData)
				{
					timePointRewardActivityData.MergeFrom(TimePointRewardActivityData);
				}
				input.ReadMessage((IMessage)(object)timePointRewardActivityData);
				TimePointRewardActivityData = timePointRewardActivityData;
				break;
			}
			case 202u:
			{
				TowerDefenceActivityInfo towerDefenceActivityInfo = new TowerDefenceActivityInfo();
				if (dataCase_ == DataOneofCase.TowerDefenceActivityData)
				{
					towerDefenceActivityInfo.MergeFrom(TowerDefenceActivityData);
				}
				input.ReadMessage((IMessage)(object)towerDefenceActivityInfo);
				TowerDefenceActivityData = towerDefenceActivityInfo;
				break;
			}
			case 210u:
			{
				CircumFluenceData circumFluenceData = new CircumFluenceData();
				if (dataCase_ == DataOneofCase.CircumFluenceTaskData)
				{
					circumFluenceData.MergeFrom(CircumFluenceTaskData);
				}
				input.ReadMessage((IMessage)(object)circumFluenceData);
				CircumFluenceTaskData = circumFluenceData;
				break;
			}
			case 218u:
			{
				TraceMoonPhaseData traceMoonPhaseData = new TraceMoonPhaseData();
				if (dataCase_ == DataOneofCase.TraceMoonPhaseData)
				{
					traceMoonPhaseData.MergeFrom(TraceMoonPhaseData);
				}
				input.ReadMessage((IMessage)(object)traceMoonPhaseData);
				TraceMoonPhaseData = traceMoonPhaseData;
				break;
			}
			case 226u:
			{
				CorniceMeetingData corniceMeetingData = new CorniceMeetingData();
				if (dataCase_ == DataOneofCase.CorniceMeetingData)
				{
					corniceMeetingData.MergeFrom(CorniceMeetingData);
				}
				input.ReadMessage((IMessage)(object)corniceMeetingData);
				CorniceMeetingData = corniceMeetingData;
				break;
			}
			case 234u:
			{
				RiskHarvestActivityInfo riskHarvestActivityInfo = new RiskHarvestActivityInfo();
				if (dataCase_ == DataOneofCase.RiskHarvestActivityInfo)
				{
					riskHarvestActivityInfo.MergeFrom(RiskHarvestActivityInfo);
				}
				input.ReadMessage((IMessage)(object)riskHarvestActivityInfo);
				RiskHarvestActivityInfo = riskHarvestActivityInfo;
				break;
			}
			case 240u:
			case 242u:
				finishConditions_.AddEntriesFrom(ref input, _repeated_finishConditions_codec);
				break;
			case 250u:
			{
				BlackCoastThemeActivity blackCoastThemeActivity = new BlackCoastThemeActivity();
				if (dataCase_ == DataOneofCase.BlackCoastThemeActivityData)
				{
					blackCoastThemeActivity.MergeFrom(BlackCoastThemeActivityData);
				}
				input.ReadMessage((IMessage)(object)blackCoastThemeActivity);
				BlackCoastThemeActivityData = blackCoastThemeActivity;
				break;
			}
			case 258u:
			{
				RogueWhiteCatData rogueWhiteCatData = new RogueWhiteCatData();
				if (dataCase_ == DataOneofCase.RogueWhiteCatData)
				{
					rogueWhiteCatData.MergeFrom(RogueWhiteCatData);
				}
				input.ReadMessage((IMessage)(object)rogueWhiteCatData);
				RogueWhiteCatData = rogueWhiteCatData;
				break;
			}
			case 264u:
				ActivityOpenType = (ActivityOpenType)input.ReadEnum();
				break;
			case 274u:
			{
				ScratchCardActivityInfo scratchCardActivityInfo = new ScratchCardActivityInfo();
				if (dataCase_ == DataOneofCase.ScratchCardActivityInfo)
				{
					scratchCardActivityInfo.MergeFrom(ScratchCardActivityInfo);
				}
				input.ReadMessage((IMessage)(object)scratchCardActivityInfo);
				ScratchCardActivityInfo = scratchCardActivityInfo;
				break;
			}
			case 282u:
			{
				PreheatSignActivityInfo preheatSignActivityInfo = new PreheatSignActivityInfo();
				if (dataCase_ == DataOneofCase.PreheatSignActivityInfo)
				{
					preheatSignActivityInfo.MergeFrom(PreheatSignActivityInfo);
				}
				input.ReadMessage((IMessage)(object)preheatSignActivityInfo);
				PreheatSignActivityInfo = preheatSignActivityInfo;
				break;
			}
			case 290u:
			{
				MowTowerActivityInfo mowTowerActivityInfo = new MowTowerActivityInfo();
				if (dataCase_ == DataOneofCase.MowTowerActivityInfo)
				{
					mowTowerActivityInfo.MergeFrom(MowTowerActivityInfo);
				}
				input.ReadMessage((IMessage)(object)mowTowerActivityInfo);
				MowTowerActivityInfo = mowTowerActivityInfo;
				break;
			}
			case 298u:
			{
				FarmGoldInfo farmGoldInfo = new FarmGoldInfo();
				if (dataCase_ == DataOneofCase.FarmGoldInfo)
				{
					farmGoldInfo.MergeFrom(FarmGoldInfo);
				}
				input.ReadMessage((IMessage)(object)farmGoldInfo);
				FarmGoldInfo = farmGoldInfo;
				break;
			}
			case 306u:
			{
				SpringSignInfo springSignInfo = new SpringSignInfo();
				if (dataCase_ == DataOneofCase.SpringSignInfo)
				{
					springSignInfo.MergeFrom(SpringSignInfo);
				}
				input.ReadMessage((IMessage)(object)springSignInfo);
				SpringSignInfo = springSignInfo;
				break;
			}
			case 314u:
			{
				MapTravelActivityInfo mapTravelActivityInfo = new MapTravelActivityInfo();
				if (dataCase_ == DataOneofCase.MapTravelActivityInfo)
				{
					mapTravelActivityInfo.MergeFrom(MapTravelActivityInfo);
				}
				input.ReadMessage((IMessage)(object)mapTravelActivityInfo);
				MapTravelActivityInfo = mapTravelActivityInfo;
				break;
			}
			case 322u:
			{
				RoleSkinTrialInfoActivity roleSkinTrialInfoActivity = new RoleSkinTrialInfoActivity();
				if (dataCase_ == DataOneofCase.RoleSkinTrialInfoActivity)
				{
					roleSkinTrialInfoActivity.MergeFrom(RoleSkinTrialInfoActivity);
				}
				input.ReadMessage((IMessage)(object)roleSkinTrialInfoActivity);
				RoleSkinTrialInfoActivity = roleSkinTrialInfoActivity;
				break;
			}
			case 330u:
			{
				FishingActivityInfo fishingActivityInfo = new FishingActivityInfo();
				if (dataCase_ == DataOneofCase.FishingActivityInfo)
				{
					fishingActivityInfo.MergeFrom(FishingActivityInfo);
				}
				input.ReadMessage((IMessage)(object)fishingActivityInfo);
				FishingActivityInfo = fishingActivityInfo;
				break;
			}
			case 336u:
				CanPreOpen = input.ReadBool();
				break;
			case 346u:
			{
				RogueWeeklyData rogueWeeklyData = new RogueWeeklyData();
				if (dataCase_ == DataOneofCase.RogueWeeklyData)
				{
					rogueWeeklyData.MergeFrom(RogueWeeklyData);
				}
				input.ReadMessage((IMessage)(object)rogueWeeklyData);
				RogueWeeklyData = rogueWeeklyData;
				break;
			}
			case 354u:
			{
				TeamParkourLevelActivityInfo teamParkourLevelActivityInfo = new TeamParkourLevelActivityInfo();
				if (dataCase_ == DataOneofCase.TeamParkourLevelActivityInfo)
				{
					teamParkourLevelActivityInfo.MergeFrom(TeamParkourLevelActivityInfo);
				}
				input.ReadMessage((IMessage)(object)teamParkourLevelActivityInfo);
				TeamParkourLevelActivityInfo = teamParkourLevelActivityInfo;
				break;
			}
			case 362u:
			{
				BabelActivityInfo babelActivityInfo = new BabelActivityInfo();
				if (dataCase_ == DataOneofCase.BabelActivityInfo)
				{
					babelActivityInfo.MergeFrom(BabelActivityInfo);
				}
				input.ReadMessage((IMessage)(object)babelActivityInfo);
				BabelActivityInfo = babelActivityInfo;
				break;
			}
			case 370u:
			{
				RacingBetsActivityData racingBetsActivityData = new RacingBetsActivityData();
				if (dataCase_ == DataOneofCase.RacingBetsData)
				{
					racingBetsActivityData.MergeFrom(RacingBetsData);
				}
				input.ReadMessage((IMessage)(object)racingBetsActivityData);
				RacingBetsData = racingBetsActivityData;
				break;
			}
			case 378u:
			{
				ExploreActivityInfo exploreActivityInfo = new ExploreActivityInfo();
				if (dataCase_ == DataOneofCase.ExploreActivityInfo)
				{
					exploreActivityInfo.MergeFrom(ExploreActivityInfo);
				}
				input.ReadMessage((IMessage)(object)exploreActivityInfo);
				ExploreActivityInfo = exploreActivityInfo;
				break;
			}
			case 386u:
			{
				RogueResActivityData rogueResActivityData = new RogueResActivityData();
				if (dataCase_ == DataOneofCase.RogueResActivityData)
				{
					rogueResActivityData.MergeFrom(RogueResActivityData);
				}
				input.ReadMessage((IMessage)(object)rogueResActivityData);
				RogueResActivityData = rogueResActivityData;
				break;
			}
			case 394u:
			{
				AvignonActivityInfo avignonActivityInfo = new AvignonActivityInfo();
				if (dataCase_ == DataOneofCase.AvignonActivityInfo)
				{
					avignonActivityInfo.MergeFrom(AvignonActivityInfo);
				}
				input.ReadMessage((IMessage)(object)avignonActivityInfo);
				AvignonActivityInfo = avignonActivityInfo;
				break;
			}
			case 402u:
			{
				AbyssInfo abyssInfo = new AbyssInfo();
				if (dataCase_ == DataOneofCase.AbyssInfo)
				{
					abyssInfo.MergeFrom(AbyssInfo);
				}
				input.ReadMessage((IMessage)(object)abyssInfo);
				AbyssInfo = abyssInfo;
				break;
			}
			case 410u:
			{
				H5CircumFluenceActivityData h5CircumFluenceActivityData = new H5CircumFluenceActivityData();
				if (dataCase_ == DataOneofCase.H5CircumFluenceData)
				{
					h5CircumFluenceActivityData.MergeFrom(H5CircumFluenceData);
				}
				input.ReadMessage((IMessage)(object)h5CircumFluenceActivityData);
				H5CircumFluenceData = h5CircumFluenceActivityData;
				break;
			}
			case 418u:
			{
				DangoMonopolyActivityPbData dangoMonopolyActivityPbData = new DangoMonopolyActivityPbData();
				if (dataCase_ == DataOneofCase.DangoMonopolyActivityData)
				{
					dangoMonopolyActivityPbData.MergeFrom(DangoMonopolyActivityData);
				}
				input.ReadMessage((IMessage)(object)dangoMonopolyActivityPbData);
				DangoMonopolyActivityData = dangoMonopolyActivityPbData;
				break;
			}
			case 426u:
			{
				CiacconaActivityPbData ciacconaActivityPbData = new CiacconaActivityPbData();
				if (dataCase_ == DataOneofCase.CiacconaActivityPbData)
				{
					ciacconaActivityPbData.MergeFrom(CiacconaActivityPbData);
				}
				input.ReadMessage((IMessage)(object)ciacconaActivityPbData);
				CiacconaActivityPbData = ciacconaActivityPbData;
				break;
			}
			case 434u:
			{
				ActivityLinkageData activityLinkageData = new ActivityLinkageData();
				if (dataCase_ == DataOneofCase.ActivityLinkageData)
				{
					activityLinkageData.MergeFrom(ActivityLinkageData);
				}
				input.ReadMessage((IMessage)(object)activityLinkageData);
				ActivityLinkageData = activityLinkageData;
				break;
			}
			case 442u:
			{
				RegressData regressData = new RegressData();
				if (dataCase_ == DataOneofCase.RegressData)
				{
					regressData.MergeFrom(RegressData);
				}
				input.ReadMessage((IMessage)(object)regressData);
				RegressData = regressData;
				break;
			}
			case 450u:
			{
				ConsumptiveActivityInfo consumptiveActivityInfo = new ConsumptiveActivityInfo();
				if (dataCase_ == DataOneofCase.ConsumptiveActivityInfo)
				{
					consumptiveActivityInfo.MergeFrom(ConsumptiveActivityInfo);
				}
				input.ReadMessage((IMessage)(object)consumptiveActivityInfo);
				ConsumptiveActivityInfo = consumptiveActivityInfo;
				break;
			}
			case 458u:
			{
				PhantomBattleActivityInfo phantomBattleActivityInfo2 = new PhantomBattleActivityInfo();
				if (dataCase_ == DataOneofCase.PhantomBattleActivityInfo)
				{
					phantomBattleActivityInfo2.MergeFrom(PhantomBattleActivityInfo);
				}
				input.ReadMessage((IMessage)(object)phantomBattleActivityInfo2);
				PhantomBattleActivityInfo = phantomBattleActivityInfo2;
				break;
			}
			case 466u:
			{
				NewbieCarnivalData newbieCarnivalData = new NewbieCarnivalData();
				if (dataCase_ == DataOneofCase.NewbieCarnivalData)
				{
					newbieCarnivalData.MergeFrom(NewbieCarnivalData);
				}
				input.ReadMessage((IMessage)(object)newbieCarnivalData);
				NewbieCarnivalData = newbieCarnivalData;
				break;
			}
			case 474u:
			{
				MoraleActivityData moraleActivityData = new MoraleActivityData();
				if (dataCase_ == DataOneofCase.MoraleActivityData)
				{
					moraleActivityData.MergeFrom(MoraleActivityData);
				}
				input.ReadMessage((IMessage)(object)moraleActivityData);
				MoraleActivityData = moraleActivityData;
				break;
			}
			case 482u:
			{
				FloroRanchActivityData floroRanchActivityData = new FloroRanchActivityData();
				if (dataCase_ == DataOneofCase.FloroRanchActivityData)
				{
					floroRanchActivityData.MergeFrom(FloroRanchActivityData);
				}
				input.ReadMessage((IMessage)(object)floroRanchActivityData);
				FloroRanchActivityData = floroRanchActivityData;
				break;
			}
			case 490u:
			{
				LifePointChallengeActivityData lifePointChallengeActivityData = new LifePointChallengeActivityData();
				if (dataCase_ == DataOneofCase.LifePointChallenge)
				{
					lifePointChallengeActivityData.MergeFrom(LifePointChallenge);
				}
				input.ReadMessage((IMessage)(object)lifePointChallengeActivityData);
				LifePointChallenge = lifePointChallengeActivityData;
				break;
			}
			case 498u:
			{
				TrapDefenseActivityInfo trapDefenseActivityInfo = new TrapDefenseActivityInfo();
				if (dataCase_ == DataOneofCase.TrapDefenseActivityInfo)
				{
					trapDefenseActivityInfo.MergeFrom(TrapDefenseActivityInfo);
				}
				input.ReadMessage((IMessage)(object)trapDefenseActivityInfo);
				TrapDefenseActivityInfo = trapDefenseActivityInfo;
				break;
			}
			case 506u:
			{
				FunPlayActivityInfo funPlayActivityInfo = new FunPlayActivityInfo();
				if (dataCase_ == DataOneofCase.FunPlayActivityInfo)
				{
					funPlayActivityInfo.MergeFrom(FunPlayActivityInfo);
				}
				input.ReadMessage((IMessage)(object)funPlayActivityInfo);
				FunPlayActivityInfo = funPlayActivityInfo;
				break;
			}
			case 514u:
			{
				JinzhouFlyData jinzhouFlyData = new JinzhouFlyData();
				if (dataCase_ == DataOneofCase.JinzhouFlyData)
				{
					jinzhouFlyData.MergeFrom(JinzhouFlyData);
				}
				input.ReadMessage((IMessage)(object)jinzhouFlyData);
				JinzhouFlyData = jinzhouFlyData;
				break;
			}
			case 522u:
			{
				LineCrossActivityData lineCrossActivityData = new LineCrossActivityData();
				if (dataCase_ == DataOneofCase.LineCrossActivityData)
				{
					lineCrossActivityData.MergeFrom(LineCrossActivityData);
				}
				input.ReadMessage((IMessage)(object)lineCrossActivityData);
				LineCrossActivityData = lineCrossActivityData;
				break;
			}
			case 530u:
			{
				MoonPhaseActivityData moonPhaseActivityData = new MoonPhaseActivityData();
				if (dataCase_ == DataOneofCase.MoonPhaseActivityData)
				{
					moonPhaseActivityData.MergeFrom(MoonPhaseActivityData);
				}
				input.ReadMessage((IMessage)(object)moonPhaseActivityData);
				MoonPhaseActivityData = moonPhaseActivityData;
				break;
			}
			case 536u:
				LimitBeginTime = input.ReadInt64();
				break;
			case 544u:
				LimitEndTime = input.ReadInt64();
				break;
			case 552u:
				LimitRewardBeginTime = input.ReadInt64();
				break;
			case 560u:
				LimitRewardEndTime = input.ReadInt64();
				break;
			case 570u:
			{
				HonamiStoryActivityInfo honamiStoryActivityInfo = new HonamiStoryActivityInfo();
				if (dataCase_ == DataOneofCase.HonamiStoryActivityInfo)
				{
					honamiStoryActivityInfo.MergeFrom(HonamiStoryActivityInfo);
				}
				input.ReadMessage((IMessage)(object)honamiStoryActivityInfo);
				HonamiStoryActivityInfo = honamiStoryActivityInfo;
				break;
			}
			case 578u:
			{
				PhotoFightActivityPb photoFightActivityPb = new PhotoFightActivityPb();
				if (dataCase_ == DataOneofCase.PhotoFightActivityData)
				{
					photoFightActivityPb.MergeFrom(PhotoFightActivityData);
				}
				input.ReadMessage((IMessage)(object)photoFightActivityPb);
				PhotoFightActivityData = photoFightActivityPb;
				break;
			}
			case 586u:
			{
				SurvivorsActivityData survivorsActivityData = new SurvivorsActivityData();
				if (dataCase_ == DataOneofCase.SurvivorsActivityData)
				{
					survivorsActivityData.MergeFrom(SurvivorsActivityData);
				}
				input.ReadMessage((IMessage)(object)survivorsActivityData);
				SurvivorsActivityData = survivorsActivityData;
				break;
			}
			case 594u:
			{
				WuWuKujiActivityPb wuWuKujiActivityPb = new WuWuKujiActivityPb();
				if (dataCase_ == DataOneofCase.WuWuKujiActivityInfo)
				{
					wuWuKujiActivityPb.MergeFrom(WuWuKujiActivityInfo);
				}
				input.ReadMessage((IMessage)(object)wuWuKujiActivityPb);
				WuWuKujiActivityInfo = wuWuKujiActivityPb;
				break;
			}
			case 602u:
			{
				AdvertisingPageData advertisingPageData = new AdvertisingPageData();
				if (dataCase_ == DataOneofCase.AdvertisingPageInfo)
				{
					advertisingPageData.MergeFrom(AdvertisingPageInfo);
				}
				input.ReadMessage((IMessage)(object)advertisingPageData);
				AdvertisingPageInfo = advertisingPageData;
				break;
			}
			case 610u:
			{
				ArtemisActivityInfo artemisActivityInfo = new ArtemisActivityInfo();
				if (dataCase_ == DataOneofCase.ArtemisActivityInfo)
				{
					artemisActivityInfo.MergeFrom(ArtemisActivityInfo);
				}
				input.ReadMessage((IMessage)(object)artemisActivityInfo);
				ArtemisActivityInfo = artemisActivityInfo;
				break;
			}
			case 618u:
			{
				RoleCoopActivityData roleCoopActivityData = new RoleCoopActivityData();
				if (dataCase_ == DataOneofCase.RoleCoopActivityData)
				{
					roleCoopActivityData.MergeFrom(RoleCoopActivityData);
				}
				input.ReadMessage((IMessage)(object)roleCoopActivityData);
				RoleCoopActivityData = roleCoopActivityData;
				break;
			}
			case 626u:
			{
				MotorCycleIpActivityData motorCycleIpActivityData = new MotorCycleIpActivityData();
				if (dataCase_ == DataOneofCase.MotorCycleIpActivityData)
				{
					motorCycleIpActivityData.MergeFrom(MotorCycleIpActivityData);
				}
				input.ReadMessage((IMessage)(object)motorCycleIpActivityData);
				MotorCycleIpActivityData = motorCycleIpActivityData;
				break;
			}
			case 634u:
			{
				PhantomBattleActivityInfo phantomBattleActivityInfo = new PhantomBattleActivityInfo();
				if (dataCase_ == DataOneofCase.PhantomBattleRecordActivityInfo)
				{
					phantomBattleActivityInfo.MergeFrom(PhantomBattleRecordActivityInfo);
				}
				input.ReadMessage((IMessage)(object)phantomBattleActivityInfo);
				PhantomBattleRecordActivityInfo = phantomBattleActivityInfo;
				break;
			}
			case 642u:
			{
				InfrThemeActivityPb infrThemeActivityPb = new InfrThemeActivityPb();
				if (dataCase_ == DataOneofCase.InfrThemeActivityPb)
				{
					infrThemeActivityPb.MergeFrom(InfrThemeActivityPb);
				}
				input.ReadMessage((IMessage)(object)infrThemeActivityPb);
				InfrThemeActivityPb = infrThemeActivityPb;
				break;
			}
			case 650u:
			{
				RoadBookActivityInfo roadBookActivityInfo = new RoadBookActivityInfo();
				if (dataCase_ == DataOneofCase.RoadBookActivityInfo)
				{
					roadBookActivityInfo.MergeFrom(RoadBookActivityInfo);
				}
				input.ReadMessage((IMessage)(object)roadBookActivityInfo);
				RoadBookActivityInfo = roadBookActivityInfo;
				break;
			}
			case 658u:
			{
				PhantomBattleGuideActivity phantomBattleGuideActivity = new PhantomBattleGuideActivity();
				if (dataCase_ == DataOneofCase.PhantomBattleGuideActivity)
				{
					phantomBattleGuideActivity.MergeFrom(PhantomBattleGuideActivity);
				}
				input.ReadMessage((IMessage)(object)phantomBattleGuideActivity);
				PhantomBattleGuideActivity = phantomBattleGuideActivity;
				break;
			}
			case 666u:
			{
				NewTowerClimbingActivityData newTowerClimbingActivityData = new NewTowerClimbingActivityData();
				if (dataCase_ == DataOneofCase.NewTowerClimbingActivityData)
				{
					newTowerClimbingActivityData.MergeFrom(NewTowerClimbingActivityData);
				}
				input.ReadMessage((IMessage)(object)newTowerClimbingActivityData);
				NewTowerClimbingActivityData = newTowerClimbingActivityData;
				break;
			}
			case 674u:
			{
				NewPlayerSupportActivityData newPlayerSupportActivityData = new NewPlayerSupportActivityData();
				if (dataCase_ == DataOneofCase.NewPlayerSupportActivityData)
				{
					newPlayerSupportActivityData.MergeFrom(NewPlayerSupportActivityData);
				}
				input.ReadMessage((IMessage)(object)newPlayerSupportActivityData);
				NewPlayerSupportActivityData = newPlayerSupportActivityData;
				break;
			}
			case 682u:
			{
				MotorParkourActivityInfo motorParkourActivityInfo = new MotorParkourActivityInfo();
				if (dataCase_ == DataOneofCase.MotorParkourActivityInfo)
				{
					motorParkourActivityInfo.MergeFrom(MotorParkourActivityInfo);
				}
				input.ReadMessage((IMessage)(object)motorParkourActivityInfo);
				MotorParkourActivityInfo = motorParkourActivityInfo;
				break;
			}
			case 690u:
			{
				SpringFestivalActivityInfo springFestivalActivityInfo = new SpringFestivalActivityInfo();
				if (dataCase_ == DataOneofCase.SpringFestivalActivityInfo)
				{
					springFestivalActivityInfo.MergeFrom(SpringFestivalActivityInfo);
				}
				input.ReadMessage((IMessage)(object)springFestivalActivityInfo);
				SpringFestivalActivityInfo = springFestivalActivityInfo;
				break;
			}
			case 698u:
			{
				TotalTopUpActivityInfo totalTopUpActivityInfo = new TotalTopUpActivityInfo();
				if (dataCase_ == DataOneofCase.TotalTopUpActivityInfo)
				{
					totalTopUpActivityInfo.MergeFrom(TotalTopUpActivityInfo);
				}
				input.ReadMessage((IMessage)(object)totalTopUpActivityInfo);
				TotalTopUpActivityInfo = totalTopUpActivityInfo;
				break;
			}
			case 706u:
			{
				MotorFightActivityPb motorFightActivityPb = new MotorFightActivityPb();
				if (dataCase_ == DataOneofCase.MotorFightActivityPb)
				{
					motorFightActivityPb.MergeFrom(MotorFightActivityPb);
				}
				input.ReadMessage((IMessage)(object)motorFightActivityPb);
				MotorFightActivityPb = motorFightActivityPb;
				break;
			}
			case 714u:
			{
				H5ViewActivityData h5ViewActivityData = new H5ViewActivityData();
				if (dataCase_ == DataOneofCase.H5ViewActivityData)
				{
					h5ViewActivityData.MergeFrom(H5ViewActivityData);
				}
				input.ReadMessage((IMessage)(object)h5ViewActivityData);
				H5ViewActivityData = h5ViewActivityData;
				break;
			}
			case 722u:
			{
				SkinRewardActivityData skinRewardActivityData = new SkinRewardActivityData();
				if (dataCase_ == DataOneofCase.SkinRewardActivityData)
				{
					skinRewardActivityData.MergeFrom(SkinRewardActivityData);
				}
				input.ReadMessage((IMessage)(object)skinRewardActivityData);
				SkinRewardActivityData = skinRewardActivityData;
				break;
			}
			case 730u:
			{
				EncircleActivityPb encircleActivityPb = new EncircleActivityPb();
				if (dataCase_ == DataOneofCase.EncircleActivityPb)
				{
					encircleActivityPb.MergeFrom(EncircleActivityPb);
				}
				input.ReadMessage((IMessage)(object)encircleActivityPb);
				EncircleActivityPb = encircleActivityPb;
				break;
			}
			case 738u:
			{
				MotorDevelopActivityData motorDevelopActivityData = new MotorDevelopActivityData();
				if (dataCase_ == DataOneofCase.MotorDevelopActivityData)
				{
					motorDevelopActivityData.MergeFrom(MotorDevelopActivityData);
				}
				input.ReadMessage((IMessage)(object)motorDevelopActivityData);
				MotorDevelopActivityData = motorDevelopActivityData;
				break;
			}
			case 746u:
			{
				FlagChallengeActivityInfo flagChallengeActivityInfo = new FlagChallengeActivityInfo();
				if (dataCase_ == DataOneofCase.FlagChallengeActivityInfo)
				{
					flagChallengeActivityInfo.MergeFrom(FlagChallengeActivityInfo);
				}
				input.ReadMessage((IMessage)(object)flagChallengeActivityInfo);
				FlagChallengeActivityInfo = flagChallengeActivityInfo;
				break;
			}
			case 754u:
			{
				FeiXuePreheatActivityInfo feiXuePreheatActivityInfo = new FeiXuePreheatActivityInfo();
				if (dataCase_ == DataOneofCase.FeiXuePreheatActivityInfo)
				{
					feiXuePreheatActivityInfo.MergeFrom(FeiXuePreheatActivityInfo);
				}
				input.ReadMessage((IMessage)(object)feiXuePreheatActivityInfo);
				FeiXuePreheatActivityInfo = feiXuePreheatActivityInfo;
				break;
			}
			case 762u:
			{
				RhythmActivityPb rhythmActivityPb = new RhythmActivityPb();
				if (dataCase_ == DataOneofCase.RhythmActivityPb)
				{
					rhythmActivityPb.MergeFrom(RhythmActivityPb);
				}
				input.ReadMessage((IMessage)(object)rhythmActivityPb);
				RhythmActivityPb = rhythmActivityPb;
				break;
			}
			case 770u:
			{
				DropCatchActivityInfo dropCatchActivityInfo = new DropCatchActivityInfo();
				if (dataCase_ == DataOneofCase.DropCatchActivityInfo)
				{
					dropCatchActivityInfo.MergeFrom(DropCatchActivityInfo);
				}
				input.ReadMessage((IMessage)(object)dropCatchActivityInfo);
				DropCatchActivityInfo = dropCatchActivityInfo;
				break;
			}
			case 778u:
			{
				TetrisActivityInfo tetrisActivityInfo = new TetrisActivityInfo();
				if (dataCase_ == DataOneofCase.TetrisActivityInfo)
				{
					tetrisActivityInfo.MergeFrom(TetrisActivityInfo);
				}
				input.ReadMessage((IMessage)(object)tetrisActivityInfo);
				TetrisActivityInfo = tetrisActivityInfo;
				break;
			}
			case 786u:
			{
				PinballActivityData pinballActivityData = new PinballActivityData();
				if (dataCase_ == DataOneofCase.PinballActivityData)
				{
					pinballActivityData.MergeFrom(PinballActivityData);
				}
				input.ReadMessage((IMessage)(object)pinballActivityData);
				PinballActivityData = pinballActivityData;
				break;
			}
			case 794u:
			{
				BossPilingActivityInfo bossPilingActivityInfo = new BossPilingActivityInfo();
				if (dataCase_ == DataOneofCase.BossPilingActivityInfo)
				{
					bossPilingActivityInfo.MergeFrom(BossPilingActivityInfo);
				}
				input.ReadMessage((IMessage)(object)bossPilingActivityInfo);
				BossPilingActivityInfo = bossPilingActivityInfo;
				break;
			}
			case 802u:
			{
				ThemeCelebration themeCelebration = new ThemeCelebration();
				if (dataCase_ == DataOneofCase.ThemeCelebration)
				{
					themeCelebration.MergeFrom(ThemeCelebration);
				}
				input.ReadMessage((IMessage)(object)themeCelebration);
				ThemeCelebration = themeCelebration;
				break;
			}
			case 810u:
			{
				WuWuWeekActivity wuWuWeekActivity = new WuWuWeekActivity();
				if (dataCase_ == DataOneofCase.WuWuWeekActivity)
				{
					wuWuWeekActivity.MergeFrom(WuWuWeekActivity);
				}
				input.ReadMessage((IMessage)(object)wuWuWeekActivity);
				WuWuWeekActivity = wuWuWeekActivity;
				break;
			}
			case 818u:
			{
				MotorDecalActivityData motorDecalActivityData = new MotorDecalActivityData();
				if (dataCase_ == DataOneofCase.MotorDecalActivityData)
				{
					motorDecalActivityData.MergeFrom(MotorDecalActivityData);
				}
				input.ReadMessage((IMessage)(object)motorDecalActivityData);
				MotorDecalActivityData = motorDecalActivityData;
				break;
			}
			case 826u:
			{
				LinkageCheckInActivityData linkageCheckInActivityData = new LinkageCheckInActivityData();
				if (dataCase_ == DataOneofCase.LinkageCheckInActivityData)
				{
					linkageCheckInActivityData.MergeFrom(LinkageCheckInActivityData);
				}
				input.ReadMessage((IMessage)(object)linkageCheckInActivityData);
				LinkageCheckInActivityData = linkageCheckInActivityData;
				break;
			}
			case 834u:
			{
				RoleGiftActivityData roleGiftActivityData = new RoleGiftActivityData();
				if (dataCase_ == DataOneofCase.RoleGiftActivityData)
				{
					roleGiftActivityData.MergeFrom(RoleGiftActivityData);
				}
				input.ReadMessage((IMessage)(object)roleGiftActivityData);
				RoleGiftActivityData = roleGiftActivityData;
				break;
			}
			case 842u:
			{
				KurotatoActivityData kurotatoActivityData = new KurotatoActivityData();
				if (dataCase_ == DataOneofCase.KurotatoActivityData)
				{
					kurotatoActivityData.MergeFrom(KurotatoActivityData);
				}
				input.ReadMessage((IMessage)(object)kurotatoActivityData);
				KurotatoActivityData = kurotatoActivityData;
				break;
			}
			case 850u:
			{
				GolemCrackActivityInfo golemCrackActivityInfo = new GolemCrackActivityInfo();
				if (dataCase_ == DataOneofCase.GolemCrackActivityInfo)
				{
					golemCrackActivityInfo.MergeFrom(GolemCrackActivityInfo);
				}
				input.ReadMessage((IMessage)(object)golemCrackActivityInfo);
				GolemCrackActivityInfo = golemCrackActivityInfo;
				break;
			}
			case 858u:
			{
				EdgeRunnerActivityInfo edgeRunnerActivityInfo = new EdgeRunnerActivityInfo();
				if (dataCase_ == DataOneofCase.EdgeRunnerActivityInfo)
				{
					edgeRunnerActivityInfo.MergeFrom(EdgeRunnerActivityInfo);
				}
				input.ReadMessage((IMessage)(object)edgeRunnerActivityInfo);
				EdgeRunnerActivityInfo = edgeRunnerActivityInfo;
				break;
			}
			case 866u:
			{
				OnlineMotorActivityData onlineMotorActivityData = new OnlineMotorActivityData();
				if (dataCase_ == DataOneofCase.OnlineMotorActivityData)
				{
					onlineMotorActivityData.MergeFrom(OnlineMotorActivityData);
				}
				input.ReadMessage((IMessage)(object)onlineMotorActivityData);
				OnlineMotorActivityData = onlineMotorActivityData;
				break;
			}
			case 874u:
			{
				RealmBetweenActivityInfo realmBetweenActivityInfo = new RealmBetweenActivityInfo();
				if (dataCase_ == DataOneofCase.RealmBetweenActivityInfo)
				{
					realmBetweenActivityInfo.MergeFrom(RealmBetweenActivityInfo);
				}
				input.ReadMessage((IMessage)(object)realmBetweenActivityInfo);
				RealmBetweenActivityInfo = realmBetweenActivityInfo;
				break;
			}
			case 882u:
			{
				ThroughTrainSummaryActivityData throughTrainSummaryActivityData = new ThroughTrainSummaryActivityData();
				if (dataCase_ == DataOneofCase.ThroughTrainSummaryActivityData)
				{
					throughTrainSummaryActivityData.MergeFrom(ThroughTrainSummaryActivityData);
				}
				input.ReadMessage((IMessage)(object)throughTrainSummaryActivityData);
				ThroughTrainSummaryActivityData = throughTrainSummaryActivityData;
				break;
			}
			case 890u:
			{
				NewbieMainActivityPb newbieMainActivityPb = new NewbieMainActivityPb();
				if (dataCase_ == DataOneofCase.NewbieMainActivityPb)
				{
					newbieMainActivityPb.MergeFrom(NewbieMainActivityPb);
				}
				input.ReadMessage((IMessage)(object)newbieMainActivityPb);
				NewbieMainActivityPb = newbieMainActivityPb;
				break;
			}
			case 898u:
			{
				NewbieCourseV2ActivityPb newbieCourseV2ActivityPb = new NewbieCourseV2ActivityPb();
				if (dataCase_ == DataOneofCase.NewbieCourseV2ActivityPb)
				{
					newbieCourseV2ActivityPb.MergeFrom(NewbieCourseV2ActivityPb);
				}
				input.ReadMessage((IMessage)(object)newbieCourseV2ActivityPb);
				NewbieCourseV2ActivityPb = newbieCourseV2ActivityPb;
				break;
			}
			case 906u:
			{
				NewbieAdventureV2Pb newbieAdventureV2Pb = new NewbieAdventureV2Pb();
				if (dataCase_ == DataOneofCase.NewbieAdventureV2Pb)
				{
					newbieAdventureV2Pb.MergeFrom(NewbieAdventureV2Pb);
				}
				input.ReadMessage((IMessage)(object)newbieAdventureV2Pb);
				NewbieAdventureV2Pb = newbieAdventureV2Pb;
				break;
			}
			case 914u:
			{
				NewPlayerSupportActivityV2Pb newPlayerSupportActivityV2Pb = new NewPlayerSupportActivityV2Pb();
				if (dataCase_ == DataOneofCase.NewPlayerSupportActivityV2Pb)
				{
					newPlayerSupportActivityV2Pb.MergeFrom(NewPlayerSupportActivityV2Pb);
				}
				input.ReadMessage((IMessage)(object)newPlayerSupportActivityV2Pb);
				NewPlayerSupportActivityV2Pb = newPlayerSupportActivityV2Pb;
				break;
			}
			case 922u:
			{
				ThroughTrainActivityData throughTrainActivityData = new ThroughTrainActivityData();
				if (dataCase_ == DataOneofCase.ThroughTrainActivityData)
				{
					throughTrainActivityData.MergeFrom(ThroughTrainActivityData);
				}
				input.ReadMessage((IMessage)(object)throughTrainActivityData);
				ThroughTrainActivityData = throughTrainActivityData;
				break;
			}
			case 930u:
			{
				RoverRogueActivityData roverRogueActivityData = new RoverRogueActivityData();
				if (dataCase_ == DataOneofCase.RoverRogueActivityData)
				{
					roverRogueActivityData.MergeFrom(RoverRogueActivityData);
				}
				input.ReadMessage((IMessage)(object)roverRogueActivityData);
				RoverRogueActivityData = roverRogueActivityData;
				break;
			}
			case 938u:
			{
				DangoBrawlActivityInfo dangoBrawlActivityInfo = new DangoBrawlActivityInfo();
				if (dataCase_ == DataOneofCase.DangoBrawlActivityInfo)
				{
					dangoBrawlActivityInfo.MergeFrom(DangoBrawlActivityInfo);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlActivityInfo);
				DangoBrawlActivityInfo = dangoBrawlActivityInfo;
				break;
			}
			case 946u:
			{
				QingXiaoActivityInfo qingXiaoActivityInfo = new QingXiaoActivityInfo();
				if (dataCase_ == DataOneofCase.QingXiaoActivityInfo)
				{
					qingXiaoActivityInfo.MergeFrom(QingXiaoActivityInfo);
				}
				input.ReadMessage((IMessage)(object)qingXiaoActivityInfo);
				QingXiaoActivityInfo = qingXiaoActivityInfo;
				break;
			}
			case 962u:
			{
				MatchThreeActivityInfo matchThreeActivityInfo = new MatchThreeActivityInfo();
				if (dataCase_ == DataOneofCase.MatchThreeActivityInfo)
				{
					matchThreeActivityInfo.MergeFrom(MatchThreeActivityInfo);
				}
				input.ReadMessage((IMessage)(object)matchThreeActivityInfo);
				MatchThreeActivityInfo = matchThreeActivityInfo;
				break;
			}
			case 970u:
			{
				GiantActivityInfo giantActivityInfo = new GiantActivityInfo();
				if (dataCase_ == DataOneofCase.GiantActivityInfo)
				{
					giantActivityInfo.MergeFrom(GiantActivityInfo);
				}
				input.ReadMessage((IMessage)(object)giantActivityInfo);
				GiantActivityInfo = giantActivityInfo;
				break;
			}
			case 978u:
			{
				DiceGameActivityData diceGameActivityData = new DiceGameActivityData();
				if (dataCase_ == DataOneofCase.DiceGameActivityData)
				{
					diceGameActivityData.MergeFrom(DiceGameActivityData);
				}
				input.ReadMessage((IMessage)(object)diceGameActivityData);
				DiceGameActivityData = diceGameActivityData;
				break;
			}
			case 986u:
			{
				SolarSchoolActivityPb solarSchoolActivityPb = new SolarSchoolActivityPb();
				if (dataCase_ == DataOneofCase.SolarSchoolActivityPb)
				{
					solarSchoolActivityPb.MergeFrom(SolarSchoolActivityPb);
				}
				input.ReadMessage((IMessage)(object)solarSchoolActivityPb);
				SolarSchoolActivityPb = solarSchoolActivityPb;
				break;
			}
			case 1002u:
			{
				RoleTowerActivityData roleTowerActivityData = new RoleTowerActivityData();
				if (dataCase_ == DataOneofCase.RoleTowerActivityData)
				{
					roleTowerActivityData.MergeFrom(RoleTowerActivityData);
				}
				input.ReadMessage((IMessage)(object)roleTowerActivityData);
				RoleTowerActivityData = roleTowerActivityData;
				break;
			}
			case 1010u:
			{
				ArchipelagoActivityInfo archipelagoActivityInfo = new ArchipelagoActivityInfo();
				if (dataCase_ == DataOneofCase.ArchipelagoActivityInfo)
				{
					archipelagoActivityInfo.MergeFrom(ArchipelagoActivityInfo);
				}
				input.ReadMessage((IMessage)(object)archipelagoActivityInfo);
				ArchipelagoActivityInfo = archipelagoActivityInfo;
				break;
			}
			case 1018u:
			{
				MechaSyncActivityInfo mechaSyncActivityInfo = new MechaSyncActivityInfo();
				if (dataCase_ == DataOneofCase.MechaSyncActivityInfo)
				{
					mechaSyncActivityInfo.MergeFrom(MechaSyncActivityInfo);
				}
				input.ReadMessage((IMessage)(object)mechaSyncActivityInfo);
				MechaSyncActivityInfo = mechaSyncActivityInfo;
				break;
			}
			case 1026u:
			{
				GeographActivityInfo geographActivityInfo = new GeographActivityInfo();
				if (dataCase_ == DataOneofCase.GeographActivityInfo)
				{
					geographActivityInfo.MergeFrom(GeographActivityInfo);
				}
				input.ReadMessage((IMessage)(object)geographActivityInfo);
				GeographActivityInfo = geographActivityInfo;
				break;
			}
			case 1058u:
			{
				MainlineRewardActivityInfo mainlineRewardActivityInfo = new MainlineRewardActivityInfo();
				if (dataCase_ == DataOneofCase.MainlineRewardActivityInfo)
				{
					mainlineRewardActivityInfo.MergeFrom(MainlineRewardActivityInfo);
				}
				input.ReadMessage((IMessage)(object)mainlineRewardActivityInfo);
				MainlineRewardActivityInfo = mainlineRewardActivityInfo;
				break;
			}
			}
		}
	}
}
