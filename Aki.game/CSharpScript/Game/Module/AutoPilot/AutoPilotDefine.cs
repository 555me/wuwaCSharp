using System.Collections.Generic;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotDefine
{
	[EnumExtensions]
	public enum EAutoPilotResourceId
	{
		[EnumStringMember("UiItem_AutocruiseNavBtn")]
		AutoPilotNavBtn,
		[EnumStringMember("PnlSetOutBtn")]
		AutoPilotGoBtnGroup,
		[EnumStringMember("UiItem_AutoPilot_Line")]
		AutoPilotLineComp,
		[EnumStringMember("UiItem_AutocruiseMark")]
		AutoPilotTrackMark,
		[EnumStringMember("UiView_MotorcycleAutoCruise")]
		AutoPilotView,
		[EnumStringMember("UiItem_MotorAutoCruise")]
		AutoPilotState
	}

	public class EAutoPilotTextId
	{
		public static readonly string TextAutoPilotTrack = "AutoPilot_NavigationConfirm";

		public static readonly string TextAutoPilotTrackOff = "AutoPilot_NavigationCancel";

		public static readonly string TextAutoPilotActivated = "AutoPilot_AreaNotSupported";

		public static readonly string TextAutoPilotForbidden = "AutoPilot_NavigationForbidden";

		public static readonly string TextCanAutoPilot = "AutoPilot_RoutePointTips";

		public static readonly string TextNotInAutoPilotArea = "AutoPilot_NotPermitted";

		public static readonly string TextNoCirclePath = "AutoPilot_LoopNotSupported";

		public static readonly string TextNotNearRoad = "AutoPilot_NotPermitted";

		public static readonly string TextQuitTips = "AutoPilot_QuitTips";

		public static readonly string TextMarkToGuide = "AutoPilot_MarkToGuide";

		public static readonly string TextDestState = "AutoPilot_PilotMode";

		public static readonly string TextLoopState = "AutoPilot_LoopPilotMode";

		public static readonly string TextNotValidRole = "AutoPilot_NotPermitted";

		public static readonly string TextInAutoPilot = "AutoPilot_NotPermitted";

		public static readonly string TextNoDest = "AutoPilot_NotPermitted";

		public static readonly string TextNoHighLightLine = "AutoPilot_NotPermitted";

		public static readonly string TextAutoPilotAreaIsolatedTips = "AutoPilot_AreaIsolatedTips";

		public static readonly string TextAutoPilotUnValidTooNearTips = "AutoPilot_OverCloseTips_1";

		public static readonly string TextCancelAutoPilotTooNearTips = "AutoPilot_OverCloseTips_2";
	}

	public interface IAutoPilotTrackingData
	{
		Vector TargetPos { get; set; }

		int MapId { get; set; }
	}

	public class AutoPilotTrackingData : IAutoPilotTrackingData
	{
		public required Vector TargetPos { get; set; }

		public required int MapId { get; set; }
	}

	public enum EDisableAutoPilotReason
	{
		NoCirclePath,
		NotInAutoPilotArea,
		NotNearRoad,
		NotValidRole,
		InAutoPilot,
		NoDest,
		NoHighLightLine
	}

	public interface IEnableAutoPilot
	{
		EEnableAutoPilot Value { get; set; }

		EDisableAutoPilotReason? DisableReason { get; set; }
	}

	public class EnableAutoPilot : IEnableAutoPilot
	{
		public required EEnableAutoPilot Value { get; set; }

		public EDisableAutoPilotReason? DisableReason { get; set; }
	}

	public interface IAutoPilotCircles
	{
		List<int> RoadBuildIdArray { get; set; }

		List<int> CircleIds { get; set; }
	}

	public class AutoPilotCircles : IAutoPilotCircles
	{
		public required List<int> RoadBuildIdArray { get; set; }

		public required List<int> CircleIds { get; set; }
	}

	public enum EAutoPilotState
	{
		None,
		Dest,
		Loop
	}

	public enum EEnableAutoPilot
	{
		Disable,
		Dest,
		Loop
	}

	public static readonly string STARTPOPINT_ICONPATH = "/Game/Aki/UI/UIResources/UiWorldMap/Atlas/Motorcycle/SP_IconWorldEnterPoint.SP_IconWorldEnterPoint";

	public static readonly string ENDPOINT_ICONPATH = "/Game/Aki/UI/UIResources/UiWorldMap/Atlas/Motorcycle/SP_IconWorldEndPoint.SP_IconWorldEndPoint";

	public static readonly int HIGHLIGHTLINEDISTANCEINTERVAL = 1250;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDisableAutoPilotReason, string> failReasonTxt = new Dictionary<EDisableAutoPilotReason, string>
	{
		{
			EDisableAutoPilotReason.NoCirclePath,
			EAutoPilotTextId.TextNoCirclePath
		},
		{
			EDisableAutoPilotReason.NotInAutoPilotArea,
			EAutoPilotTextId.TextNotInAutoPilotArea
		},
		{
			EDisableAutoPilotReason.NotNearRoad,
			EAutoPilotTextId.TextNotNearRoad
		},
		{
			EDisableAutoPilotReason.NotValidRole,
			EAutoPilotTextId.TextNotValidRole
		},
		{
			EDisableAutoPilotReason.InAutoPilot,
			EAutoPilotTextId.TextInAutoPilot
		},
		{
			EDisableAutoPilotReason.NoDest,
			EAutoPilotTextId.TextNoDest
		},
		{
			EDisableAutoPilotReason.NoHighLightLine,
			EAutoPilotTextId.TextNoHighLightLine
		}
	};

	public static readonly int SUMMONMOTOR_SKILLID = 800001;

	public static readonly string HIGHLIGHT_TAG_NAME = "角色.Common.技能通用标识.探索技能高亮黄色";

	public static readonly int FINDPATH_TICK_INTERVAL = 30;

	public static readonly float MOVIEMODE_UIVISIBLE_ANIM_TIME = 0.5f;

	public static readonly int autoPilotTag = GameplayTagDefine.EGameplayTagId["载具.摩托.自动巡航"];
}
