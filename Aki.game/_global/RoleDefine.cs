using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleDefine : IStaticVariableResetter
{
	public const int HP_ATTR_ID = 2;

	public const int ATTACK_ATTR_ID = 7;

	public const int CRIT_ATTR_ID = 8;

	public const int DEF_ATTR_ID = 10;

	public const int RESPONSE_PROFICIENCY_ID = 13;

	public const int STRENGTH_MAX_ID = 69;

	public const int ROBOT_DATA_MIN_ID = 100000;

	public const int PROP_RATIO_PER = 10000;

	public const float MUL_RATIO = 0.0001f;

	public const string UI_ABP_PATH = "/Game/Aki/Character/Role/Common/ABP_PerformanceRole.ABP_PerformanceRole_C";

	public const string ROLE_CAMERA_SETTING_NAME = "1020";

	public const string ROLE_CHANGEROLE_BLENDNAME = "10007";

	public const int ROLE_CLOSE_CONFIRM = 591;

	private static EUiTabViewName[]? _UI_ROLE_CAN_ROTATE_TABVIEW;

	public static FName UI_SCENE_ROLE_TAG;

	public static FName UI_SKELETAL_OBSERVER_TAG;

	public static FName UI_CAMERA_TAG;

	public const string ROLE_MUTE_NATURE_AUDIO_GROUP = "mute_nature_voice";

	private static Dictionary<ETrialRoleType, string>? _trialRoleHexColor;

	private static Dictionary<ERoleViewSource, bool>? _RoleViewSourceHideRoleChange;

	private static Dictionary<ERoleViewSource, bool>? _RoleViewSourceHideHomeInInstance;

	public const string ROLE_ELEMENT_PREVIEW_AUDIO = "play_ui_switchelement_buttorn_click";

	private static string[]? _ROLE_ELEMENT_PRELOAD_EFFECT_KEYS;

	public static EUiTabViewName[] UI_ROLE_CAN_ROTATE_TABVIEW => _UI_ROLE_CAN_ROTATE_TABVIEW;

	public static Dictionary<ETrialRoleType, string> trialRoleHexColor => _trialRoleHexColor;

	public static Dictionary<ERoleViewSource, bool> RoleViewSourceHideRoleChange => _RoleViewSourceHideRoleChange;

	public static Dictionary<ERoleViewSource, bool> RoleViewSourceHideHomeInInstance => _RoleViewSourceHideHomeInInstance;

	public static string[] ROLE_ELEMENT_PRELOAD_EFFECT_KEYS => _ROLE_ELEMENT_PRELOAD_EFFECT_KEYS;

	static RoleDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UI_SCENE_ROLE_TAG = new FName("TsUiSceneRoleActor");
		UI_SKELETAL_OBSERVER_TAG = new FName("TsSkeletalObserver");
		UI_CAMERA_TAG = new FName("UICineCamera");
		_UI_ROLE_CAN_ROTATE_TABVIEW = new EUiTabViewName[3]
		{
			EUiTabViewName.RoleAttributeTabView,
			EUiTabViewName.RoleFavorTabView,
			EUiTabViewName.RolePreviewAttributeTabView
		};
		_trialRoleHexColor = new Dictionary<ETrialRoleType, string>
		{
			{
				ETrialRoleType.NormalTrial,
				"ffffff"
			},
			{
				ETrialRoleType.NewbieSupportTrial,
				"fffca0"
			},
			{
				ETrialRoleType.ReturnSupportTrial,
				"bcf3ff"
			},
			{
				ETrialRoleType.NewbieSupportTrialV2,
				"fffca0"
			}
		};
		_RoleViewSourceHideRoleChange = new Dictionary<ERoleViewSource, bool>
		{
			{
				ERoleViewSource.Normal,
				false
			},
			{
				ERoleViewSource.WheelTower,
				true
			},
			{
				ERoleViewSource.BabelTower,
				true
			},
			{
				ERoleViewSource.FarmGold,
				true
			}
		};
		_RoleViewSourceHideHomeInInstance = new Dictionary<ERoleViewSource, bool>
		{
			{
				ERoleViewSource.Normal,
				false
			},
			{
				ERoleViewSource.WheelTower,
				false
			},
			{
				ERoleViewSource.BabelTower,
				true
			},
			{
				ERoleViewSource.FarmGold,
				true
			}
		};
		_ROLE_ELEMENT_PRELOAD_EFFECT_KEYS = new string[5] { "AttributePreviewHandEffect", "AttributePreviewDissipateHandEffect", "AttributePreviewBodyEffect", "AttributeSwitchBodyEffect", "AttributeSwitchHandEffect" };
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UI_SCENE_ROLE_TAG = default;
		UI_SKELETAL_OBSERVER_TAG = default;
		UI_CAMERA_TAG = default;
		_UI_ROLE_CAN_ROTATE_TABVIEW = null;
		_trialRoleHexColor = null;
		_RoleViewSourceHideRoleChange = null;
		_RoleViewSourceHideHomeInInstance = null;
		_ROLE_ELEMENT_PRELOAD_EFFECT_KEYS = null;
	}
}
