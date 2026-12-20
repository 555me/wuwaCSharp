using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETakePhoto2SuccessCameraBehaviorExtensions
{
	public static string ToEnumString(this ETakePhoto2SuccessCameraBehavior value)
	{
		return value switch
		{
			ETakePhoto2SuccessCameraBehavior.KeepOpen => "KeepOpen", 
			ETakePhoto2SuccessCameraBehavior.CloseAfterFinishActions => "CloseAfterFinishActions", 
			ETakePhoto2SuccessCameraBehavior.CloseAfterCameraRestriction => "CloseAfterCameraRestriction", 
			_ => value.ToString(), 
		};
	}

	public static ETakePhoto2SuccessCameraBehavior FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETakePhoto2SuccessCameraBehavior 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETakePhoto2SuccessCameraBehavior value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETakePhoto2SuccessCameraBehavior.KeepOpen;
			return false;
		}
		switch (name)
		{
		case "KeepOpen":
			value = ETakePhoto2SuccessCameraBehavior.KeepOpen;
			return true;
		case "CloseAfterFinishActions":
			value = ETakePhoto2SuccessCameraBehavior.CloseAfterFinishActions;
			return true;
		case "CloseAfterCameraRestriction":
			value = ETakePhoto2SuccessCameraBehavior.CloseAfterCameraRestriction;
			return true;
		default:
			value = ETakePhoto2SuccessCameraBehavior.KeepOpen;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "KeepOpen", "CloseAfterFinishActions", "CloseAfterCameraRestriction" };
	}

	public static ETakePhoto2SuccessCameraBehavior[] GetValues()
	{
		return new ETakePhoto2SuccessCameraBehavior[3]
		{
			ETakePhoto2SuccessCameraBehavior.KeepOpen,
			ETakePhoto2SuccessCameraBehavior.CloseAfterFinishActions,
			ETakePhoto2SuccessCameraBehavior.CloseAfterCameraRestriction
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "KeepOpen", "CloseAfterFinishActions", "CloseAfterCameraRestriction" };
	}
}
