using System;

namespace Aki.TDConfigMgr.Action;

public static class ESystemTypeExtensions
{
	public static string ToEnumString(this ESystemType value)
	{
		return value switch
		{
			ESystemType.Shop => "Shop", 
			ESystemType.RegionQuest => "RegionQuest", 
			ESystemType.ContributionLevel => "ContributionLevel", 
			ESystemType.InstanceEntrance => "InstanceEntrance", 
			ESystemType.MingSuTi => "MingSuTi", 
			ESystemType.InformationView => "InformationView", 
			ESystemType.DailyQuest => "DailyQuest", 
			ESystemType.Cook => "Cook", 
			ESystemType.FixCook => "FixCook", 
			ESystemType.Synthetic => "Synthetic", 
			ESystemType.Forging => "Forging", 
			ESystemType.Expostulation => "Expostulation", 
			ESystemType.RoleDescription => "RoleDescription", 
			ESystemType.TrialRoleDescription => "TrialRoleDescription", 
			ESystemType.RogueAbilitySelect => "RogueAbilitySelect", 
			ESystemType.RogueShop => "RogueShop", 
			ESystemType.RogueRandomEvent => "RogueRandomEvent", 
			ESystemType.RogueActivityIntroduce => "RogueActivityIntroduce", 
			ESystemType.RogueSettlement => "RogueSettlement", 
			ESystemType.RogueTowerTrial => "RogueTowerTrial", 
			ESystemType.GameSysOpen => "GameSysOpen", 
			ESystemType.TurntableControl => "TurntableControl", 
			ESystemType.InstanceFailure => "InstanceFailure", 
			ESystemType.FeedingPets => "FeedingPets", 
			ESystemType.SoundAreaPlayInfo => "SoundAreaPlayInfo", 
			ESystemType.LordChallenge => "LordChallenge", 
			ESystemType.ExploreLevelView => "ExploreLevelView", 
			ESystemType.ConfirmBox => "ConfirmBox", 
			ESystemType.ConfirmBox2 => "ConfirmBox2", 
			ESystemType.ActivityIntroduce => "ActivityIntroduce", 
			ESystemType.ActivitySubInterface => "ActivitySubInterface", 
			ESystemType.Photograph => "Photograph", 
			ESystemType.DigitalScreen => "DigitalScreen", 
			ESystemType.ChasingMoonMain => "ChasingMoonMain", 
			ESystemType.Gramophone => "Gramophone", 
			ESystemType.DreamLink => "DreamLink", 
			ESystemType.MowBuffDistribute => "MowBuffDistribute", 
			ESystemType.ScratchTicket => "ScratchTicket", 
			ESystemType.PreheatingCheckIn => "PreheatingCheckIn", 
			ESystemType.MowingTowerActivity => "MowingTowerActivity", 
			ESystemType.SoaringChallenge => "SoaringChallenge", 
			ESystemType.MotorRaceChallenge => "MotorRaceChallenge", 
			ESystemType.MechaStuntTrackChallenge => "MechaStuntTrackChallenge", 
			ESystemType.PhotoMemoryTopic => "PhotoMemoryTopic", 
			ESystemType.LordGymEntrance => "LordGymEntrance", 
			ESystemType.RaidReportSettlement => "RaidReportSettlement", 
			ESystemType.HideLordOpen => "HideLordOpen", 
			ESystemType.FishingDock => "FishingDock", 
			ESystemType.FishingCage => "FishingCage", 
			ESystemType.FishingItemDelivery => "FishingItemDelivery", 
			ESystemType.RogueTokenSelect => "RogueTokenSelect", 
			ESystemType.SlashAndTower => "SlashAndTower", 
			ESystemType.BossRushPlayInfo => "BossRushPlayInfo", 
			ESystemType.GravityFlipControl => "GravityFlipControl", 
			ESystemType.PermanentRogueAbilitySelect => "PermanentRogueAbilitySelect", 
			ESystemType.PermanentRogueShop => "PermanentRogueShop", 
			ESystemType.PermanentRogueRandomEvent => "PermanentRogueRandomEvent", 
			ESystemType.PermanentRogueActivityIntroduce => "PermanentRogueActivityIntroduce", 
			ESystemType.PermanentRogueSettlement => "PermanentRogueSettlement", 
			ESystemType.PermanentRogueTokenSelect => "PermanentRogueTokenSelect", 
			ESystemType.CiacconaAvgSystemBoard => "CiacconaAvgSystemBoard", 
			ESystemType.CiacconaAvgChapterBoard => "CiacconaAvgChapterBoard", 
			ESystemType.DangoAbyssActivity => "DangoAbyssActivity", 
			ESystemType.PhantomBattleChallenge => "PhantomBattleChallenge", 
			ESystemType.CoBathing => "CoBathing", 
			ESystemType.PlotReview => "PlotReview", 
			ESystemType.PlotReviewJumpTips => "PlotReviewJumpTips", 
			ESystemType.MoraleSystem => "MoraleSystem", 
			ESystemType.LifePointChallenge => "LifePointChallenge", 
			ESystemType.GreatSwordChallenge => "GreatSwordChallenge", 
			ESystemType.TrapDefenseMapChange => "TrapDefenseMapChange", 
			ESystemType.HonamiStorySafeBag => "HonamiStorySafeBag", 
			ESystemType.HonamiStoryFightPreparation => "HonamiStoryFightPreparation", 
			ESystemType.HonamiStoryMascot => "HonamiStoryMascot", 
			ESystemType.HonamiStoryTalentTree => "HonamiStoryTalentTree", 
			ESystemType.HonamiStoryResourceStation => "HonamiStoryResourceStation", 
			ESystemType.HonamiStoryChooseLevel => "HonamiStoryChooseLevel", 
			ESystemType.HonamiStoryWareHouse => "HonamiStoryWareHouse", 
			ESystemType.FindBug => "FindBug", 
			ESystemType.InfrastructureItemDelivery => "InfrastructureItemDelivery", 
			ESystemType.SurvivorsGameplay => "SurvivorsGameplay", 
			ESystemType.PhotographFightActivity => "PhotographFightActivity", 
			ESystemType.TransitionPopup => "TransitionPopup", 
			ESystemType.InfrActivityFinishInfrastructure => "InfrActivityFinishInfrastructure", 
			ESystemType.Enrollment => "Enrollment", 
			ESystemType.Motorcycle => "Motorcycle", 
			ESystemType.MotorcycleDiy => "MotorcycleDiy", 
			ESystemType.Map => "Map", 
			ESystemType.AreaTerminalGamePlay => "AreaTerminalGamePlay", 
			ESystemType.GuessCardGamePlayView => "GuessCardGamePlayView", 
			ESystemType.GuessJokerSelectRoleView => "GuessJokerSelectRoleView", 
			ESystemType.ChangePhantomExhibitView => "ChangePhantomExhibitView", 
			ESystemType.ChangeWeaponExhibitView => "ChangeWeaponExhibitView", 
			ESystemType.DrinksMixDrinksView => "DrinksMixDrinksView", 
			ESystemType.DrinksSelectRoleView => "DrinksSelectRoleView", 
			ESystemType.FurnitureDiyShop => "FurnitureDiyShop", 
			ESystemType.TakePhoto => "TakePhoto", 
			ESystemType.SpringFestivalBrochure => "SpringFestivalBrochure", 
			ESystemType.SpringFestivalPictureAlbum => "SpringFestivalPictureAlbum", 
			ESystemType.PictureCaption => "PictureCaption", 
			ESystemType.Coop => "Coop", 
			ESystemType.RhythmSpaceshipInMainStory => "RhythmSpaceshipInMainStory", 
			ESystemType.DropCatchInMainStory => "DropCatchInMainStory", 
			ESystemType.TetrisBoardGameEndlessLevel => "TetrisBoardGameEndlessLevel", 
			ESystemType.VillageInfrMainView => "VillageInfrMainView", 
			ESystemType.VillageInfrDelivery => "VillageInfrDelivery", 
			ESystemType.VillageInfrFinishConstruction => "VillageInfrFinishConstruction", 
			ESystemType.InteractiveComic => "InteractiveComic", 
			ESystemType.CyberpunkCollaborationVehicleShare => "CyberpunkCollaborationVehicleShare", 
			ESystemType.CyberpunkCollaborationVehicleShareInProgress => "CyberpunkCollaborationVehicleShareInProgress", 
			ESystemType.QuestBranch => "QuestBranch", 
			ESystemType.QuestBranchTips => "QuestBranchTips", 
			ESystemType.SheriffCriminalIdentityConfirmed => "SheriffCriminalIdentityConfirmed", 
			ESystemType.SheriffAnomaly => "SheriffAnomaly", 
			ESystemType.SheriffMainStoryError => "SheriffMainStoryError", 
			ESystemType.DollGrabDelivery => "DollGrabDelivery", 
			ESystemType.WriteLetter => "WriteLetter", 
			ESystemType.MechascoutMindSpaceDungeon => "MechascoutMindSpaceDungeon", 
			ESystemType.RoverRogueTrophy => "RoverRogueTrophy", 
			ESystemType.FoxFailureTips => "FoxFailureTips", 
			ESystemType.GiantDelivery => "GiantDelivery", 
			ESystemType.DangoBrawlVictorySettlement => "DangoBrawlVictorySettlement", 
			ESystemType.DangoBrawlFailureSettlement => "DangoBrawlFailureSettlement", 
			ESystemType.InformationViewPopup => "InformationViewPopup", 
			ESystemType.DeliverItemProbeCollectibles => "DeliverItemProbeCollectibles", 
			ESystemType.HandBookPage => "HandBookPage", 
			ESystemType.HandBookTips => "HandBookTips", 
			ESystemType.DiceNpcBattlePreparation => "DiceNpcBattlePreparation", 
			ESystemType.DiceBattle => "DiceBattle", 
			ESystemType.Newspaper => "Newspaper", 
			ESystemType.PoolPartyWaterGunChooseLevel => "PoolPartyWaterGunChooseLevel", 
			ESystemType.PoolPartySurfChooseLevel => "PoolPartySurfChooseLevel", 
			ESystemType.PoolPartyWoodenManChooseLevel => "PoolPartyWoodenManChooseLevel", 
			ESystemType.PoolPartyMatch3ChooseLevel => "PoolPartyMatch3ChooseLevel", 
			ESystemType.MechaUpgrade => "MechaUpgrade", 
			ESystemType.MonsterSettlementPhantomSuitSelect => "MonsterSettlementPhantomSuitSelect", 
			_ => value.ToString(), 
		};
	}

	public static ESystemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESystemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESystemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESystemType.Shop;
			return false;
		}
		switch (name)
		{
		case "Shop":
			value = ESystemType.Shop;
			return true;
		case "RegionQuest":
			value = ESystemType.RegionQuest;
			return true;
		case "ContributionLevel":
			value = ESystemType.ContributionLevel;
			return true;
		case "InstanceEntrance":
			value = ESystemType.InstanceEntrance;
			return true;
		case "MingSuTi":
			value = ESystemType.MingSuTi;
			return true;
		case "InformationView":
			value = ESystemType.InformationView;
			return true;
		case "DailyQuest":
			value = ESystemType.DailyQuest;
			return true;
		case "Cook":
			value = ESystemType.Cook;
			return true;
		case "FixCook":
			value = ESystemType.FixCook;
			return true;
		case "Synthetic":
			value = ESystemType.Synthetic;
			return true;
		case "Forging":
			value = ESystemType.Forging;
			return true;
		case "Expostulation":
			value = ESystemType.Expostulation;
			return true;
		case "RoleDescription":
			value = ESystemType.RoleDescription;
			return true;
		case "TrialRoleDescription":
			value = ESystemType.TrialRoleDescription;
			return true;
		case "RogueAbilitySelect":
			value = ESystemType.RogueAbilitySelect;
			return true;
		case "RogueShop":
			value = ESystemType.RogueShop;
			return true;
		case "RogueRandomEvent":
			value = ESystemType.RogueRandomEvent;
			return true;
		case "RogueActivityIntroduce":
			value = ESystemType.RogueActivityIntroduce;
			return true;
		case "RogueSettlement":
			value = ESystemType.RogueSettlement;
			return true;
		case "RogueTowerTrial":
			value = ESystemType.RogueTowerTrial;
			return true;
		case "GameSysOpen":
			value = ESystemType.GameSysOpen;
			return true;
		case "TurntableControl":
			value = ESystemType.TurntableControl;
			return true;
		case "InstanceFailure":
			value = ESystemType.InstanceFailure;
			return true;
		case "FeedingPets":
			value = ESystemType.FeedingPets;
			return true;
		case "SoundAreaPlayInfo":
			value = ESystemType.SoundAreaPlayInfo;
			return true;
		case "LordChallenge":
			value = ESystemType.LordChallenge;
			return true;
		case "ExploreLevelView":
			value = ESystemType.ExploreLevelView;
			return true;
		case "ConfirmBox":
			value = ESystemType.ConfirmBox;
			return true;
		case "ConfirmBox2":
			value = ESystemType.ConfirmBox2;
			return true;
		case "ActivityIntroduce":
			value = ESystemType.ActivityIntroduce;
			return true;
		case "ActivitySubInterface":
			value = ESystemType.ActivitySubInterface;
			return true;
		case "Photograph":
			value = ESystemType.Photograph;
			return true;
		case "DigitalScreen":
			value = ESystemType.DigitalScreen;
			return true;
		case "ChasingMoonMain":
			value = ESystemType.ChasingMoonMain;
			return true;
		case "Gramophone":
			value = ESystemType.Gramophone;
			return true;
		case "DreamLink":
			value = ESystemType.DreamLink;
			return true;
		case "MowBuffDistribute":
			value = ESystemType.MowBuffDistribute;
			return true;
		case "ScratchTicket":
			value = ESystemType.ScratchTicket;
			return true;
		case "PreheatingCheckIn":
			value = ESystemType.PreheatingCheckIn;
			return true;
		case "MowingTowerActivity":
			value = ESystemType.MowingTowerActivity;
			return true;
		case "SoaringChallenge":
			value = ESystemType.SoaringChallenge;
			return true;
		case "MotorRaceChallenge":
			value = ESystemType.MotorRaceChallenge;
			return true;
		case "MechaStuntTrackChallenge":
			value = ESystemType.MechaStuntTrackChallenge;
			return true;
		case "PhotoMemoryTopic":
			value = ESystemType.PhotoMemoryTopic;
			return true;
		case "LordGymEntrance":
			value = ESystemType.LordGymEntrance;
			return true;
		case "RaidReportSettlement":
			value = ESystemType.RaidReportSettlement;
			return true;
		case "HideLordOpen":
			value = ESystemType.HideLordOpen;
			return true;
		case "FishingDock":
			value = ESystemType.FishingDock;
			return true;
		case "FishingCage":
			value = ESystemType.FishingCage;
			return true;
		case "FishingItemDelivery":
			value = ESystemType.FishingItemDelivery;
			return true;
		case "RogueTokenSelect":
			value = ESystemType.RogueTokenSelect;
			return true;
		case "SlashAndTower":
			value = ESystemType.SlashAndTower;
			return true;
		case "BossRushPlayInfo":
			value = ESystemType.BossRushPlayInfo;
			return true;
		case "GravityFlipControl":
			value = ESystemType.GravityFlipControl;
			return true;
		case "PermanentRogueAbilitySelect":
			value = ESystemType.PermanentRogueAbilitySelect;
			return true;
		case "PermanentRogueShop":
			value = ESystemType.PermanentRogueShop;
			return true;
		case "PermanentRogueRandomEvent":
			value = ESystemType.PermanentRogueRandomEvent;
			return true;
		case "PermanentRogueActivityIntroduce":
			value = ESystemType.PermanentRogueActivityIntroduce;
			return true;
		case "PermanentRogueSettlement":
			value = ESystemType.PermanentRogueSettlement;
			return true;
		case "PermanentRogueTokenSelect":
			value = ESystemType.PermanentRogueTokenSelect;
			return true;
		case "CiacconaAvgSystemBoard":
			value = ESystemType.CiacconaAvgSystemBoard;
			return true;
		case "CiacconaAvgChapterBoard":
			value = ESystemType.CiacconaAvgChapterBoard;
			return true;
		case "DangoAbyssActivity":
			value = ESystemType.DangoAbyssActivity;
			return true;
		case "PhantomBattleChallenge":
			value = ESystemType.PhantomBattleChallenge;
			return true;
		case "CoBathing":
			value = ESystemType.CoBathing;
			return true;
		case "PlotReview":
			value = ESystemType.PlotReview;
			return true;
		case "PlotReviewJumpTips":
			value = ESystemType.PlotReviewJumpTips;
			return true;
		case "MoraleSystem":
			value = ESystemType.MoraleSystem;
			return true;
		case "LifePointChallenge":
			value = ESystemType.LifePointChallenge;
			return true;
		case "GreatSwordChallenge":
			value = ESystemType.GreatSwordChallenge;
			return true;
		case "TrapDefenseMapChange":
			value = ESystemType.TrapDefenseMapChange;
			return true;
		case "HonamiStorySafeBag":
			value = ESystemType.HonamiStorySafeBag;
			return true;
		case "HonamiStoryFightPreparation":
			value = ESystemType.HonamiStoryFightPreparation;
			return true;
		case "HonamiStoryMascot":
			value = ESystemType.HonamiStoryMascot;
			return true;
		case "HonamiStoryTalentTree":
			value = ESystemType.HonamiStoryTalentTree;
			return true;
		case "HonamiStoryResourceStation":
			value = ESystemType.HonamiStoryResourceStation;
			return true;
		case "HonamiStoryChooseLevel":
			value = ESystemType.HonamiStoryChooseLevel;
			return true;
		case "HonamiStoryWareHouse":
			value = ESystemType.HonamiStoryWareHouse;
			return true;
		case "FindBug":
			value = ESystemType.FindBug;
			return true;
		case "InfrastructureItemDelivery":
			value = ESystemType.InfrastructureItemDelivery;
			return true;
		case "SurvivorsGameplay":
			value = ESystemType.SurvivorsGameplay;
			return true;
		case "PhotographFightActivity":
			value = ESystemType.PhotographFightActivity;
			return true;
		case "TransitionPopup":
			value = ESystemType.TransitionPopup;
			return true;
		case "InfrActivityFinishInfrastructure":
			value = ESystemType.InfrActivityFinishInfrastructure;
			return true;
		case "Enrollment":
			value = ESystemType.Enrollment;
			return true;
		case "Motorcycle":
			value = ESystemType.Motorcycle;
			return true;
		case "MotorcycleDiy":
			value = ESystemType.MotorcycleDiy;
			return true;
		case "Map":
			value = ESystemType.Map;
			return true;
		case "AreaTerminalGamePlay":
			value = ESystemType.AreaTerminalGamePlay;
			return true;
		case "GuessCardGamePlayView":
			value = ESystemType.GuessCardGamePlayView;
			return true;
		case "GuessJokerSelectRoleView":
			value = ESystemType.GuessJokerSelectRoleView;
			return true;
		case "ChangePhantomExhibitView":
			value = ESystemType.ChangePhantomExhibitView;
			return true;
		case "ChangeWeaponExhibitView":
			value = ESystemType.ChangeWeaponExhibitView;
			return true;
		case "DrinksMixDrinksView":
			value = ESystemType.DrinksMixDrinksView;
			return true;
		case "DrinksSelectRoleView":
			value = ESystemType.DrinksSelectRoleView;
			return true;
		case "FurnitureDiyShop":
			value = ESystemType.FurnitureDiyShop;
			return true;
		case "TakePhoto":
			value = ESystemType.TakePhoto;
			return true;
		case "SpringFestivalBrochure":
			value = ESystemType.SpringFestivalBrochure;
			return true;
		case "SpringFestivalPictureAlbum":
			value = ESystemType.SpringFestivalPictureAlbum;
			return true;
		case "PictureCaption":
			value = ESystemType.PictureCaption;
			return true;
		case "Coop":
			value = ESystemType.Coop;
			return true;
		case "RhythmSpaceshipInMainStory":
			value = ESystemType.RhythmSpaceshipInMainStory;
			return true;
		case "DropCatchInMainStory":
			value = ESystemType.DropCatchInMainStory;
			return true;
		case "TetrisBoardGameEndlessLevel":
			value = ESystemType.TetrisBoardGameEndlessLevel;
			return true;
		case "VillageInfrMainView":
			value = ESystemType.VillageInfrMainView;
			return true;
		case "VillageInfrDelivery":
			value = ESystemType.VillageInfrDelivery;
			return true;
		case "VillageInfrFinishConstruction":
			value = ESystemType.VillageInfrFinishConstruction;
			return true;
		case "InteractiveComic":
			value = ESystemType.InteractiveComic;
			return true;
		case "CyberpunkCollaborationVehicleShare":
			value = ESystemType.CyberpunkCollaborationVehicleShare;
			return true;
		case "CyberpunkCollaborationVehicleShareInProgress":
			value = ESystemType.CyberpunkCollaborationVehicleShareInProgress;
			return true;
		case "QuestBranch":
			value = ESystemType.QuestBranch;
			return true;
		case "QuestBranchTips":
			value = ESystemType.QuestBranchTips;
			return true;
		case "SheriffCriminalIdentityConfirmed":
			value = ESystemType.SheriffCriminalIdentityConfirmed;
			return true;
		case "SheriffAnomaly":
			value = ESystemType.SheriffAnomaly;
			return true;
		case "SheriffMainStoryError":
			value = ESystemType.SheriffMainStoryError;
			return true;
		case "DollGrabDelivery":
			value = ESystemType.DollGrabDelivery;
			return true;
		case "WriteLetter":
			value = ESystemType.WriteLetter;
			return true;
		case "MechascoutMindSpaceDungeon":
			value = ESystemType.MechascoutMindSpaceDungeon;
			return true;
		case "RoverRogueTrophy":
			value = ESystemType.RoverRogueTrophy;
			return true;
		case "FoxFailureTips":
			value = ESystemType.FoxFailureTips;
			return true;
		case "GiantDelivery":
			value = ESystemType.GiantDelivery;
			return true;
		case "DangoBrawlVictorySettlement":
			value = ESystemType.DangoBrawlVictorySettlement;
			return true;
		case "DangoBrawlFailureSettlement":
			value = ESystemType.DangoBrawlFailureSettlement;
			return true;
		case "InformationViewPopup":
			value = ESystemType.InformationViewPopup;
			return true;
		case "DeliverItemProbeCollectibles":
			value = ESystemType.DeliverItemProbeCollectibles;
			return true;
		case "HandBookPage":
			value = ESystemType.HandBookPage;
			return true;
		case "HandBookTips":
			value = ESystemType.HandBookTips;
			return true;
		case "DiceNpcBattlePreparation":
			value = ESystemType.DiceNpcBattlePreparation;
			return true;
		case "DiceBattle":
			value = ESystemType.DiceBattle;
			return true;
		case "Newspaper":
			value = ESystemType.Newspaper;
			return true;
		case "PoolPartyWaterGunChooseLevel":
			value = ESystemType.PoolPartyWaterGunChooseLevel;
			return true;
		case "PoolPartySurfChooseLevel":
			value = ESystemType.PoolPartySurfChooseLevel;
			return true;
		case "PoolPartyWoodenManChooseLevel":
			value = ESystemType.PoolPartyWoodenManChooseLevel;
			return true;
		case "PoolPartyMatch3ChooseLevel":
			value = ESystemType.PoolPartyMatch3ChooseLevel;
			return true;
		case "MechaUpgrade":
			value = ESystemType.MechaUpgrade;
			return true;
		case "MonsterSettlementPhantomSuitSelect":
			value = ESystemType.MonsterSettlementPhantomSuitSelect;
			return true;
		default:
			value = ESystemType.Shop;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[136]
		{
			"Shop", "RegionQuest", "ContributionLevel", "InstanceEntrance", "MingSuTi", "InformationView", "DailyQuest", "Cook", "FixCook", "Synthetic",
			"Forging", "Expostulation", "RoleDescription", "TrialRoleDescription", "RogueAbilitySelect", "RogueShop", "RogueRandomEvent", "RogueActivityIntroduce", "RogueSettlement", "RogueTowerTrial",
			"GameSysOpen", "TurntableControl", "InstanceFailure", "FeedingPets", "SoundAreaPlayInfo", "LordChallenge", "ExploreLevelView", "ConfirmBox", "ConfirmBox2", "ActivityIntroduce",
			"ActivitySubInterface", "Photograph", "DigitalScreen", "ChasingMoonMain", "Gramophone", "DreamLink", "MowBuffDistribute", "ScratchTicket", "PreheatingCheckIn", "MowingTowerActivity",
			"SoaringChallenge", "MotorRaceChallenge", "MechaStuntTrackChallenge", "PhotoMemoryTopic", "LordGymEntrance", "RaidReportSettlement", "HideLordOpen", "FishingDock", "FishingCage", "FishingItemDelivery",
			"RogueTokenSelect", "SlashAndTower", "BossRushPlayInfo", "GravityFlipControl", "PermanentRogueAbilitySelect", "PermanentRogueShop", "PermanentRogueRandomEvent", "PermanentRogueActivityIntroduce", "PermanentRogueSettlement", "PermanentRogueTokenSelect",
			"CiacconaAvgSystemBoard", "CiacconaAvgChapterBoard", "DangoAbyssActivity", "PhantomBattleChallenge", "CoBathing", "PlotReview", "PlotReviewJumpTips", "MoraleSystem", "LifePointChallenge", "GreatSwordChallenge",
			"TrapDefenseMapChange", "HonamiStorySafeBag", "HonamiStoryFightPreparation", "HonamiStoryMascot", "HonamiStoryTalentTree", "HonamiStoryResourceStation", "HonamiStoryChooseLevel", "HonamiStoryWareHouse", "FindBug", "InfrastructureItemDelivery",
			"SurvivorsGameplay", "PhotographFightActivity", "TransitionPopup", "InfrActivityFinishInfrastructure", "Enrollment", "Motorcycle", "MotorcycleDiy", "Map", "AreaTerminalGamePlay", "GuessCardGamePlayView",
			"GuessJokerSelectRoleView", "ChangePhantomExhibitView", "ChangeWeaponExhibitView", "DrinksMixDrinksView", "DrinksSelectRoleView", "FurnitureDiyShop", "TakePhoto", "SpringFestivalBrochure", "SpringFestivalPictureAlbum", "PictureCaption",
			"Coop", "RhythmSpaceshipInMainStory", "DropCatchInMainStory", "TetrisBoardGameEndlessLevel", "VillageInfrMainView", "VillageInfrDelivery", "VillageInfrFinishConstruction", "InteractiveComic", "CyberpunkCollaborationVehicleShare", "CyberpunkCollaborationVehicleShareInProgress",
			"QuestBranch", "QuestBranchTips", "SheriffCriminalIdentityConfirmed", "SheriffAnomaly", "SheriffMainStoryError", "DollGrabDelivery", "WriteLetter", "MechascoutMindSpaceDungeon", "RoverRogueTrophy", "FoxFailureTips",
			"GiantDelivery", "DangoBrawlVictorySettlement", "DangoBrawlFailureSettlement", "InformationViewPopup", "DeliverItemProbeCollectibles", "HandBookPage", "HandBookTips", "DiceNpcBattlePreparation", "DiceBattle", "Newspaper",
			"PoolPartyWaterGunChooseLevel", "PoolPartySurfChooseLevel", "PoolPartyWoodenManChooseLevel", "PoolPartyMatch3ChooseLevel", "MechaUpgrade", "MonsterSettlementPhantomSuitSelect"
		};
	}

	public static ESystemType[] GetValues()
	{
		return new ESystemType[136]
		{
			ESystemType.Shop,
			ESystemType.RegionQuest,
			ESystemType.ContributionLevel,
			ESystemType.InstanceEntrance,
			ESystemType.MingSuTi,
			ESystemType.InformationView,
			ESystemType.DailyQuest,
			ESystemType.Cook,
			ESystemType.FixCook,
			ESystemType.Synthetic,
			ESystemType.Forging,
			ESystemType.Expostulation,
			ESystemType.RoleDescription,
			ESystemType.TrialRoleDescription,
			ESystemType.RogueAbilitySelect,
			ESystemType.RogueShop,
			ESystemType.RogueRandomEvent,
			ESystemType.RogueActivityIntroduce,
			ESystemType.RogueSettlement,
			ESystemType.RogueTowerTrial,
			ESystemType.GameSysOpen,
			ESystemType.TurntableControl,
			ESystemType.InstanceFailure,
			ESystemType.FeedingPets,
			ESystemType.SoundAreaPlayInfo,
			ESystemType.LordChallenge,
			ESystemType.ExploreLevelView,
			ESystemType.ConfirmBox,
			ESystemType.ConfirmBox2,
			ESystemType.ActivityIntroduce,
			ESystemType.ActivitySubInterface,
			ESystemType.Photograph,
			ESystemType.DigitalScreen,
			ESystemType.ChasingMoonMain,
			ESystemType.Gramophone,
			ESystemType.DreamLink,
			ESystemType.MowBuffDistribute,
			ESystemType.ScratchTicket,
			ESystemType.PreheatingCheckIn,
			ESystemType.MowingTowerActivity,
			ESystemType.SoaringChallenge,
			ESystemType.MotorRaceChallenge,
			ESystemType.MechaStuntTrackChallenge,
			ESystemType.PhotoMemoryTopic,
			ESystemType.LordGymEntrance,
			ESystemType.RaidReportSettlement,
			ESystemType.HideLordOpen,
			ESystemType.FishingDock,
			ESystemType.FishingCage,
			ESystemType.FishingItemDelivery,
			ESystemType.RogueTokenSelect,
			ESystemType.SlashAndTower,
			ESystemType.BossRushPlayInfo,
			ESystemType.GravityFlipControl,
			ESystemType.PermanentRogueAbilitySelect,
			ESystemType.PermanentRogueShop,
			ESystemType.PermanentRogueRandomEvent,
			ESystemType.PermanentRogueActivityIntroduce,
			ESystemType.PermanentRogueSettlement,
			ESystemType.PermanentRogueTokenSelect,
			ESystemType.CiacconaAvgSystemBoard,
			ESystemType.CiacconaAvgChapterBoard,
			ESystemType.DangoAbyssActivity,
			ESystemType.PhantomBattleChallenge,
			ESystemType.CoBathing,
			ESystemType.PlotReview,
			ESystemType.PlotReviewJumpTips,
			ESystemType.MoraleSystem,
			ESystemType.LifePointChallenge,
			ESystemType.GreatSwordChallenge,
			ESystemType.TrapDefenseMapChange,
			ESystemType.HonamiStorySafeBag,
			ESystemType.HonamiStoryFightPreparation,
			ESystemType.HonamiStoryMascot,
			ESystemType.HonamiStoryTalentTree,
			ESystemType.HonamiStoryResourceStation,
			ESystemType.HonamiStoryChooseLevel,
			ESystemType.HonamiStoryWareHouse,
			ESystemType.FindBug,
			ESystemType.InfrastructureItemDelivery,
			ESystemType.SurvivorsGameplay,
			ESystemType.PhotographFightActivity,
			ESystemType.TransitionPopup,
			ESystemType.InfrActivityFinishInfrastructure,
			ESystemType.Enrollment,
			ESystemType.Motorcycle,
			ESystemType.MotorcycleDiy,
			ESystemType.Map,
			ESystemType.AreaTerminalGamePlay,
			ESystemType.GuessCardGamePlayView,
			ESystemType.GuessJokerSelectRoleView,
			ESystemType.ChangePhantomExhibitView,
			ESystemType.ChangeWeaponExhibitView,
			ESystemType.DrinksMixDrinksView,
			ESystemType.DrinksSelectRoleView,
			ESystemType.FurnitureDiyShop,
			ESystemType.TakePhoto,
			ESystemType.SpringFestivalBrochure,
			ESystemType.SpringFestivalPictureAlbum,
			ESystemType.PictureCaption,
			ESystemType.Coop,
			ESystemType.RhythmSpaceshipInMainStory,
			ESystemType.DropCatchInMainStory,
			ESystemType.TetrisBoardGameEndlessLevel,
			ESystemType.VillageInfrMainView,
			ESystemType.VillageInfrDelivery,
			ESystemType.VillageInfrFinishConstruction,
			ESystemType.InteractiveComic,
			ESystemType.CyberpunkCollaborationVehicleShare,
			ESystemType.CyberpunkCollaborationVehicleShareInProgress,
			ESystemType.QuestBranch,
			ESystemType.QuestBranchTips,
			ESystemType.SheriffCriminalIdentityConfirmed,
			ESystemType.SheriffAnomaly,
			ESystemType.SheriffMainStoryError,
			ESystemType.DollGrabDelivery,
			ESystemType.WriteLetter,
			ESystemType.MechascoutMindSpaceDungeon,
			ESystemType.RoverRogueTrophy,
			ESystemType.FoxFailureTips,
			ESystemType.GiantDelivery,
			ESystemType.DangoBrawlVictorySettlement,
			ESystemType.DangoBrawlFailureSettlement,
			ESystemType.InformationViewPopup,
			ESystemType.DeliverItemProbeCollectibles,
			ESystemType.HandBookPage,
			ESystemType.HandBookTips,
			ESystemType.DiceNpcBattlePreparation,
			ESystemType.DiceBattle,
			ESystemType.Newspaper,
			ESystemType.PoolPartyWaterGunChooseLevel,
			ESystemType.PoolPartySurfChooseLevel,
			ESystemType.PoolPartyWoodenManChooseLevel,
			ESystemType.PoolPartyMatch3ChooseLevel,
			ESystemType.MechaUpgrade,
			ESystemType.MonsterSettlementPhantomSuitSelect
		};
	}

	public static string[] GetNames()
	{
		return new string[136]
		{
			"Shop", "RegionQuest", "ContributionLevel", "InstanceEntrance", "MingSuTi", "InformationView", "DailyQuest", "Cook", "FixCook", "Synthetic",
			"Forging", "Expostulation", "RoleDescription", "TrialRoleDescription", "RogueAbilitySelect", "RogueShop", "RogueRandomEvent", "RogueActivityIntroduce", "RogueSettlement", "RogueTowerTrial",
			"GameSysOpen", "TurntableControl", "InstanceFailure", "FeedingPets", "SoundAreaPlayInfo", "LordChallenge", "ExploreLevelView", "ConfirmBox", "ConfirmBox2", "ActivityIntroduce",
			"ActivitySubInterface", "Photograph", "DigitalScreen", "ChasingMoonMain", "Gramophone", "DreamLink", "MowBuffDistribute", "ScratchTicket", "PreheatingCheckIn", "MowingTowerActivity",
			"SoaringChallenge", "MotorRaceChallenge", "MechaStuntTrackChallenge", "PhotoMemoryTopic", "LordGymEntrance", "RaidReportSettlement", "HideLordOpen", "FishingDock", "FishingCage", "FishingItemDelivery",
			"RogueTokenSelect", "SlashAndTower", "BossRushPlayInfo", "GravityFlipControl", "PermanentRogueAbilitySelect", "PermanentRogueShop", "PermanentRogueRandomEvent", "PermanentRogueActivityIntroduce", "PermanentRogueSettlement", "PermanentRogueTokenSelect",
			"CiacconaAvgSystemBoard", "CiacconaAvgChapterBoard", "DangoAbyssActivity", "PhantomBattleChallenge", "CoBathing", "PlotReview", "PlotReviewJumpTips", "MoraleSystem", "LifePointChallenge", "GreatSwordChallenge",
			"TrapDefenseMapChange", "HonamiStorySafeBag", "HonamiStoryFightPreparation", "HonamiStoryMascot", "HonamiStoryTalentTree", "HonamiStoryResourceStation", "HonamiStoryChooseLevel", "HonamiStoryWareHouse", "FindBug", "InfrastructureItemDelivery",
			"SurvivorsGameplay", "PhotographFightActivity", "TransitionPopup", "InfrActivityFinishInfrastructure", "Enrollment", "Motorcycle", "MotorcycleDiy", "Map", "AreaTerminalGamePlay", "GuessCardGamePlayView",
			"GuessJokerSelectRoleView", "ChangePhantomExhibitView", "ChangeWeaponExhibitView", "DrinksMixDrinksView", "DrinksSelectRoleView", "FurnitureDiyShop", "TakePhoto", "SpringFestivalBrochure", "SpringFestivalPictureAlbum", "PictureCaption",
			"Coop", "RhythmSpaceshipInMainStory", "DropCatchInMainStory", "TetrisBoardGameEndlessLevel", "VillageInfrMainView", "VillageInfrDelivery", "VillageInfrFinishConstruction", "InteractiveComic", "CyberpunkCollaborationVehicleShare", "CyberpunkCollaborationVehicleShareInProgress",
			"QuestBranch", "QuestBranchTips", "SheriffCriminalIdentityConfirmed", "SheriffAnomaly", "SheriffMainStoryError", "DollGrabDelivery", "WriteLetter", "MechascoutMindSpaceDungeon", "RoverRogueTrophy", "FoxFailureTips",
			"GiantDelivery", "DangoBrawlVictorySettlement", "DangoBrawlFailureSettlement", "InformationViewPopup", "DeliverItemProbeCollectibles", "HandBookPage", "HandBookTips", "DiceNpcBattlePreparation", "DiceBattle", "Newspaper",
			"PoolPartyWaterGunChooseLevel", "PoolPartySurfChooseLevel", "PoolPartyWoodenManChooseLevel", "PoolPartyMatch3ChooseLevel", "MechaUpgrade", "MonsterSettlementPhantomSuitSelect"
		};
	}
}
