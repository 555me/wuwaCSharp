using CSharpScript.Core.Common;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

[EnumExtensions]
public enum EGuaranteeAction
{
	[EnumStringMember("EnablePlayerMoveControl")]
	EnablePlayerMoveControl,
	[EnumStringMember("ExitOrbitalCamera")]
	ExitOrbitalCamera,
	[EnumStringMember("RestorePlayerCameraAdjustment")]
	RestorePlayerCameraAdjustment,
	[EnumStringMember("UnLimitPlayerOperation")]
	UnLimitPlayerOperation,
	[EnumStringMember("ActionBlackScreenFadeOut")]
	ActionBlackScreenFadeOut,
	[EnumStringMember("DisableSplineMoveModel")]
	DisableSplineMoveModel,
	[EnumStringMember("StopEffect")]
	StopEffect,
	[EnumStringMember("Preload")]
	Preload,
	[EnumStringMember("DisableKey4Func")]
	DisableKey4Func,
	[EnumStringMember("ActionExitMovieMode")]
	ActionExitMovieMode,
	[EnumStringMember("StopGamepadShake")]
	StopGamepadShake,
	[EnumStringMember("StopLevelPlayRoleMontage")]
	StopLevelPlayRoleMontage
}
