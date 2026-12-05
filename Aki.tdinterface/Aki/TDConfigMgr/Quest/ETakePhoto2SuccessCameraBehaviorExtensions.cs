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
		if (!(name == "KeepOpen"))
		{
			if (name == "CloseAfterFinishActions")
			{
				value = ETakePhoto2SuccessCameraBehavior.CloseAfterFinishActions;
				return true;
			}
			value = ETakePhoto2SuccessCameraBehavior.KeepOpen;
			return false;
		}
		value = ETakePhoto2SuccessCameraBehavior.KeepOpen;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "KeepOpen", "CloseAfterFinishActions" };
	}

	public static ETakePhoto2SuccessCameraBehavior[] GetValues()
	{
		return new ETakePhoto2SuccessCameraBehavior[2]
		{
			ETakePhoto2SuccessCameraBehavior.KeepOpen,
			ETakePhoto2SuccessCameraBehavior.CloseAfterFinishActions
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "KeepOpen", "CloseAfterFinishActions" };
	}
}
