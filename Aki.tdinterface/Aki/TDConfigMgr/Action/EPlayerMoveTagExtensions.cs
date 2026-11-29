using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayerMoveTagExtensions
{
	public static string ToEnumString(this EPlayerMoveTag value)
	{
		return value switch
		{
			EPlayerMoveTag.VehicleMotorHighSpeed => "载具.摩托.移动.高速行驶", 
			EPlayerMoveTag.VehicleMotorLowSpeed => "载具.摩托.移动.低速行驶", 
			EPlayerMoveTag.VehicleMotorPanoramaLowSpeed => "载具.摩托.移动.环视.低速行驶", 
			EPlayerMoveTag.VehicleMotorPanoramaLowSpeed2 => "载具.摩托.移动.环视.低速行驶2", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerMoveTag FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerMoveTag 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerMoveTag value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerMoveTag.VehicleMotorHighSpeed;
			return false;
		}
		switch (name)
		{
		case "载具.摩托.移动.高速行驶":
			value = EPlayerMoveTag.VehicleMotorHighSpeed;
			return true;
		case "载具.摩托.移动.低速行驶":
			value = EPlayerMoveTag.VehicleMotorLowSpeed;
			return true;
		case "载具.摩托.移动.环视.低速行驶":
			value = EPlayerMoveTag.VehicleMotorPanoramaLowSpeed;
			return true;
		case "载具.摩托.移动.环视.低速行驶2":
			value = EPlayerMoveTag.VehicleMotorPanoramaLowSpeed2;
			return true;
		default:
			value = EPlayerMoveTag.VehicleMotorHighSpeed;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "载具.摩托.移动.高速行驶", "载具.摩托.移动.低速行驶", "载具.摩托.移动.环视.低速行驶", "载具.摩托.移动.环视.低速行驶2" };
	}

	public static EPlayerMoveTag[] GetValues()
	{
		return new EPlayerMoveTag[4]
		{
			EPlayerMoveTag.VehicleMotorHighSpeed,
			EPlayerMoveTag.VehicleMotorLowSpeed,
			EPlayerMoveTag.VehicleMotorPanoramaLowSpeed,
			EPlayerMoveTag.VehicleMotorPanoramaLowSpeed2
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "VehicleMotorHighSpeed", "VehicleMotorLowSpeed", "VehicleMotorPanoramaLowSpeed", "VehicleMotorPanoramaLowSpeed2" };
	}
}
