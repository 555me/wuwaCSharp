using System;

namespace Aki.TDConfigMgr.Action;

public static class EEntityControlCameraModeExtensions
{
	public static string ToEnumString(this EEntityControlCameraMode value)
	{
		return value switch
		{
			EEntityControlCameraMode.UseSequenceCamera => "UseSequenceCamera", 
			EEntityControlCameraMode.FollowSequencePlayer => "FollowSequencePlayer", 
			_ => value.ToString(), 
		};
	}

	public static EEntityControlCameraMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityControlCameraMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityControlCameraMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityControlCameraMode.UseSequenceCamera;
			return false;
		}
		if (!(name == "UseSequenceCamera"))
		{
			if (name == "FollowSequencePlayer")
			{
				value = EEntityControlCameraMode.FollowSequencePlayer;
				return true;
			}
			value = EEntityControlCameraMode.UseSequenceCamera;
			return false;
		}
		value = EEntityControlCameraMode.UseSequenceCamera;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "UseSequenceCamera", "FollowSequencePlayer" };
	}

	public static EEntityControlCameraMode[] GetValues()
	{
		return new EEntityControlCameraMode[2]
		{
			EEntityControlCameraMode.UseSequenceCamera,
			EEntityControlCameraMode.FollowSequencePlayer
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "UseSequenceCamera", "FollowSequencePlayer" };
	}
}
