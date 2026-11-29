using System;

namespace CSharpScript.Game.InputSetting;

public readonly struct EKey : IEquatable<EKey>
{
	private readonly string _value;

	public static readonly EKey AnyKey = new EKey("AnyKey");

	public static readonly EKey MouseX = new EKey("MouseX");

	public static readonly EKey MouseY = new EKey("MouseY");

	public static readonly EKey Mouse2D = new EKey("Mouse2D");

	public static readonly EKey MouseScrollUp = new EKey("MouseScrollUp");

	public static readonly EKey MouseScrollDown = new EKey("MouseScrollDown");

	public static readonly EKey MouseWheelAxis = new EKey("MouseWheelAxis");

	public static readonly EKey LeftMouseButton = new EKey("LeftMouseButton");

	public static readonly EKey RightMouseButton = new EKey("RightMouseButton");

	public static readonly EKey MiddleMouseButton = new EKey("MiddleMouseButton");

	public static readonly EKey ThumbMouseButton = new EKey("ThumbMouseButton");

	public static readonly EKey ThumbMouseButton2 = new EKey("ThumbMouseButton2");

	public static readonly EKey BackSpace = new EKey("BackSpace");

	public static readonly EKey Tab = new EKey("Tab");

	public static readonly EKey Enter = new EKey("Enter");

	public static readonly EKey Pause = new EKey("Pause");

	public static readonly EKey CapsLock = new EKey("CapsLock");

	public static readonly EKey Escape = new EKey("Escape");

	public static readonly EKey SpaceBar = new EKey("SpaceBar");

	public static readonly EKey PageUp = new EKey("PageUp");

	public static readonly EKey PageDown = new EKey("PageDown");

	public static readonly EKey End = new EKey("End");

	public static readonly EKey Home = new EKey("Home");

	public static readonly EKey Left = new EKey("Left");

	public static readonly EKey Up = new EKey("Up");

	public static readonly EKey Right = new EKey("Right");

	public static readonly EKey Down = new EKey("Down");

	public static readonly EKey Insert = new EKey("Insert");

	public static readonly EKey Delete = new EKey("Delete");

	public static readonly EKey Zero = new EKey("Zero");

	public static readonly EKey One = new EKey("One");

	public static readonly EKey Two = new EKey("Two");

	public static readonly EKey Three = new EKey("Three");

	public static readonly EKey Four = new EKey("Four");

	public static readonly EKey Five = new EKey("Five");

	public static readonly EKey Six = new EKey("Six");

	public static readonly EKey Seven = new EKey("Seven");

	public static readonly EKey Eight = new EKey("Eight");

	public static readonly EKey Nine = new EKey("Nine");

	public static readonly EKey A = new EKey("A");

	public static readonly EKey B = new EKey("B");

	public static readonly EKey C = new EKey("C");

	public static readonly EKey D = new EKey("D");

	public static readonly EKey E = new EKey("E");

	public static readonly EKey F = new EKey("F");

	public static readonly EKey G = new EKey("G");

	public static readonly EKey H = new EKey("H");

	public static readonly EKey I = new EKey("I");

	public static readonly EKey J = new EKey("J");

	public static readonly EKey K = new EKey("K");

	public static readonly EKey L = new EKey("L");

	public static readonly EKey M = new EKey("M");

	public static readonly EKey N = new EKey("N");

	public static readonly EKey O = new EKey("O");

	public static readonly EKey P = new EKey("P");

	public static readonly EKey Q = new EKey("Q");

	public static readonly EKey R = new EKey("R");

	public static readonly EKey S = new EKey("S");

	public static readonly EKey T = new EKey("T");

	public static readonly EKey U = new EKey("U");

	public static readonly EKey V = new EKey("V");

	public static readonly EKey W = new EKey("W");

	public static readonly EKey X = new EKey("X");

	public static readonly EKey Y = new EKey("Y");

	public static readonly EKey Z = new EKey("Z");

	public static readonly EKey NumPadZero = new EKey("NumPadZero");

	public static readonly EKey NumPadOne = new EKey("NumPadOne");

	public static readonly EKey NumPadTwo = new EKey("NumPadTwo");

	public static readonly EKey NumPadThree = new EKey("NumPadThree");

	public static readonly EKey NumPadFour = new EKey("NumPadFour");

	public static readonly EKey NumPadFive = new EKey("NumPadFive");

	public static readonly EKey NumPadSix = new EKey("NumPadSix");

	public static readonly EKey NumPadSeven = new EKey("NumPadSeven");

	public static readonly EKey NumPadEight = new EKey("NumPadEight");

	public static readonly EKey NumPadNine = new EKey("NumPadNine");

	public static readonly EKey Multiply = new EKey("Multiply");

	public static readonly EKey Add = new EKey("Add");

	public static readonly EKey Subtract = new EKey("Subtract");

	public static readonly EKey Decimal = new EKey("Decimal");

	public static readonly EKey Divide = new EKey("Divide");

	public static readonly EKey F1 = new EKey("F1");

	public static readonly EKey F2 = new EKey("F2");

	public static readonly EKey F3 = new EKey("F3");

	public static readonly EKey F4 = new EKey("F4");

	public static readonly EKey F5 = new EKey("F5");

	public static readonly EKey F6 = new EKey("F6");

	public static readonly EKey F7 = new EKey("F7");

	public static readonly EKey F8 = new EKey("F8");

	public static readonly EKey F9 = new EKey("F9");

	public static readonly EKey F10 = new EKey("F10");

	public static readonly EKey F11 = new EKey("F11");

	public static readonly EKey F12 = new EKey("F12");

	public static readonly EKey NumLock = new EKey("NumLock");

	public static readonly EKey ScrollLock = new EKey("ScrollLock");

	public static readonly EKey LeftShift = new EKey("LeftShift");

	public static readonly EKey RightShift = new EKey("RightShift");

	public static readonly EKey LeftControl = new EKey("LeftControl");

	public static readonly EKey RightControl = new EKey("RightControl");

	public static readonly EKey LeftAlt = new EKey("LeftAlt");

	public static readonly EKey RightAlt = new EKey("RightAlt");

	public static readonly EKey LeftCommand = new EKey("LeftCommand");

	public static readonly EKey RightCommand = new EKey("RightCommand");

	public static readonly EKey Semicolon = new EKey("Semicolon");

	public static readonly EKey EqualsKey = new EKey("Equals");

	public static readonly EKey Comma = new EKey("Comma");

	public static readonly EKey Underscore = new EKey("Underscore");

	public static readonly EKey Hyphen = new EKey("Hyphen");

	public static readonly EKey Period = new EKey("Period");

	public static readonly EKey Slash = new EKey("Slash");

	public static readonly EKey Tilde = new EKey("Tilde");

	public static readonly EKey LeftBracket = new EKey("LeftBracket");

	public static readonly EKey Backslash = new EKey("Backslash");

	public static readonly EKey RightBracket = new EKey("RightBracket");

	public static readonly EKey Apostrophe = new EKey("Apostrophe");

	public static readonly EKey Ampersand = new EKey("Ampersand");

	public static readonly EKey Asterix = new EKey("Asterix");

	public static readonly EKey Caret = new EKey("Caret");

	public static readonly EKey Colon = new EKey("Colon");

	public static readonly EKey Dollar = new EKey("Dollar");

	public static readonly EKey Exclamation = new EKey("Exclamation");

	public static readonly EKey LeftParantheses = new EKey("LeftParantheses");

	public static readonly EKey RightParantheses = new EKey("RightParantheses");

	public static readonly EKey Quote = new EKey("Quote");

	public static readonly EKey A_AccentGrave = new EKey("A_AccentGrave");

	public static readonly EKey E_AccentGrave = new EKey("E_AccentGrave");

	public static readonly EKey E_AccentAigu = new EKey("E_AccentAigu");

	public static readonly EKey C_Cedille = new EKey("C_Cedille");

	public static readonly EKey Section = new EKey("Section");

	public static readonly EKey Keyboard_Invalid = new EKey("Keyboard_Invalid");

	public static readonly EKey Platform_Delete = new EKey("Platform_Delete");

	public static readonly EKey Gamepad_Left2D = new EKey("Gamepad_Left2D");

	public static readonly EKey Gamepad_LeftX = new EKey("Gamepad_LeftX");

	public static readonly EKey Gamepad_LeftY = new EKey("Gamepad_LeftY");

	public static readonly EKey Gamepad_Right2D = new EKey("Gamepad_Right2D");

	public static readonly EKey Gamepad_RightX = new EKey("Gamepad_RightX");

	public static readonly EKey Gamepad_RightY = new EKey("Gamepad_RightY");

	public static readonly EKey Gamepad_LeftTriggerAxis = new EKey("Gamepad_LeftTriggerAxis");

	public static readonly EKey Gamepad_RightTriggerAxis = new EKey("Gamepad_RightTriggerAxis");

	public static readonly EKey Gamepad_LeftThumbstick = new EKey("Gamepad_LeftThumbstick");

	public static readonly EKey Gamepad_RightThumbstick = new EKey("Gamepad_RightThumbstick");

	public static readonly EKey Gamepad_Special_Left = new EKey("Gamepad_Special_Left");

	public static readonly EKey Gamepad_Special_Left_X = new EKey("Gamepad_Special_Left_X");

	public static readonly EKey Gamepad_Special_Left_Y = new EKey("Gamepad_Special_Left_Y");

	public static readonly EKey Gamepad_Special_Right = new EKey("Gamepad_Special_Right");

	public static readonly EKey Gamepad_FaceButton_Bottom = new EKey("Gamepad_FaceButton_Bottom");

	public static readonly EKey Gamepad_FaceButton_Right = new EKey("Gamepad_FaceButton_Right");

	public static readonly EKey Gamepad_FaceButton_Left = new EKey("Gamepad_FaceButton_Left");

	public static readonly EKey Gamepad_FaceButton_Top = new EKey("Gamepad_FaceButton_Top");

	public static readonly EKey Gamepad_LeftShoulder = new EKey("Gamepad_LeftShoulder");

	public static readonly EKey Gamepad_RightShoulder = new EKey("Gamepad_RightShoulder");

	public static readonly EKey Gamepad_LeftTrigger = new EKey("Gamepad_LeftTrigger");

	public static readonly EKey Gamepad_RightTrigger = new EKey("Gamepad_RightTrigger");

	public static readonly EKey Gamepad_DPad_Up = new EKey("Gamepad_DPad_Up");

	public static readonly EKey Gamepad_DPad_Down = new EKey("Gamepad_DPad_Down");

	public static readonly EKey Gamepad_DPad_Right = new EKey("Gamepad_DPad_Right");

	public static readonly EKey Gamepad_DPad_Left = new EKey("Gamepad_DPad_Left");

	public static readonly EKey Gamepad_LeftStick_Up = new EKey("Gamepad_LeftStick_Up");

	public static readonly EKey Gamepad_LeftStick_Down = new EKey("Gamepad_LeftStick_Down");

	public static readonly EKey Gamepad_LeftStick_Right = new EKey("Gamepad_LeftStick_Right");

	public static readonly EKey Gamepad_LeftStick_Left = new EKey("Gamepad_LeftStick_Left");

	public static readonly EKey Gamepad_RightStick_Up = new EKey("Gamepad_RightStick_Up");

	public static readonly EKey Gamepad_RightStick_Down = new EKey("Gamepad_RightStick_Down");

	public static readonly EKey Gamepad_RightStick_Right = new EKey("Gamepad_RightStick_Right");

	public static readonly EKey Gamepad_RightStick_Left = new EKey("Gamepad_RightStick_Left");

	public static readonly EKey Gamepad_Invalid = new EKey("Gamepad_Invalid");

	public static readonly EKey Tilt = new EKey("Tilt");

	public static readonly EKey RotationRate = new EKey("RotationRate");

	public static readonly EKey Gravity = new EKey("Gravity");

	public static readonly EKey Acceleration = new EKey("Acceleration");

	public static readonly EKey Gesture_Pinch = new EKey("Gesture_Pinch");

	public static readonly EKey Gesture_Flick = new EKey("Gesture_Flick");

	public static readonly EKey Gesture_Rotate = new EKey("Gesture_Rotate");

	public static readonly EKey PS4_Special = new EKey("PS4_Special");

	public static readonly EKey Steam_Touch_0 = new EKey("Steam_Touch_0");

	public static readonly EKey Steam_Touch_1 = new EKey("Steam_Touch_1");

	public static readonly EKey Steam_Touch_2 = new EKey("Steam_Touch_2");

	public static readonly EKey Steam_Touch_3 = new EKey("Steam_Touch_3");

	public static readonly EKey Steam_Back_Left = new EKey("Steam_Back_Left");

	public static readonly EKey Steam_Back_Right = new EKey("Steam_Back_Right");

	public static readonly EKey Global_Menu = new EKey("Global_Menu");

	public static readonly EKey Global_View = new EKey("Global_View");

	public static readonly EKey Global_Pause = new EKey("Global_Pause");

	public static readonly EKey Global_Play = new EKey("Global_Play");

	public static readonly EKey Global_Back = new EKey("Global_Back");

	public static readonly EKey Android_Back = new EKey("Android_Back");

	public static readonly EKey Android_Volume_Up = new EKey("Android_Volume_Up");

	public static readonly EKey Android_Volume_Down = new EKey("Android_Volume_Down");

	public static readonly EKey Android_Menu = new EKey("Android_Menu");

	public static readonly EKey Daydream_Left_Select_Click = new EKey("Daydream_Left_Select_Click");

	public static readonly EKey Daydream_Left_Trackpad_X = new EKey("Daydream_Left_Trackpad_X");

	public static readonly EKey Daydream_Left_Trackpad_Y = new EKey("Daydream_Left_Trackpad_Y");

	public static readonly EKey Daydream_Left_Trackpad_Click = new EKey("Daydream_Left_Trackpad_Click");

	public static readonly EKey Daydream_Left_Trackpad_Touch = new EKey("Daydream_Left_Trackpad_Touch");

	public static readonly EKey Daydream_Right_Select_Click = new EKey("Daydream_Right_Select_Click");

	public static readonly EKey Daydream_Right_Trackpad_X = new EKey("Daydream_Right_Trackpad_X");

	public static readonly EKey Daydream_Right_Trackpad_Y = new EKey("Daydream_Right_Trackpad_Y");

	public static readonly EKey Daydream_Right_Trackpad_Click = new EKey("Daydream_Right_Trackpad_Click");

	public static readonly EKey Daydream_Right_Trackpad_Touch = new EKey("Daydream_Right_Trackpad_Touch");

	public static readonly EKey Vive_Left_System_Click = new EKey("Vive_Left_System_Click");

	public static readonly EKey Vive_Left_Grip_Click = new EKey("Vive_Left_Grip_Click");

	public static readonly EKey Vive_Left_Menu_Click = new EKey("Vive_Left_Menu_Click");

	public static readonly EKey Vive_Left_Trigger_Click = new EKey("Vive_Left_Trigger_Click");

	public static readonly EKey Vive_Left_Trigger_Axis = new EKey("Vive_Left_Trigger_Axis");

	public static readonly EKey Vive_Left_Trackpad_X = new EKey("Vive_Left_Trackpad_X");

	public static readonly EKey Vive_Left_Trackpad_Y = new EKey("Vive_Left_Trackpad_Y");

	public static readonly EKey Vive_Left_Trackpad_Click = new EKey("Vive_Left_Trackpad_Click");

	public static readonly EKey Vive_Left_Trackpad_Touch = new EKey("Vive_Left_Trackpad_Touch");

	public static readonly EKey Vive_Left_Trackpad_Up = new EKey("Vive_Left_Trackpad_Up");

	public static readonly EKey Vive_Left_Trackpad_Down = new EKey("Vive_Left_Trackpad_Down");

	public static readonly EKey Vive_Left_Trackpad_Left = new EKey("Vive_Left_Trackpad_Left");

	public static readonly EKey Vive_Left_Trackpad_Right = new EKey("Vive_Left_Trackpad_Right");

	public static readonly EKey Vive_Right_System_Click = new EKey("Vive_Right_System_Click");

	public static readonly EKey Vive_Right_Grip_Click = new EKey("Vive_Right_Grip_Click");

	public static readonly EKey Vive_Right_Menu_Click = new EKey("Vive_Right_Menu_Click");

	public static readonly EKey Vive_Right_Trigger_Click = new EKey("Vive_Right_Trigger_Click");

	public static readonly EKey Vive_Right_Trigger_Axis = new EKey("Vive_Right_Trigger_Axis");

	public static readonly EKey Vive_Right_Trackpad_X = new EKey("Vive_Right_Trackpad_X");

	public static readonly EKey Vive_Right_Trackpad_Y = new EKey("Vive_Right_Trackpad_Y");

	public static readonly EKey Vive_Right_Trackpad_Click = new EKey("Vive_Right_Trackpad_Click");

	public static readonly EKey Vive_Right_Trackpad_Touch = new EKey("Vive_Right_Trackpad_Touch");

	public static readonly EKey Vive_Right_Trackpad_Up = new EKey("Vive_Right_Trackpad_Up");

	public static readonly EKey Vive_Right_Trackpad_Down = new EKey("Vive_Right_Trackpad_Down");

	public static readonly EKey Vive_Right_Trackpad_Left = new EKey("Vive_Right_Trackpad_Left");

	public static readonly EKey Vive_Right_Trackpad_Right = new EKey("Vive_Right_Trackpad_Right");

	public static readonly EKey MixedReality_Left_Menu_Click = new EKey("MixedReality_Left_Menu_Click");

	public static readonly EKey MixedReality_Left_Grip_Click = new EKey("MixedReality_Left_Grip_Click");

	public static readonly EKey MixedReality_Left_Trigger_Click = new EKey("MixedReality_Left_Trigger_Click");

	public static readonly EKey MixedReality_Left_Trigger_Axis = new EKey("MixedReality_Left_Trigger_Axis");

	public static readonly EKey MixedReality_Left_Thumbstick_X = new EKey("MixedReality_Left_Thumbstick_X");

	public static readonly EKey MixedReality_Left_Thumbstick_Y = new EKey("MixedReality_Left_Thumbstick_Y");

	public static readonly EKey MixedReality_Left_Thumbstick_Click = new EKey("MixedReality_Left_Thumbstick_Click");

	public static readonly EKey MixedReality_Left_Thumbstick_Up = new EKey("MixedReality_Left_Thumbstick_Up");

	public static readonly EKey MixedReality_Left_Thumbstick_Down = new EKey("MixedReality_Left_Thumbstick_Down");

	public static readonly EKey MixedReality_Left_Thumbstick_Left = new EKey("MixedReality_Left_Thumbstick_Left");

	public static readonly EKey MixedReality_Left_Thumbstick_Right = new EKey("MixedReality_Left_Thumbstick_Right");

	public static readonly EKey MixedReality_Left_Trackpad_X = new EKey("MixedReality_Left_Trackpad_X");

	public static readonly EKey MixedReality_Left_Trackpad_Y = new EKey("MixedReality_Left_Trackpad_Y");

	public static readonly EKey MixedReality_Left_Trackpad_Click = new EKey("MixedReality_Left_Trackpad_Click");

	public static readonly EKey MixedReality_Left_Trackpad_Touch = new EKey("MixedReality_Left_Trackpad_Touch");

	public static readonly EKey MixedReality_Left_Trackpad_Up = new EKey("MixedReality_Left_Trackpad_Up");

	public static readonly EKey MixedReality_Left_Trackpad_Down = new EKey("MixedReality_Left_Trackpad_Down");

	public static readonly EKey MixedReality_Left_Trackpad_Left = new EKey("MixedReality_Left_Trackpad_Left");

	public static readonly EKey MixedReality_Left_Trackpad_Right = new EKey("MixedReality_Left_Trackpad_Right");

	public static readonly EKey MixedReality_Right_Menu_Click = new EKey("MixedReality_Right_Menu_Click");

	public static readonly EKey MixedReality_Right_Grip_Click = new EKey("MixedReality_Right_Grip_Click");

	public static readonly EKey MixedReality_Right_Trigger_Click = new EKey("MixedReality_Right_Trigger_Click");

	public static readonly EKey MixedReality_Right_Trigger_Axis = new EKey("MixedReality_Right_Trigger_Axis");

	public static readonly EKey MixedReality_Right_Thumbstick_X = new EKey("MixedReality_Right_Thumbstick_X");

	public static readonly EKey MixedReality_Right_Thumbstick_Y = new EKey("MixedReality_Right_Thumbstick_Y");

	public static readonly EKey MixedReality_Right_Thumbstick_Click = new EKey("MixedReality_Right_Thumbstick_Click");

	public static readonly EKey MixedReality_Right_Thumbstick_Up = new EKey("MixedReality_Right_Thumbstick_Up");

	public static readonly EKey MixedReality_Right_Thumbstick_Down = new EKey("MixedReality_Right_Thumbstick_Down");

	public static readonly EKey MixedReality_Right_Thumbstick_Left = new EKey("MixedReality_Right_Thumbstick_Left");

	public static readonly EKey MixedReality_Right_Thumbstick_Right = new EKey("MixedReality_Right_Thumbstick_Right");

	public static readonly EKey MixedReality_Right_Trackpad_X = new EKey("MixedReality_Right_Trackpad_X");

	public static readonly EKey MixedReality_Right_Trackpad_Y = new EKey("MixedReality_Right_Trackpad_Y");

	public static readonly EKey MixedReality_Right_Trackpad_Click = new EKey("MixedReality_Right_Trackpad_Click");

	public static readonly EKey MixedReality_Right_Trackpad_Touch = new EKey("MixedReality_Right_Trackpad_Touch");

	public static readonly EKey MixedReality_Right_Trackpad_Up = new EKey("MixedReality_Right_Trackpad_Up");

	public static readonly EKey MixedReality_Right_Trackpad_Down = new EKey("MixedReality_Right_Trackpad_Down");

	public static readonly EKey MixedReality_Right_Trackpad_Left = new EKey("MixedReality_Right_Trackpad_Left");

	public static readonly EKey MixedReality_Right_Trackpad_Right = new EKey("MixedReality_Right_Trackpad_Right");

	public static readonly EKey OculusTouch_Left_X_Click = new EKey("OculusTouch_Left_X_Click");

	public static readonly EKey OculusTouch_Left_Y_Click = new EKey("OculusTouch_Left_Y_Click");

	public static readonly EKey OculusTouch_Left_X_Touch = new EKey("OculusTouch_Left_X_Touch");

	public static readonly EKey OculusTouch_Left_Y_Touch = new EKey("OculusTouch_Left_Y_Touch");

	public static readonly EKey OculusTouch_Left_Menu_Click = new EKey("OculusTouch_Left_Menu_Click");

	public static readonly EKey OculusTouch_Left_Grip_Click = new EKey("OculusTouch_Left_Grip_Click");

	public static readonly EKey OculusTouch_Left_Grip_Axis = new EKey("OculusTouch_Left_Grip_Axis");

	public static readonly EKey OculusTouch_Left_Trigger_Click = new EKey("OculusTouch_Left_Trigger_Click");

	public static readonly EKey OculusTouch_Left_Trigger_Axis = new EKey("OculusTouch_Left_Trigger_Axis");

	public static readonly EKey OculusTouch_Left_Trigger_Touch = new EKey("OculusTouch_Left_Trigger_Touch");

	public static readonly EKey OculusTouch_Left_Thumbstick_X = new EKey("OculusTouch_Left_Thumbstick_X");

	public static readonly EKey OculusTouch_Left_Thumbstick_Y = new EKey("OculusTouch_Left_Thumbstick_Y");

	public static readonly EKey OculusTouch_Left_Thumbstick_Click = new EKey("OculusTouch_Left_Thumbstick_Click");

	public static readonly EKey OculusTouch_Left_Thumbstick_Touch = new EKey("OculusTouch_Left_Thumbstick_Touch");

	public static readonly EKey OculusTouch_Left_Thumbstick_Up = new EKey("OculusTouch_Left_Thumbstick_Up");

	public static readonly EKey OculusTouch_Left_Thumbstick_Down = new EKey("OculusTouch_Left_Thumbstick_Down");

	public static readonly EKey OculusTouch_Left_Thumbstick_Left = new EKey("OculusTouch_Left_Thumbstick_Left");

	public static readonly EKey OculusTouch_Left_Thumbstick_Right = new EKey("OculusTouch_Left_Thumbstick_Right");

	public static readonly EKey OculusTouch_Right_A_Click = new EKey("OculusTouch_Right_A_Click");

	public static readonly EKey OculusTouch_Right_B_Click = new EKey("OculusTouch_Right_B_Click");

	public static readonly EKey OculusTouch_Right_A_Touch = new EKey("OculusTouch_Right_A_Touch");

	public static readonly EKey OculusTouch_Right_B_Touch = new EKey("OculusTouch_Right_B_Touch");

	public static readonly EKey OculusTouch_Right_System_Click = new EKey("OculusTouch_Right_System_Click");

	public static readonly EKey OculusTouch_Right_Grip_Click = new EKey("OculusTouch_Right_Grip_Click");

	public static readonly EKey OculusTouch_Right_Grip_Axis = new EKey("OculusTouch_Right_Grip_Axis");

	public static readonly EKey OculusTouch_Right_Trigger_Click = new EKey("OculusTouch_Right_Trigger_Click");

	public static readonly EKey OculusTouch_Right_Trigger_Axis = new EKey("OculusTouch_Right_Trigger_Axis");

	public static readonly EKey OculusTouch_Right_Trigger_Touch = new EKey("OculusTouch_Right_Trigger_Touch");

	public static readonly EKey OculusTouch_Right_Thumbstick_X = new EKey("OculusTouch_Right_Thumbstick_X");

	public static readonly EKey OculusTouch_Right_Thumbstick_Y = new EKey("OculusTouch_Right_Thumbstick_Y");

	public static readonly EKey OculusTouch_Right_Thumbstick_Click = new EKey("OculusTouch_Right_Thumbstick_Click");

	public static readonly EKey OculusTouch_Right_Thumbstick_Touch = new EKey("OculusTouch_Right_Thumbstick_Touch");

	public static readonly EKey OculusTouch_Right_Thumbstick_Up = new EKey("OculusTouch_Right_Thumbstick_Up");

	public static readonly EKey OculusTouch_Right_Thumbstick_Down = new EKey("OculusTouch_Right_Thumbstick_Down");

	public static readonly EKey OculusTouch_Right_Thumbstick_Left = new EKey("OculusTouch_Right_Thumbstick_Left");

	public static readonly EKey OculusTouch_Right_Thumbstick_Right = new EKey("OculusTouch_Right_Thumbstick_Right");

	public static readonly EKey ValveIndex_Left_A_Click = new EKey("ValveIndex_Left_A_Click");

	public static readonly EKey ValveIndex_Left_B_Click = new EKey("ValveIndex_Left_B_Click");

	public static readonly EKey ValveIndex_Left_A_Touch = new EKey("ValveIndex_Left_A_Touch");

	public static readonly EKey ValveIndex_Left_B_Touch = new EKey("ValveIndex_Left_B_Touch");

	public static readonly EKey ValveIndex_Left_System_Click = new EKey("ValveIndex_Left_System_Click");

	public static readonly EKey ValveIndex_Left_System_Touch = new EKey("ValveIndex_Left_System_Touch");

	public static readonly EKey ValveIndex_Left_Grip_Axis = new EKey("ValveIndex_Left_Grip_Axis");

	public static readonly EKey ValveIndex_Left_Grip_Force = new EKey("ValveIndex_Left_Grip_Force");

	public static readonly EKey ValveIndex_Left_Trigger_Click = new EKey("ValveIndex_Left_Trigger_Click");

	public static readonly EKey ValveIndex_Left_Trigger_Axis = new EKey("ValveIndex_Left_Trigger_Axis");

	public static readonly EKey ValveIndex_Left_Trigger_Touch = new EKey("ValveIndex_Left_Trigger_Touch");

	public static readonly EKey ValveIndex_Left_Thumbstick_X = new EKey("ValveIndex_Left_Thumbstick_X");

	public static readonly EKey ValveIndex_Left_Thumbstick_Y = new EKey("ValveIndex_Left_Thumbstick_Y");

	public static readonly EKey ValveIndex_Left_Thumbstick_Click = new EKey("ValveIndex_Left_Thumbstick_Click");

	public static readonly EKey ValveIndex_Left_Thumbstick_Touch = new EKey("ValveIndex_Left_Thumbstick_Touch");

	public static readonly EKey ValveIndex_Left_Thumbstick_Up = new EKey("ValveIndex_Left_Thumbstick_Up");

	public static readonly EKey ValveIndex_Left_Thumbstick_Down = new EKey("ValveIndex_Left_Thumbstick_Down");

	public static readonly EKey ValveIndex_Left_Thumbstick_Left = new EKey("ValveIndex_Left_Thumbstick_Left");

	public static readonly EKey ValveIndex_Left_Thumbstick_Right = new EKey("ValveIndex_Left_Thumbstick_Right");

	public static readonly EKey ValveIndex_Left_Trackpad_X = new EKey("ValveIndex_Left_Trackpad_X");

	public static readonly EKey ValveIndex_Left_Trackpad_Y = new EKey("ValveIndex_Left_Trackpad_Y");

	public static readonly EKey ValveIndex_Left_Trackpad_Force = new EKey("ValveIndex_Left_Trackpad_Force");

	public static readonly EKey ValveIndex_Left_Trackpad_Touch = new EKey("ValveIndex_Left_Trackpad_Touch");

	public static readonly EKey ValveIndex_Left_Trackpad_Up = new EKey("ValveIndex_Left_Trackpad_Up");

	public static readonly EKey ValveIndex_Left_Trackpad_Down = new EKey("ValveIndex_Left_Trackpad_Down");

	public static readonly EKey ValveIndex_Left_Trackpad_Left = new EKey("ValveIndex_Left_Trackpad_Left");

	public static readonly EKey ValveIndex_Left_Trackpad_Right = new EKey("ValveIndex_Left_Trackpad_Right");

	public static readonly EKey ValveIndex_Right_A_Click = new EKey("ValveIndex_Right_A_Click");

	public static readonly EKey ValveIndex_Right_B_Click = new EKey("ValveIndex_Right_B_Click");

	public static readonly EKey ValveIndex_Right_A_Touch = new EKey("ValveIndex_Right_A_Touch");

	public static readonly EKey ValveIndex_Right_B_Touch = new EKey("ValveIndex_Right_B_Touch");

	public static readonly EKey ValveIndex_Right_System_Click = new EKey("ValveIndex_Right_System_Click");

	public static readonly EKey ValveIndex_Right_System_Touch = new EKey("ValveIndex_Right_System_Touch");

	public static readonly EKey ValveIndex_Right_Grip_Axis = new EKey("ValveIndex_Right_Grip_Axis");

	public static readonly EKey ValveIndex_Right_Grip_Force = new EKey("ValveIndex_Right_Grip_Force");

	public static readonly EKey ValveIndex_Right_Trigger_Click = new EKey("ValveIndex_Right_Trigger_Click");

	public static readonly EKey ValveIndex_Right_Trigger_Axis = new EKey("ValveIndex_Right_Trigger_Axis");

	public static readonly EKey ValveIndex_Right_Trigger_Touch = new EKey("ValveIndex_Right_Trigger_Touch");

	public static readonly EKey ValveIndex_Right_Thumbstick_X = new EKey("ValveIndex_Right_Thumbstick_X");

	public static readonly EKey ValveIndex_Right_Thumbstick_Y = new EKey("ValveIndex_Right_Thumbstick_Y");

	public static readonly EKey ValveIndex_Right_Thumbstick_Click = new EKey("ValveIndex_Right_Thumbstick_Click");

	public static readonly EKey ValveIndex_Right_Thumbstick_Touch = new EKey("ValveIndex_Right_Thumbstick_Touch");

	public static readonly EKey ValveIndex_Right_Thumbstick_Up = new EKey("ValveIndex_Right_Thumbstick_Up");

	public static readonly EKey ValveIndex_Right_Thumbstick_Down = new EKey("ValveIndex_Right_Thumbstick_Down");

	public static readonly EKey ValveIndex_Right_Thumbstick_Left = new EKey("ValveIndex_Right_Thumbstick_Left");

	public static readonly EKey ValveIndex_Right_Thumbstick_Right = new EKey("ValveIndex_Right_Thumbstick_Right");

	public static readonly EKey ValveIndex_Right_Trackpad_X = new EKey("ValveIndex_Right_Trackpad_X");

	public static readonly EKey ValveIndex_Right_Trackpad_Y = new EKey("ValveIndex_Right_Trackpad_Y");

	public static readonly EKey ValveIndex_Right_Trackpad_Force = new EKey("ValveIndex_Right_Trackpad_Force");

	public static readonly EKey ValveIndex_Right_Trackpad_Touch = new EKey("ValveIndex_Right_Trackpad_Touch");

	public static readonly EKey ValveIndex_Right_Trackpad_Up = new EKey("ValveIndex_Right_Trackpad_Up");

	public static readonly EKey ValveIndex_Right_Trackpad_Down = new EKey("ValveIndex_Right_Trackpad_Down");

	public static readonly EKey ValveIndex_Right_Trackpad_Left = new EKey("ValveIndex_Right_Trackpad_Left");

	public static readonly EKey ValveIndex_Right_Trackpad_Right = new EKey("ValveIndex_Right_Trackpad_Right");

	public static readonly EKey Virtual_Accept = new EKey("Virtual_Accept");

	public static readonly EKey Virtual_Back = new EKey("Virtual_Back");

	public static readonly EKey GenericUSBController_Button1 = new EKey("GenericUSBController_Button1");

	public static readonly EKey GenericUSBController_Button2 = new EKey("GenericUSBController_Button2");

	public static readonly EKey GenericUSBController_Button3 = new EKey("GenericUSBController_Button3");

	public static readonly EKey GenericUSBController_Button4 = new EKey("GenericUSBController_Button4");

	public static readonly EKey GenericUSBController_Button5 = new EKey("GenericUSBController_Button5");

	public static readonly EKey GenericUSBController_Button6 = new EKey("GenericUSBController_Button6");

	public static readonly EKey GenericUSBController_Button7 = new EKey("GenericUSBController_Button7");

	public static readonly EKey GenericUSBController_Button8 = new EKey("GenericUSBController_Button8");

	public static readonly EKey GenericUSBController_Button9 = new EKey("GenericUSBController_Button9");

	public static readonly EKey GenericUSBController_Button10 = new EKey("GenericUSBController_Button10");

	public static readonly EKey GenericUSBController_Button11 = new EKey("GenericUSBController_Button11");

	public static readonly EKey GenericUSBController_Button12 = new EKey("GenericUSBController_Button12");

	public static readonly EKey GenericUSBController_Button13 = new EKey("GenericUSBController_Button13");

	public static readonly EKey GenericUSBController_Button14 = new EKey("GenericUSBController_Button14");

	public static readonly EKey GenericUSBController_Button15 = new EKey("GenericUSBController_Button15");

	public static readonly EKey GenericUSBController_Button16 = new EKey("GenericUSBController_Button16");

	public static readonly EKey GenericUSBController_Button17 = new EKey("GenericUSBController_Button17");

	public static readonly EKey GenericUSBController_Button18 = new EKey("GenericUSBController_Button18");

	public static readonly EKey GenericUSBController_Button19 = new EKey("GenericUSBController_Button19");

	public static readonly EKey GenericUSBController_Button20 = new EKey("GenericUSBController_Button20");

	public static readonly EKey GenericUSBController_Button21 = new EKey("GenericUSBController_Button21");

	public static readonly EKey GenericUSBController_Button22 = new EKey("GenericUSBController_Button22");

	public static readonly EKey GenericUSBController_Button23 = new EKey("GenericUSBController_Button23");

	public static readonly EKey GenericUSBController_Button24 = new EKey("GenericUSBController_Button24");

	public static readonly EKey GenericUSBController_Button25 = new EKey("GenericUSBController_Button25");

	public static readonly EKey GenericUSBController_Button26 = new EKey("GenericUSBController_Button26");

	public static readonly EKey GenericUSBController_Button27 = new EKey("GenericUSBController_Button27");

	public static readonly EKey GenericUSBController_Button28 = new EKey("GenericUSBController_Button28");

	public static readonly EKey GenericUSBController_Button29 = new EKey("GenericUSBController_Button29");

	public static readonly EKey GenericUSBController_Button30 = new EKey("GenericUSBController_Button30");

	public static readonly EKey GenericUSBController_ButtonInvalid = new EKey("GenericUSBController_ButtonInvalid");

	public static readonly EKey GenericUSBController_Axis1 = new EKey("GenericUSBController_Axis1");

	public static readonly EKey GenericUSBController_Axis2 = new EKey("GenericUSBController_Axis2");

	public static readonly EKey GenericUSBController_Axis3 = new EKey("GenericUSBController_Axis3");

	public static readonly EKey GenericUSBController_Axis4 = new EKey("GenericUSBController_Axis4");

	public static readonly EKey GenericUSBController_Axis5 = new EKey("GenericUSBController_Axis5");

	public static readonly EKey GenericUSBController_Axis6 = new EKey("GenericUSBController_Axis6");

	public static readonly EKey GenericUSBController_Axis7 = new EKey("GenericUSBController_Axis7");

	public static readonly EKey Invalid = new EKey("Invalid");

	private EKey(string value)
	{
		_value = value;
	}

	public bool Equals(EKey other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (_value == null)
		{
			return 0;
		}
		return _value.GetHashCode();
	}

	public override string ToString()
	{
		return _value;
	}

	public static implicit operator string(EKey key)
	{
		return key.ToString();
	}

	public static explicit operator EKey(string value)
	{
		return new EKey(value);
	}

	public static bool operator ==(EKey left, EKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EKey left, EKey right)
	{
		return !left.Equals(right);
	}
}
