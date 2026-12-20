using System;

namespace Aki.TDConfigMgr.Action;

public static class ELeisureInteractExtensions
{
	public static string ToEnumString(this ELeisureInteract value)
	{
		return value switch
		{
			ELeisureInteract.CustomSkill => "CustomSkill", 
			ELeisureInteract.SitDown => "SitDown", 
			ELeisureInteract.SitOnGround => "SitOnGround", 
			ELeisureInteract.Bounce => "Bounce", 
			ELeisureInteract.Catapult => "Catapult", 
			ELeisureInteract.SuperCatapult => "SuperCatapult", 
			ELeisureInteract.MotorBounce => "MotorBounce", 
			ELeisureInteract.MotorCatapult => "MotorCatapult", 
			ELeisureInteract.Manipulate => "Manipulate", 
			ELeisureInteract.StandControl => "StandControl", 
			ELeisureInteract.StandControl2 => "StandControl2", 
			ELeisureInteract.Soar => "Soar", 
			ELeisureInteract.Soar2 => "Soar2", 
			ELeisureInteract.Glide => "Glide", 
			ELeisureInteract.HookLock => "HookLock", 
			ELeisureInteract.KiteHook => "KiteHook", 
			ELeisureInteract.GetUp => "GetUp", 
			ELeisureInteract.FailurePose => "FailurePose", 
			ELeisureInteract.GameplayPose1 => "GameplayPose1", 
			ELeisureInteract.GameplayPose2 => "GameplayPose2", 
			ELeisureInteract.GameplayPose3 => "GameplayPose3", 
			ELeisureInteract.FaithJump => "FaithJump", 
			ELeisureInteract.WindProtagonistParkour1 => "WindProtagonistParkour1", 
			ELeisureInteract.WindProtagonistParkour2 => "WindProtagonistParkour2", 
			ELeisureInteract.WindProtagonistParkour3 => "WindProtagonistParkour3", 
			ELeisureInteract.WindProtagonistParkour4 => "WindProtagonistParkour4", 
			ELeisureInteract.WindProtagonistParkour5 => "WindProtagonistParkour5", 
			ELeisureInteract.PainCoveringHead => "PainCoveringHead", 
			ELeisureInteract.Swing => "Swing", 
			ELeisureInteract.SwingGetUp => "SwingGetUp", 
			ELeisureInteract.MotorEnterSlide => "MotorEnterSlide", 
			ELeisureInteract.QiuyuanLongPressQinggong => "QiuyuanLongPressQinggong", 
			ELeisureInteract.QiuyuanQinggongEnd => "QiuyuanQinggongEnd", 
			ELeisureInteract.QiuyuanQinggongExploration1 => "QiuyuanQinggongExploration1", 
			ELeisureInteract.QiuyuanQinggongExploration2 => "QiuyuanQinggongExploration2", 
			ELeisureInteract.QiuyuanQinggongExploration3 => "QiuyuanQinggongExploration3", 
			ELeisureInteract.QiuyuanQinggongExploration4 => "QiuyuanQinggongExploration4", 
			ELeisureInteract.QiuyuanQinggongStraight => "QiuyuanQinggongStraight", 
			ELeisureInteract.QiuyuanQinggongHovering => "QiuyuanQinggongHovering", 
			ELeisureInteract.SunPalaceInteract => "SunPalaceInteract", 
			ELeisureInteract.LandSlide => "Slide", 
			ELeisureInteract.LandSlideEnd => "LandSlideEnd", 
			ELeisureInteract.RideMotorcycle => "RideMotorcycle", 
			ELeisureInteract.GetOffMotorcycle => "GetOffMotorcycle", 
			ELeisureInteract.MoneHackingDoor => "MoneHackingDoor", 
			ELeisureInteract.MotorSoar => "MotorSoar", 
			ELeisureInteract.ParticipateGroupPatrol => "ParticipateGroupPatrol", 
			ELeisureInteract.FoxPickUp => "FoxPickUp", 
			ELeisureInteract.FoxPutDown => "FoxPutDown", 
			ELeisureInteract.FoxPushBox => "FoxPushBox", 
			ELeisureInteract.FoxReversePush => "FoxReversePush", 
			ELeisureInteract.FoxAutoJump => "FoxAutoJump", 
			ELeisureInteract.MechStunt => "MechStunt", 
			ELeisureInteract.MechEscortFly => "MechEscortFly", 
			ELeisureInteract.PickUpPhoto => "PickUpPhoto", 
			ELeisureInteract.BezierMove => "BezierMove", 
			_ => value.ToString(), 
		};
	}

	public static ELeisureInteract FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELeisureInteract 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELeisureInteract value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELeisureInteract.CustomSkill;
			return false;
		}
		switch (name)
		{
		case "CustomSkill":
			value = ELeisureInteract.CustomSkill;
			return true;
		case "SitDown":
			value = ELeisureInteract.SitDown;
			return true;
		case "SitOnGround":
			value = ELeisureInteract.SitOnGround;
			return true;
		case "Bounce":
			value = ELeisureInteract.Bounce;
			return true;
		case "Catapult":
			value = ELeisureInteract.Catapult;
			return true;
		case "SuperCatapult":
			value = ELeisureInteract.SuperCatapult;
			return true;
		case "MotorBounce":
			value = ELeisureInteract.MotorBounce;
			return true;
		case "MotorCatapult":
			value = ELeisureInteract.MotorCatapult;
			return true;
		case "Manipulate":
			value = ELeisureInteract.Manipulate;
			return true;
		case "StandControl":
			value = ELeisureInteract.StandControl;
			return true;
		case "StandControl2":
			value = ELeisureInteract.StandControl2;
			return true;
		case "Soar":
			value = ELeisureInteract.Soar;
			return true;
		case "Soar2":
			value = ELeisureInteract.Soar2;
			return true;
		case "Glide":
			value = ELeisureInteract.Glide;
			return true;
		case "HookLock":
			value = ELeisureInteract.HookLock;
			return true;
		case "KiteHook":
			value = ELeisureInteract.KiteHook;
			return true;
		case "GetUp":
			value = ELeisureInteract.GetUp;
			return true;
		case "FailurePose":
			value = ELeisureInteract.FailurePose;
			return true;
		case "GameplayPose1":
			value = ELeisureInteract.GameplayPose1;
			return true;
		case "GameplayPose2":
			value = ELeisureInteract.GameplayPose2;
			return true;
		case "GameplayPose3":
			value = ELeisureInteract.GameplayPose3;
			return true;
		case "FaithJump":
			value = ELeisureInteract.FaithJump;
			return true;
		case "WindProtagonistParkour1":
			value = ELeisureInteract.WindProtagonistParkour1;
			return true;
		case "WindProtagonistParkour2":
			value = ELeisureInteract.WindProtagonistParkour2;
			return true;
		case "WindProtagonistParkour3":
			value = ELeisureInteract.WindProtagonistParkour3;
			return true;
		case "WindProtagonistParkour4":
			value = ELeisureInteract.WindProtagonistParkour4;
			return true;
		case "WindProtagonistParkour5":
			value = ELeisureInteract.WindProtagonistParkour5;
			return true;
		case "PainCoveringHead":
			value = ELeisureInteract.PainCoveringHead;
			return true;
		case "Swing":
			value = ELeisureInteract.Swing;
			return true;
		case "SwingGetUp":
			value = ELeisureInteract.SwingGetUp;
			return true;
		case "MotorEnterSlide":
			value = ELeisureInteract.MotorEnterSlide;
			return true;
		case "QiuyuanLongPressQinggong":
			value = ELeisureInteract.QiuyuanLongPressQinggong;
			return true;
		case "QiuyuanQinggongEnd":
			value = ELeisureInteract.QiuyuanQinggongEnd;
			return true;
		case "QiuyuanQinggongExploration1":
			value = ELeisureInteract.QiuyuanQinggongExploration1;
			return true;
		case "QiuyuanQinggongExploration2":
			value = ELeisureInteract.QiuyuanQinggongExploration2;
			return true;
		case "QiuyuanQinggongExploration3":
			value = ELeisureInteract.QiuyuanQinggongExploration3;
			return true;
		case "QiuyuanQinggongExploration4":
			value = ELeisureInteract.QiuyuanQinggongExploration4;
			return true;
		case "QiuyuanQinggongStraight":
			value = ELeisureInteract.QiuyuanQinggongStraight;
			return true;
		case "QiuyuanQinggongHovering":
			value = ELeisureInteract.QiuyuanQinggongHovering;
			return true;
		case "SunPalaceInteract":
			value = ELeisureInteract.SunPalaceInteract;
			return true;
		case "Slide":
			value = ELeisureInteract.LandSlide;
			return true;
		case "LandSlideEnd":
			value = ELeisureInteract.LandSlideEnd;
			return true;
		case "RideMotorcycle":
			value = ELeisureInteract.RideMotorcycle;
			return true;
		case "GetOffMotorcycle":
			value = ELeisureInteract.GetOffMotorcycle;
			return true;
		case "MoneHackingDoor":
			value = ELeisureInteract.MoneHackingDoor;
			return true;
		case "MotorSoar":
			value = ELeisureInteract.MotorSoar;
			return true;
		case "ParticipateGroupPatrol":
			value = ELeisureInteract.ParticipateGroupPatrol;
			return true;
		case "FoxPickUp":
			value = ELeisureInteract.FoxPickUp;
			return true;
		case "FoxPutDown":
			value = ELeisureInteract.FoxPutDown;
			return true;
		case "FoxPushBox":
			value = ELeisureInteract.FoxPushBox;
			return true;
		case "FoxReversePush":
			value = ELeisureInteract.FoxReversePush;
			return true;
		case "FoxAutoJump":
			value = ELeisureInteract.FoxAutoJump;
			return true;
		case "MechStunt":
			value = ELeisureInteract.MechStunt;
			return true;
		case "MechEscortFly":
			value = ELeisureInteract.MechEscortFly;
			return true;
		case "PickUpPhoto":
			value = ELeisureInteract.PickUpPhoto;
			return true;
		case "BezierMove":
			value = ELeisureInteract.BezierMove;
			return true;
		default:
			value = ELeisureInteract.CustomSkill;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[56]
		{
			"CustomSkill", "SitDown", "SitOnGround", "Bounce", "Catapult", "SuperCatapult", "MotorBounce", "MotorCatapult", "Manipulate", "StandControl",
			"StandControl2", "Soar", "Soar2", "Glide", "HookLock", "KiteHook", "GetUp", "FailurePose", "GameplayPose1", "GameplayPose2",
			"GameplayPose3", "FaithJump", "WindProtagonistParkour1", "WindProtagonistParkour2", "WindProtagonistParkour3", "WindProtagonistParkour4", "WindProtagonistParkour5", "PainCoveringHead", "Swing", "SwingGetUp",
			"MotorEnterSlide", "QiuyuanLongPressQinggong", "QiuyuanQinggongEnd", "QiuyuanQinggongExploration1", "QiuyuanQinggongExploration2", "QiuyuanQinggongExploration3", "QiuyuanQinggongExploration4", "QiuyuanQinggongStraight", "QiuyuanQinggongHovering", "SunPalaceInteract",
			"Slide", "LandSlideEnd", "RideMotorcycle", "GetOffMotorcycle", "MoneHackingDoor", "MotorSoar", "ParticipateGroupPatrol", "FoxPickUp", "FoxPutDown", "FoxPushBox",
			"FoxReversePush", "FoxAutoJump", "MechStunt", "MechEscortFly", "PickUpPhoto", "BezierMove"
		};
	}

	public static ELeisureInteract[] GetValues()
	{
		return new ELeisureInteract[56]
		{
			ELeisureInteract.CustomSkill,
			ELeisureInteract.SitDown,
			ELeisureInteract.SitOnGround,
			ELeisureInteract.Bounce,
			ELeisureInteract.Catapult,
			ELeisureInteract.SuperCatapult,
			ELeisureInteract.MotorBounce,
			ELeisureInteract.MotorCatapult,
			ELeisureInteract.Manipulate,
			ELeisureInteract.StandControl,
			ELeisureInteract.StandControl2,
			ELeisureInteract.Soar,
			ELeisureInteract.Soar2,
			ELeisureInteract.Glide,
			ELeisureInteract.HookLock,
			ELeisureInteract.KiteHook,
			ELeisureInteract.GetUp,
			ELeisureInteract.FailurePose,
			ELeisureInteract.GameplayPose1,
			ELeisureInteract.GameplayPose2,
			ELeisureInteract.GameplayPose3,
			ELeisureInteract.FaithJump,
			ELeisureInteract.WindProtagonistParkour1,
			ELeisureInteract.WindProtagonistParkour2,
			ELeisureInteract.WindProtagonistParkour3,
			ELeisureInteract.WindProtagonistParkour4,
			ELeisureInteract.WindProtagonistParkour5,
			ELeisureInteract.PainCoveringHead,
			ELeisureInteract.Swing,
			ELeisureInteract.SwingGetUp,
			ELeisureInteract.MotorEnterSlide,
			ELeisureInteract.QiuyuanLongPressQinggong,
			ELeisureInteract.QiuyuanQinggongEnd,
			ELeisureInteract.QiuyuanQinggongExploration1,
			ELeisureInteract.QiuyuanQinggongExploration2,
			ELeisureInteract.QiuyuanQinggongExploration3,
			ELeisureInteract.QiuyuanQinggongExploration4,
			ELeisureInteract.QiuyuanQinggongStraight,
			ELeisureInteract.QiuyuanQinggongHovering,
			ELeisureInteract.SunPalaceInteract,
			ELeisureInteract.LandSlide,
			ELeisureInteract.LandSlideEnd,
			ELeisureInteract.RideMotorcycle,
			ELeisureInteract.GetOffMotorcycle,
			ELeisureInteract.MoneHackingDoor,
			ELeisureInteract.MotorSoar,
			ELeisureInteract.ParticipateGroupPatrol,
			ELeisureInteract.FoxPickUp,
			ELeisureInteract.FoxPutDown,
			ELeisureInteract.FoxPushBox,
			ELeisureInteract.FoxReversePush,
			ELeisureInteract.FoxAutoJump,
			ELeisureInteract.MechStunt,
			ELeisureInteract.MechEscortFly,
			ELeisureInteract.PickUpPhoto,
			ELeisureInteract.BezierMove
		};
	}

	public static string[] GetNames()
	{
		return new string[56]
		{
			"CustomSkill", "SitDown", "SitOnGround", "Bounce", "Catapult", "SuperCatapult", "MotorBounce", "MotorCatapult", "Manipulate", "StandControl",
			"StandControl2", "Soar", "Soar2", "Glide", "HookLock", "KiteHook", "GetUp", "FailurePose", "GameplayPose1", "GameplayPose2",
			"GameplayPose3", "FaithJump", "WindProtagonistParkour1", "WindProtagonistParkour2", "WindProtagonistParkour3", "WindProtagonistParkour4", "WindProtagonistParkour5", "PainCoveringHead", "Swing", "SwingGetUp",
			"MotorEnterSlide", "QiuyuanLongPressQinggong", "QiuyuanQinggongEnd", "QiuyuanQinggongExploration1", "QiuyuanQinggongExploration2", "QiuyuanQinggongExploration3", "QiuyuanQinggongExploration4", "QiuyuanQinggongStraight", "QiuyuanQinggongHovering", "SunPalaceInteract",
			"LandSlide", "LandSlideEnd", "RideMotorcycle", "GetOffMotorcycle", "MoneHackingDoor", "MotorSoar", "ParticipateGroupPatrol", "FoxPickUp", "FoxPutDown", "FoxPushBox",
			"FoxReversePush", "FoxAutoJump", "MechStunt", "MechEscortFly", "PickUpPhoto", "BezierMove"
		};
	}
}
