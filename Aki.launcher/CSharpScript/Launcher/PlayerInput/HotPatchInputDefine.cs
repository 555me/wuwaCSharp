using System.Collections.Generic;

namespace CSharpScript.Launcher.PlayerInput;

public class HotPatchInputDefine : Singleton
{
	public const string ANY_KEY = "AnyKey";

	public const int SCROLLBAR_INTERVAL = 800;

	public readonly Dictionary<string, EMouseKey> pcInputMap = new Dictionary<string, EMouseKey> { ["UI左键点击"] = EMouseKey.LeftMouseButton };

	public readonly Dictionary<string, EGamepadKey> gamepadActionInputMap = new Dictionary<string, EGamepadKey>
	{
		["手柄右边上键"] = EGamepadKey.Gamepad_FaceButton_Top,
		["手柄右边左键"] = EGamepadKey.Gamepad_FaceButton_Left,
		["手柄右边右键"] = EGamepadKey.Gamepad_FaceButton_Right,
		["手柄右边下键"] = EGamepadKey.Gamepad_FaceButton_Bottom,
		["手柄左边上键"] = EGamepadKey.Gamepad_DPad_Up,
		["手柄左边左键"] = EGamepadKey.Gamepad_DPad_Left,
		["手柄左边右键"] = EGamepadKey.Gamepad_DPad_Right,
		["手柄左边下键"] = EGamepadKey.Gamepad_DPad_Down,
		["手柄左摇杆上"] = EGamepadKey.Gamepad_LeftStick_Up,
		["手柄左摇杆下"] = EGamepadKey.Gamepad_LeftStick_Down,
		["手柄LB"] = EGamepadKey.Gamepad_LeftShoulder,
		["手柄LT"] = EGamepadKey.Gamepad_LeftTrigger,
		["手柄RB"] = EGamepadKey.Gamepad_RightShoulder,
		["手柄RT"] = EGamepadKey.Gamepad_RightTrigger
	};

	public readonly Dictionary<string, (string, int)> gamepadAxisInputMap = new Dictionary<string, (string, int)>
	{
		["手柄右摇杆垂直方向"] = ("Gamepad_RightY", 1),
		["手柄左摇杆垂直方向"] = ("Gamepad_LeftY", 1)
	};

	public readonly Dictionary<EGamepadKey, IKeyPath> gamepadKeyPathMap = new Dictionary<EGamepadKey, IKeyPath>
	{
		[EGamepadKey.Gamepad_FaceButton_Top] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_XboxGamepad_FaceButton_Top_UI.T_IconPcBtn_XboxGamepad_FaceButton_Top_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsJian_UI.T_IconPcBtn_PsJian_UI"
		},
		[EGamepadKey.Gamepad_FaceButton_Left] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_XboxGamepad_FaceButton_Left_UI.T_IconPcBtn_XboxGamepad_FaceButton_Left_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsKuang_UI.T_IconPcBtn_PsKuang_UI"
		},
		[EGamepadKey.Gamepad_FaceButton_Right] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_KeyB_UI.T_IconPcBtn_KeyB_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsYuan_UI.T_IconPcBtn_PsYuan_UI"
		},
		[EGamepadKey.Gamepad_FaceButton_Bottom] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_KeyA_UI.T_IconPcBtn_KeyA_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsCha_UI.T_IconPcBtn_PsCha_UI"
		},
		[EGamepadKey.Gamepad_LeftShoulder] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_XboxGamepad_LeftShoulder_UI.T_IconPcBtn_XboxGamepad_LeftShoulder_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsL1_UI.T_IconPcBtn_PsL1_UI"
		},
		[EGamepadKey.Gamepad_LeftTrigger] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_XboxGamepad_LeftTrigger_UI.T_IconPcBtn_XboxGamepad_LeftTrigger_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsL2_UI.T_IconPcBtn_PsL2_UI"
		},
		[EGamepadKey.Gamepad_RightShoulder] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_XboxGamepad_RightShoulder_UI.T_IconPcBtn_XboxGamepad_RightShoulder_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsR1_UI.T_IconPcBtn_PsR1_UI"
		},
		[EGamepadKey.Gamepad_RightTrigger] = new KeyPath
		{
			XBox = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_XboxGamepad_RightTrigger_UI.T_IconPcBtn_XboxGamepad_RightTrigger_UI",
			Ps = "/Game/Aki/UI/Module/HotFix/Image/T_IconPcBtn_PsR2_UI.T_IconPcBtn_PsR2_UI"
		}
	};

	private static HotPatchInputDefine? _instance;

	public static HotPatchInputDefine Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HotPatchInputDefine();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HotPatchInputDefine? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HotPatchInputDefine()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
