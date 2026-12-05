using System;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class DestFileInfo : LocalFileInfo
{
	public readonly string RemoteRoute;

	public readonly string ExpectHash;

	public DestFileInfo(string keyName, string filePath, long expectSize, string remoteRoute, string expectHash)
		: base(keyName, filePath, expectSize)
	{
		RemoteRoute = remoteRoute;
		ExpectHash = expectHash;
		if (ExpectSize <= 0)
		{
			throw new Exception("the new resource file size is unknown! file:{this.KeyName}");
		}
	}

	private (long, long) GetBothSize()
	{
		long num = UKuroLauncherLibrary.GetFileSize(FilePath);
		long num2 = -1L;
		string text = FilePath + ".download";
		if (num >= 0)
		{
			if (UBlueprintPathsLibrary.FileExists(text))
			{
				LauncherLog.Instance.Info("delete local tmp file. both exist it and tmp.", ("file", (object)KeyName));
				UKuroLauncherLibrary.DeleteFile(text);
			}
			if (num > ExpectSize)
			{
				LauncherLog.Instance.Info("delete local file. size > expect", ("file", (object)KeyName));
				UKuroLauncherLibrary.DeleteFile(FilePath);
				num = -1L;
			}
		}
		else
		{
			num2 = UKuroLauncherLibrary.GetFileSize(text);
			if (num2 > ExpectSize)
			{
				LauncherLog.Instance.Info("delete local tmp file. size > expect", ("path", (object)text));
				UKuroLauncherLibrary.DeleteFile(text);
				num2 = -1L;
			}
		}
		return (num, num2);
	}

	public override long GetSelfSize()
	{
		long item = GetBothSize().Item1;
		if (item < 0)
		{
			return 0L;
		}
		return item;
	}

	public override long GetLocalSize()
	{
		var (num, num2) = GetBothSize();
		if (num >= 0)
		{
			return num;
		}
		if (num2 < 0)
		{
			return 0L;
		}
		return num2;
	}

	public override bool IsCompleteFile()
	{
		long item = GetBothSize().Item1;
		bool flag = ExpectSize == item;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("complete", flag);
		buffer[1] = ("file", KeyName);
		instance.Info("is complete file?", buffer);
		return flag;
	}

	public override void DeleteAll()
	{
		LauncherFileLib.RemoveDownloadFile(FilePath);
	}

	public override string GetHash()
	{
		return ExpectHash;
	}

	public override RequireFileInfo GetRequireInfo()
	{
		return new RequireFileInfo(RemoteRoute, FilePath, ExpectSize, ExpectHash);
	}
}
