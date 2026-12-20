using System;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public static class EGuaranteeActionExtensions
{
	public static string ToEnumString(this EGuaranteeAction value)
	{
		return value switch
		{
			EGuaranteeAction.EnablePlayerMoveControl => "EnablePlayerMoveControl", 
			EGuaranteeAction.ExitOrbitalCamera => "ExitOrbitalCamera", 
			EGuaranteeAction.RestorePlayerCameraAdjustment => "RestorePlayerCameraAdjustment", 
			EGuaranteeAction.UnLimitPlayerOperation => "UnLimitPlayerOperation", 
			EGuaranteeAction.ActionBlackScreenFadeOut => "ActionBlackScreenFadeOut", 
			EGuaranteeAction.DisableSplineMoveModel => "DisableSplineMoveModel", 
			EGuaranteeAction.StopEffect => "StopEffect", 
			EGuaranteeAction.Preload => "Preload", 
			EGuaranteeAction.DisableKey4Func => "DisableKey4Func", 
			EGuaranteeAction.ActionExitMovieMode => "ActionExitMovieMode", 
			EGuaranteeAction.StopGamepadShake => "StopGamepadShake", 
			EGuaranteeAction.StopLevelPlayRoleMontage => "StopLevelPlayRoleMontage", 
			_ => value.ToString(), 
		};
	}

	public static EGuaranteeAction FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGuaranteeAction 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGuaranteeAction value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGuaranteeAction.EnablePlayerMoveControl;
			return false;
		}
		switch (name)
		{
		case "EnablePlayerMoveControl":
			value = EGuaranteeAction.EnablePlayerMoveControl;
			return true;
		case "ExitOrbitalCamera":
			value = EGuaranteeAction.ExitOrbitalCamera;
			return true;
		case "RestorePlayerCameraAdjustment":
			value = EGuaranteeAction.RestorePlayerCameraAdjustment;
			return true;
		case "UnLimitPlayerOperation":
			value = EGuaranteeAction.UnLimitPlayerOperation;
			return true;
		case "ActionBlackScreenFadeOut":
			value = EGuaranteeAction.ActionBlackScreenFadeOut;
			return true;
		case "DisableSplineMoveModel":
			value = EGuaranteeAction.DisableSplineMoveModel;
			return true;
		case "StopEffect":
			value = EGuaranteeAction.StopEffect;
			return true;
		case "Preload":
			value = EGuaranteeAction.Preload;
			return true;
		case "DisableKey4Func":
			value = EGuaranteeAction.DisableKey4Func;
			return true;
		case "ActionExitMovieMode":
			value = EGuaranteeAction.ActionExitMovieMode;
			return true;
		case "StopGamepadShake":
			value = EGuaranteeAction.StopGamepadShake;
			return true;
		case "StopLevelPlayRoleMontage":
			value = EGuaranteeAction.StopLevelPlayRoleMontage;
			return true;
		default:
			value = EGuaranteeAction.EnablePlayerMoveControl;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[12]
		{
			"EnablePlayerMoveControl", "ExitOrbitalCamera", "RestorePlayerCameraAdjustment", "UnLimitPlayerOperation", "ActionBlackScreenFadeOut", "DisableSplineMoveModel", "StopEffect", "Preload", "DisableKey4Func", "ActionExitMovieMode",
			"StopGamepadShake", "StopLevelPlayRoleMontage"
		};
	}

	public static EGuaranteeAction[] GetValues()
	{
		return new EGuaranteeAction[12]
		{
			EGuaranteeAction.EnablePlayerMoveControl,
			EGuaranteeAction.ExitOrbitalCamera,
			EGuaranteeAction.RestorePlayerCameraAdjustment,
			EGuaranteeAction.UnLimitPlayerOperation,
			EGuaranteeAction.ActionBlackScreenFadeOut,
			EGuaranteeAction.DisableSplineMoveModel,
			EGuaranteeAction.StopEffect,
			EGuaranteeAction.Preload,
			EGuaranteeAction.DisableKey4Func,
			EGuaranteeAction.ActionExitMovieMode,
			EGuaranteeAction.StopGamepadShake,
			EGuaranteeAction.StopLevelPlayRoleMontage
		};
	}

	public static string[] GetNames()
	{
		return new string[12]
		{
			"EnablePlayerMoveControl", "ExitOrbitalCamera", "RestorePlayerCameraAdjustment", "UnLimitPlayerOperation", "ActionBlackScreenFadeOut", "DisableSplineMoveModel", "StopEffect", "Preload", "DisableKey4Func", "ActionExitMovieMode",
			"StopGamepadShake", "StopLevelPlayRoleMontage"
		};
	}
}
