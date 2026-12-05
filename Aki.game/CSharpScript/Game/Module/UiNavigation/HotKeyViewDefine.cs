using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.UiNavigation;

public class HotKeyViewDefine
{
	[Flags]
	public enum ELogicMode
	{
		Min = 0,
		SelfActive = 1,
		ListenerActive = 2,
		BlockView = 4,
		ListenerNotifyShield = 8,
		LogicByNoController = 0x10,
		NoText = 0x20,
		ConfigShield = 0x40,
		CustomShield = 0x80,
		ShowMouseShield = 0x100,
		Max = SelfActive | ShowMouseShield
	}

	public enum EHotKeyApplicableType
	{
		KeyboardAndHandle,
		OnlyKeyboard,
		OnlyHandle,
		OnlyKeyboardTransparent,
		OnlyHandleTransparent,
		KeyboardAndHandleTransparent,
		OnlyKeyboardTransparentExceptLongPress
	}

	public class EHotKeyModeDefine
	{
		public const string SingleHotKey = "SingleHotKey";

		public const string MultipleHotKey = "MultipleHotKey";
	}

	public enum EHotKeyAxisDirectionType
	{
		All,
		Reverse,
		Positive
	}

	public class EHotKeyFunctionType
	{
		public const string MarkBookNext = "MarkBookNext";

		public const string MarkBookPrev = "MarkBookPrev";

		public const string NavigationNext = "NavigationNext";

		public const string NavigationUpNext = "NavigationUpNext";

		public const string NavigationDownNext = "NavigationDownNext";

		public const string NavigationLeftNext = "NavigationLeftNext";

		public const string NavigationPrev = "NavigationPrev";

		public const string NavigationRightPrev = "NavigationRightPrev";

		public const string NavigationRightPrevLink = "NavigationRightPrevLink";

		public const string NavigationInside = "NavigationInside";

		public const string Back = "Back";

		public const string Interact = "Interact";

		public const string ClickButton = "ClickButton";

		public const string ClickButtonInScroll = "ClickButtonInScroll";

		public const string ClickButtonInside = "ClickButtonInside";

		public const string ScrollBar = "ScrollBar";

		public const string ScrollBarInside = "ScrollBarInside";

		public const string ScrollSwitch = "ScrollSwitch";

		public const string HorizontalScrollBar = "HorizontalScrollBar";

		public const string VerticalScrollBar = "VerticalScrollBar";

		public const string InteractRelease = "InteractRelease";

		public const string InteractReleaseWithoutInterrupt = "InteractReleaseWithoutInterrupt";

		public const string ClickButtonRelease = "ClickButtonRelease";

		public const string ClickButtonInScrollRelease = "ClickButtonInScrollRelease";

		public const string ClickButtonInsideRelease = "ClickButtonInsideRelease";

		public const string MarkBookNextRelease = "MarkBookNextRelease";

		public const string MarkBookPrevRelease = "MarkBookPrevRelease";

		public const string LongPress = "LongPress";

		public const string LongPressInside = "LongPressInside";

		public const string InteractWheel = "InteractWheel";

		public const string SliderIncrease = "SliderIncrease";

		public const string SliderIncreaseInside = "SliderIncreaseInside";

		public const string SliderReduce = "SliderReduce";

		public const string SliderReduceInside = "SliderReduceInside";

		public const string SliderIncreaseReverse = "SliderIncreaseReverse";

		public const string SliderReduceReverse = "SliderReduceReverse";

		public const string LongTimeToTrigger = "LongTimeToTrigger";

		public const string LongTimeToTriggerInScroll = "LongTimeToTriggerInScroll";

		public const string TextInput = "TextInput";

		public const string TextInputInside = "TextInputInside";

		public const string FreeDrag2D = "FreeDrag2D";

		public const string DraggablePrev = "DraggablePrev";

		public const string DraggableNext = "DraggableNext";

		public const string DraggablePrevInside = "DraggablePrevInside";

		public const string DraggableNextInside = "DraggableNextInside";

		public const string StaticJoyStickLeft = "StaticJoyStickLeft";

		public const string StaticJoyStickRight = "StaticJoyStickRight";

		public const string Mask = "Mask";

		public const string ShowOnly = "ShowOnly";

		public const string WorldMapShowOnly = "WorldMapShowOnly";

		public const string ShowOnlyLink = "ShowOnlyLink";

		public const string FollowItem = "FollowItem";

		public const string BagTagNavigationNext = "BagTagNavigationNext";

		public const string CommonConsumeNavigationNext = "CommonConsumeNavigationNext";

		public const string CommonConsumeNavigationInsideNext = "CommonConsumeNavigationInsideNext";

		public const string NavigationNextLatest = "NavigationNextLatest";

		public const string BattleViewCamera = "BattleViewCamera";

		public const string RouletteNavigation = "RouletteNavigation";

		public const string SettingSliderIncreaseInside = "SettingSliderIncreaseInside";

		public const string SettingSliderReduceInside = "SettingSliderReduceInside";

		public const string SettingSliderIncreaseReverseInside = "SettingSliderIncreaseReverseInside";

		public const string SettingSliderReduceReverseInside = "SettingSliderReduceReverseInside";

		public const string SettingSliderIncrease = "SettingSliderIncrease";

		public const string SettingSliderReduce = "SettingSliderReduce";

		public const string SettingSliderIncreaseReverse = "SettingSliderIncreaseReverse";

		public const string SettingSliderReduceReverse = "SettingSliderReduceReverse";

		public const string RewardTake = "RewardTake";

		public const string CommonFilterReset = "CommonFilterReset";

		public const string MapCheck = "MapCheck";

		public const string MapFocusPlayer = "MapFocusPlayer";

		public const string MapMoveForward = "MapMoveForward";

		public const string MapMoveRight = "MapMoveRight";

		public const string MapZoom = "MapZoom";

		public const string RoleLookUp = "RoleLookUp";

		public const string RoleTurn = "RoleTurn";

		public const string RoleZoom = "RoleZoom";

		public const string RoleReset = "RoleReset";

		public const string GamepadMoveForward = "GamepadMoveForward";

		public const string GamepadMoveRight = "GamepadMoveRight";

		public const string GamepadCheck = "GamepadCheck";

		public const string GamepadCheckDrag = "GamepadCheckDrag";

		public const string GamepadWheel = "GamepadWheel";

		public const string GamepadClick = "GamepadClick";

		public const string PlotMoveForward = "PlotMoveForward";

		public const string PlotMoveRight = "PlotMoveRight";

		public const string PlotZoom = "PlotZoom";

		public const string PlotNextPage = "PlotNextPage";

		public const string OpenRouletteSetView = "OpenRouletteSetView";

		public const string RouletteSwitchToggle = "RouletteSwitchToggle";

		public const string PhotographSetVisible = "PhotographSetVisible";

		public const string PhotoMenu = "PhotoMenu";

		public const string SelectPhotoStickerItem = "SelectPhotoStickerItem";

		public const string DeselectPhotoStickerItem = "DeselectPhotoStickerItem";

		public const string PhotoStickerItemScaleIncrease = "PhotoStickerItemScaleIncrease";

		public const string PhotoStickerItemScaleReduce = "PhotoStickerItemScaleReduce";

		public const string MapTravelTaskNavigationNext = "MapTravelTaskNavigationNext";

		public const string ShipTowerSwitchRightTeam = "ShipTowerSwitchRightTeam";

		public const string ShipTowerAutoLeftTeam = "ShipTowerAutoLeftTeam";

		public const string OpenTermExplanationView = "OpenTermExplanationView";

		public const string MapRogueQuicklyMove = "MapRogueQuicklyMove";

		public const string MapDragForward = "MapDragForward";

		public const string MapDragRight = "MapDragRight";

		public const string DangoLevelUp = "DangoLevelUp";

		public const string DangoShop = "DangoShop";

		public const string PhantomArenaBattleCardTips = "PhantomArenaBattleCardTips";

		public const string PhantomArenaBattleCardCancel = "PhantomArenaBattleCardCancel";

		public const string PhantomArenaBattleCardSelect = "PhantomArenaBattleCardSelect";

		public const string PhantomArenaBattleLayoutHoist = "PhantomArenaBattleLayoutHoist";

		public const string PhantomArenaBattleCardRecycle = "PhantomArenaBattleCardRecycle";

		public const string PhantomArenaCardInfo = "PhantomArenaCardInfo";

		public const string PhantomArenaBattleNavigationNext = "PhantomArenaBattleNavigationNext";

		public const string PhonePetInteract = "PhonePetInteract";

		public const string SeekTraceMoveUp = "SeekTraceMoveUp";

		public const string SeekTraceMoveDown = "SeekTraceMoveDown";

		public const string SeekTraceMoveLeft = "SeekTraceMoveLeft";

		public const string SeekTraceMoveRight = "SeekTraceMoveRight";

		public const string SeekTraceSelectItem = "SeekTraceSelectItem";

		public const string SeekTraceResetItem = "SeekTraceResetItem";

		public const string HonamiStoryMoveLeft = "HonamiStoryMoveLeft";

		public const string HonamiStoryMoveRight = "HonamiStoryMoveRight";

		public const string HonamiStoryPickUpDown = "HonamiStoryPickUpDown";

		public const string HonamiStoryQuickEquip = "HonamiStoryQuickEquip";

		public const string HonamiStoryQuickEquipOff = "HonamiStoryQuickEquipOff";

		public const string HonamiStoryDiscard = "HonamiStoryDiscard";

		public const string HonamiStoryLock = "HonamiStoryLock";

		public const string HonamiStoryCancel = "HonamiStoryCancel";

		public const string HonamiStoryLook = "HonamiStoryLook";

		public const string HonamiStoryCollect = "HonamiStoryCollect";

		public const string HonamiStorySell = "HonamiStorySell";

		public const string HonamiStoryCancelShowOnly = "HonamiStoryCancelShowOnly";

		public const string TeachScrollMove = "TeachScrollMove";

		public const string CloseButton = "CloseButton";

		public const string KujiLongTimeToTrigger = "KujiLongTimeToTrigger";

		public const string AutoPilotRideShareBtn = "AutoPilotRideShareBtn";

		public const string MotorMusicSortDragCancel = "MotorMusicSortDragCancel";

		public const string FormationChoseRole = "FormationChoseRole";

		public const string FormationCancelChoseRole = "FormationCancelChoseRole";

		public const string FormationEditSort = "FormationEditSort";

		public const string FormationEditSortMove = "FormationEditSortMove";

		public const string FormationEditSortConfirm = "FormationEditSortConfirm";

		public const string FormationEditSortCancel = "FormationEditSortCancel";

		public const string ProjectionPhotoItemDragCancel = "ProjectionPhotoItemDragCancel";

		public const string ZitherHighPitch = "ZitherHighPitch";

		public const string ZitherCameraZoom = "ZitherCameraZoom";

		public const string ZitherLowPitch = "ZitherLowPitch";

		public const string MatchThreeSwapPiece = "MatchThreeSwapPiece";

		public const string DangobrawlJumpBackpack = "DangobrawlJumpBackpack";

		public const string DangobrawlJumpShop = "DangobrawlJumpShop";

		public const string DangobrawlJumpBench = "DangobrawlJumpBench";

		public const string DangobrawlJumpQucikCombine = "DangobrawlJumpQucikCombine";

		public const string DangobrawlMoveRotate = "DangobrawlMoveRotate";

		public const string DangobrawlLockShopGoods = "DangobrawlLockShopGoods";

		public const string DangobrawlOpenCombineTips = "DangobrawlOpenCombineTips";

		public const string DangobrawlCancel = "DangobrawlCancel";

		public const string DangobrawlReplace = "DangobrawlReplace";

		public const string DangobrawlStartFight = "DangobrawlStartFight";

		public const string DangobrawlOpenItemTips = "DangobrawlOpenItemTips";

		public const string TetrisRotate = "TetrisRotate";

		public const string TetrisPickShape = "TetrisPickShape";
	}

	public enum EHotKeyType
	{
		Multiple
	}

	public const string SPECIAL_TEXT = "Hide";

	public const string ANY_KEY = "AnyKey";

	public const string EXIT_TAG = "tag1";

	public const string HOME_TAG = "tag_home";

	public const int ID_SEGMENT = 10000;

	public static readonly IReadOnlyDictionary<ELogicMode, string> LogicModeLogString = new Dictionary<ELogicMode, string>
	{
		{
			ELogicMode.Min,
			"None"
		},
		{
			ELogicMode.SelfActive,
			"自身显隐状态"
		},
		{
			ELogicMode.ListenerActive,
			"监听组件控制显隐"
		},
		{
			ELogicMode.BlockView,
			"界面阻挡/切换"
		},
		{
			ELogicMode.ListenerNotifyShield,
			"被监听组件通知屏蔽"
		},
		{
			ELogicMode.LogicByNoController,
			"控制器屏蔽"
		},
		{
			ELogicMode.NoText,
			"文本屏蔽"
		},
		{
			ELogicMode.ConfigShield,
			"表格配置操作类型屏蔽"
		},
		{
			ELogicMode.CustomShield,
			"业务自定义屏蔽"
		},
		{
			ELogicMode.ShowMouseShield,
			"呼出鼠标屏蔽"
		},
		{
			ELogicMode.Max,
			"None"
		}
	};
}
