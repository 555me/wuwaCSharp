using System;

namespace CSharpScript.Launcher.Download;

public static class EDownloadStateExtensions
{
	public static string ToEnumString(this EDownloadState value)
	{
		return value switch
		{
			EDownloadState.None => "None", 
			EDownloadState.HttpError => "HttpError", 
			EDownloadState.FileRenameError => "FileRenameError", 
			EDownloadState.ValidateError => "ValidateError", 
			EDownloadState.OpenToWriteError => "OpenToWriteError", 
			EDownloadState.NotEnoughSpace => "NotEnoughSpace", 
			EDownloadState.DownloadCanceled => "DownloadCanceled", 
			EDownloadState.Success => "Success", 
			EDownloadState.ChangeToCell => "ChangeToCell", 
			_ => value.ToString(), 
		};
	}

	public static EDownloadState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDownloadState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDownloadState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDownloadState.None;
			return false;
		}
		switch (name)
		{
		case "None":
			value = EDownloadState.None;
			return true;
		case "HttpError":
			value = EDownloadState.HttpError;
			return true;
		case "FileRenameError":
			value = EDownloadState.FileRenameError;
			return true;
		case "ValidateError":
			value = EDownloadState.ValidateError;
			return true;
		case "OpenToWriteError":
			value = EDownloadState.OpenToWriteError;
			return true;
		case "NotEnoughSpace":
			value = EDownloadState.NotEnoughSpace;
			return true;
		case "DownloadCanceled":
			value = EDownloadState.DownloadCanceled;
			return true;
		case "Success":
			value = EDownloadState.Success;
			return true;
		case "ChangeToCell":
			value = EDownloadState.ChangeToCell;
			return true;
		default:
			value = EDownloadState.None;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "None", "HttpError", "FileRenameError", "ValidateError", "OpenToWriteError", "NotEnoughSpace", "DownloadCanceled", "Success", "ChangeToCell" };
	}

	public static EDownloadState[] GetValues()
	{
		return new EDownloadState[9]
		{
			EDownloadState.None,
			EDownloadState.HttpError,
			EDownloadState.FileRenameError,
			EDownloadState.ValidateError,
			EDownloadState.OpenToWriteError,
			EDownloadState.NotEnoughSpace,
			EDownloadState.DownloadCanceled,
			EDownloadState.Success,
			EDownloadState.ChangeToCell
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "None", "HttpError", "FileRenameError", "ValidateError", "OpenToWriteError", "NotEnoughSpace", "DownloadCanceled", "Success", "ChangeToCell" };
	}
}
