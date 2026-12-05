using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Download;

namespace CSharpScript.Launcher.Util;

public static class LauncherTextLib
{
	public const long BigIntKb = 1024L;

	public const long BigIntMb = 1048576L;

	public const long BigIntGb = 1073741824L;

	public const int NUMBER_KB = 1024;

	public const int NUMBER_MB = 1048576;

	public const int NUMBER_GB = 1073741824;

	public static string DownloadSpeedFormat(long speedBps)
	{
		if (speedBps < 1024)
		{
			return $"{speedBps}B/s";
		}
		if (speedBps < 1048576)
		{
			return ((double)speedBps / 1024.0).ToString("F1") + "KB/s";
		}
		return ((double)speedBps / 1024.0 / 1024.0).ToString("F1") + "MB/s";
	}

	public static string SpaceSizeFormat(long size)
	{
		if (size < 1024)
		{
			return $"{size}B";
		}
		if (size < 1048576)
		{
			return ((double)size / 1024.0).ToString("F2") + "K";
		}
		if (size < 1073741824)
		{
			return ((double)size / 1048576.0).ToString("F2") + "M";
		}
		return ((double)size / 1073741824.0).ToString("F2") + "G";
	}

	public static string DownloadStateFormat(EDownloadState state)
	{
		return state switch
		{
			EDownloadState.None => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateNone"), 
			EDownloadState.HttpError => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateHttpError"), 
			EDownloadState.FileRenameError => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateFileRenameError"), 
			EDownloadState.ValidateError => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateValidateError"), 
			EDownloadState.OpenToWriteError => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateOpenToWriteError"), 
			EDownloadState.NotEnoughSpace => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateNotEnoughSpace"), 
			EDownloadState.DownloadCanceled => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateDownloadCanceled"), 
			EDownloadState.Success => LauncherConfigLib.Instance.GetHotPatchText("DownloadStateSuccess"), 
			_ => "", 
		};
	}
}
