using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class InputDistributeDefine
{
	public static class InputDistributeTagDefine
	{
		public static class FightInputRoot
		{
			public static class ActionInput
			{
				public const string CharacterSkillInputTag = "FightInputRoot.FightInput.ActionInput.CharacterSkillInput";

				public const string VehicleMusicInputTag = "FightInputRoot.FightInput.ActionInput.VehicleMusicInputTag";
			}

			public static class AxisInput
			{
				public static class CameraInput
				{
					public const string CameraRotationTag = "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation";

					public const string CameraZoomTag = "FightInputRoot.FightInput.AxisInput.CameraInput.CameraZoom";
				}

				public const string CameraInputTag = "FightInputRoot.FightInput.AxisInput.CameraInput";

				public const string MoveInputTag = "FightInputRoot.FightInput.AxisInput.MoveInput";
			}

			public const string ActionInputTag = "FightInputRoot.FightInput.ActionInput";

			public const string AxisInputTag = "FightInputRoot.FightInput.AxisInput";
		}

		public static class UiInputRoot
		{
			public const string ShortcutKeyTag = "UiInputRoot.ShortcutKeyTag";

			public const string NavigationTag = "UiInputRoot.Navigation";

			public const string MouseInputTag = "UiInputRoot.MouseInputTag";
		}

		public const string FightInputRootTag = "FightInputRoot";

		public const string InteractionRootTag = "InteractionRoot";

		public const string UiInputRootTag = "UiInputRoot";

		public const string BlockAllInputTag = "BlockAllInputTag";
	}

	public enum EActionType
	{
		Press,
		Release
	}

	public enum ETouchType
	{
		TouchBegin,
		TouchEnd,
		TouchMove
	}

	public interface ITouchData
	{
		ETouchType TouchType { get; set; }

		int TouchId { get; set; }

		Vector TouchPosition { get; set; }
	}

	public class TouchData : ITouchData
	{
		public ETouchType TouchType { get; set; }

		public int TouchId { get; set; }

		public Vector TouchPosition { get; set; }
	}

	[StaticVariableRuleIgnore]
	public static readonly List<(string Tag, string? ParentTag)> InitializeInputDistributeTagDefine = new List<(string, string)>
	{
		("FightInputRoot", null),
		("FightInputRoot.FightInput.ActionInput", "FightInputRoot"),
		("FightInputRoot.FightInput.ActionInput.CharacterSkillInput", "FightInputRoot.FightInput.ActionInput"),
		("FightInputRoot.FightInput.ActionInput.VehicleMusicInputTag", "FightInputRoot.FightInput.ActionInput"),
		("FightInputRoot.FightInput.AxisInput", "FightInputRoot"),
		("FightInputRoot.FightInput.AxisInput.CameraInput", "FightInputRoot.FightInput.AxisInput"),
		("FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "FightInputRoot.FightInput.AxisInput.CameraInput"),
		("FightInputRoot.FightInput.AxisInput.CameraInput.CameraZoom", "FightInputRoot.FightInput.AxisInput.CameraInput"),
		("FightInputRoot.FightInput.AxisInput.MoveInput", "FightInputRoot.FightInput.AxisInput"),
		("InteractionRoot", null),
		("UiInputRoot", null),
		("UiInputRoot.ShortcutKeyTag", "UiInputRoot"),
		("UiInputRoot.MouseInputTag", "UiInputRoot"),
		("UiInputRoot.Navigation", "UiInputRoot"),
		("BlockAllInputTag", null)
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string?> touchTagMap = new Dictionary<int, string>
	{
		[0] = null,
		[1] = null,
		[2] = null,
		[3] = null,
		[4] = null,
		[5] = null,
		[6] = null,
		[7] = null,
		[8] = null,
		[9] = null
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, string?> keyTagMap = new Dictionary<string, string>
	{
		["Android_Back"] = null,
		["C"] = null
	};

	[StaticVariableRuleIgnore]
	public static readonly EEventName[] inputDistributeEvents = new EEventName[21]
	{
		EEventName.OnAddNotAllowFightInputViewName,
		EEventName.OnRemoveNotAllowFightInputViewName,
		EEventName.OnClearNotAllowFightInputViewName,
		EEventName.ShowHUD,
		EEventName.HideHUD,
		EEventName.ReConnectBegin,
		EEventName.ReConnectSuccess,
		EEventName.LogOut,
		EEventName.OnShowMouseCursor,
		EEventName.OnStartLoadingState,
		EEventName.OnFinishLoadingState,
		EEventName.WorldDone,
		EEventName.ResetModuleByResetToBattleView,
		EEventName.SdkKick,
		EEventName.CharOnRoleDrown,
		EEventName.OnPlotWaitViewDone,
		EEventName.ShowTypeChange,
		EEventName.OnCameraSequenceSetUiVisible,
		EEventName.OnEnterTransitionMap,
		EEventName.OnSequenceCameraStatus,
		EEventName.OnOnlyAllowFightInputStateChanged
	};

	[StaticVariableRuleIgnore]
	public const float AXIS_TOLERANCE = 0.02f;
}
