using System;
using System.Collections.Generic;
using CSharpScript.Game.InputSetting;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class PsGamepadItem : GamepadItemBase
{
	public class EChildType
	{
		public const int LeftStickSprite = 0;

		public const int RightStickSprite = 1;

		public const int UpSprite = 2;

		public const int DownSprite = 3;

		public const int LeftSprite = 4;

		public const int RightSprite = 5;

		public const int TopButtonSprite = 6;

		public const int BottomButtonSprite = 7;

		public const int LeftButtonSprite = 8;

		public const int RightButtonSprite = 9;

		public const int LaSprite = 10;

		public const int LbSprite = 11;

		public const int RaSprite = 12;

		public const int RbSprite = 13;

		public const int HomeButtonSprite = 14;

		public const int MiniRightButtonSprite = 15;

		public const int MiniLeftButtonSprite = 16;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUISprite)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(11, typeof(UUISprite)),
			(12, typeof(UUISprite)),
			(13, typeof(UUISprite)),
			(14, typeof(UUISprite)),
			(15, typeof(UUISprite)),
			(16, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		AddKeySprite(EKey.GenericUSBController_Axis1, GetSprite(0));
		AddKeySprite(EKey.GenericUSBController_Axis2, GetSprite(0));
		AddKeySprite(EKey.GenericUSBController_Axis3, GetSprite(1));
		AddKeySprite(EKey.GenericUSBController_Axis4, GetSprite(1));
		AddKeySprite(EKey.GenericUSBController_Axis5, GetSprite(0));
		AddKeySprite(EKey.GenericUSBController_Axis6, GetSprite(1));
		AddKeySprite(EKey.GenericUSBController_Button11, GetSprite(0));
		AddKeySprite(EKey.GenericUSBController_Button12, GetSprite(1));
		AddKeySprite(EKey.GenericUSBController_Button4, GetSprite(6));
		AddKeySprite(EKey.GenericUSBController_Button2, GetSprite(7));
		AddKeySprite(EKey.GenericUSBController_Button1, GetSprite(8));
		AddKeySprite(EKey.GenericUSBController_Button3, GetSprite(9));
		AddKeySprite(EKey.GenericUSBController_Button5, GetSprite(10));
		AddKeySprite(EKey.GenericUSBController_Button7, GetSprite(11));
		AddKeySprite(EKey.GenericUSBController_Button6, GetSprite(12));
		AddKeySprite(EKey.GenericUSBController_Button8, GetSprite(13));
		AddKeySprite(EKey.GenericUSBController_Button14, GetSprite(14));
		AddKeySprite(EKey.GenericUSBController_Button10, GetSprite(15));
		AddKeySprite(EKey.GenericUSBController_Button9, GetSprite(16));
		AddKeySprite(EKey.GenericUSBController_Button16, GetSprite(2));
		AddKeySprite(EKey.GenericUSBController_Button17, GetSprite(5));
		AddKeySprite(EKey.GenericUSBController_Button18, GetSprite(3));
		AddKeySprite(EKey.GenericUSBController_Button19, GetSprite(4));
		AddKeySprite(EKey.Gamepad_Left2D, GetSprite(0));
		AddKeySprite(EKey.Gamepad_LeftY, GetSprite(0));
		AddKeySprite(EKey.Gamepad_LeftX, GetSprite(0));
		AddKeySprite(EKey.Gamepad_LeftThumbstick, GetSprite(0));
		AddKeySprite(EKey.Gamepad_Right2D, GetSprite(1));
		AddKeySprite(EKey.Gamepad_RightY, GetSprite(1));
		AddKeySprite(EKey.Gamepad_RightX, GetSprite(1));
		AddKeySprite(EKey.Gamepad_RightThumbstick, GetSprite(1));
		AddKeySprite(EKey.Gamepad_DPad_Up, GetSprite(2));
		AddKeySprite(EKey.Gamepad_DPad_Down, GetSprite(3));
		AddKeySprite(EKey.Gamepad_DPad_Left, GetSprite(4));
		AddKeySprite(EKey.Gamepad_DPad_Right, GetSprite(5));
		AddKeySprite(EKey.Gamepad_FaceButton_Top, GetSprite(6));
		AddKeySprite(EKey.Gamepad_FaceButton_Bottom, GetSprite(7));
		AddKeySprite(EKey.Gamepad_FaceButton_Left, GetSprite(8));
		AddKeySprite(EKey.Gamepad_FaceButton_Right, GetSprite(9));
		AddKeySprite(EKey.Gamepad_LeftShoulder, GetSprite(10));
		AddKeySprite(EKey.Gamepad_LeftTriggerAxis, GetSprite(11));
		AddKeySprite(EKey.Gamepad_LeftTrigger, GetSprite(11));
		AddKeySprite(EKey.Gamepad_RightShoulder, GetSprite(12));
		AddKeySprite(EKey.Gamepad_RightTriggerAxis, GetSprite(13));
		AddKeySprite(EKey.Gamepad_RightTrigger, GetSprite(13));
		AddKeySprite(EKey.Gamepad_Special_Left, GetSprite(14));
		AddKeySprite(EKey.Gamepad_Special_Right, GetSprite(15));
	}
}
