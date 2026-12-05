using System;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class LocalFileInfo
{
	private long LocalSize = -1L;

	public readonly bool IsChunk0or1;

	public readonly bool IsRestartRequiredAfterHotPatchChunk;

	protected readonly string KeyName;

	public readonly string FilePath;

	public readonly long ExpectSize;

	public LocalFileInfo(string keyName, string filePath, long expectSize)
	{
		KeyName = keyName;
		FilePath = filePath;
		ExpectSize = expectSize;
		LocalSize = UKuroLauncherLibrary.GetFileSize(FilePath);
		IsChunk0or1 = ChunkTool.IsChunk0or1(FilePath);
		IsRestartRequiredAfterHotPatchChunk = ChunkTool.IsRestartRequiredAfterHotPatchChunk(FilePath);
	}

	public virtual long GetSelfSize()
	{
		if (LocalSize < 0)
		{
			return 0L;
		}
		return LocalSize;
	}

	public virtual long GetLocalSize()
	{
		return GetSelfSize();
	}

	public virtual bool IsCompleteFile()
	{
		if (ExpectSize > 0)
		{
			if (ExpectSize > 0)
			{
				return LocalSize == ExpectSize;
			}
			return false;
		}
		return true;
	}

	public void DeleteSelf()
	{
		if (UBlueprintPathsLibrary.FileExists(FilePath))
		{
			UKuroLauncherLibrary.DeleteFile(FilePath);
		}
	}

	public virtual void DeleteAll()
	{
		LauncherFileLib.RemoveDownloadFile(FilePath);
		LocalSize = -1L;
	}

	public virtual string GetHash()
	{
		throw new Exception("LocalFileInfo.GetHash is not implement. file:" + FilePath);
	}

	public virtual RequireFileInfo GetRequireInfo()
	{
		throw new Exception("LocalFileInfo.GetRequireInfo is not implement. file:" + FilePath);
	}
}
