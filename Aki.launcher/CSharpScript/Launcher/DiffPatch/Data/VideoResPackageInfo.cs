using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class VideoResPackageInfo : ResPackageInfo
{
	private readonly List<VideoResourceInfo> videoInfos;

	private readonly int totalFileCount;

	public VideoResPackageInfo(List<VideoResourceInfo> videoInfos)
		: base(BaseConfigController.Instance.GetResUri(), new VideoVersionInfo(videoInfos.Count > 0))
	{
		this.videoInfos = videoInfos;
		totalFileCount = videoInfos.Count * 2;
	}

	public bool IsVideoPackage()
	{
		return true;
	}

	public override (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeRequireFiles(bool bForceDownload = false, ETier _tier = ETier.None)
	{
		List<RequireFileInfo> list = new List<RequireFileInfo>();
		long num = 0L;
		long num2 = 0L;
		foreach (VideoResourceInfo videoInfo in videoInfos)
		{
			(List<LocalFileInfo>, List<RequireFileInfo>, long, long) tuple = VideoResUpdate.Instance.AnalyzeSingle(videoInfo);
			List<RequireFileInfo> item = tuple.Item2;
			long item2 = tuple.Item3;
			long item3 = tuple.Item4;
			list.AddRange(item);
			num += item2;
			num2 += item3;
		}
		long num3 = num - num2;
		SpaceModel.DownloadSize = num;
		SpaceModel.SavedSize = num2;
		SpaceModel.PatchPeak = 0L;
		SpaceModel.PatchNetDelta = 0L;
		SpaceModel.CopySize = 0L;
		return (requireFiles: list, localSavedSize: num2, totalDownloadSize: num3, totalNeedSpace: num3, totalDownloadAndPatch: num, allResSize: num, allFileExpectSize: num, allFileSavedSize: num2, allFileCount: totalFileCount);
	}

	public override void UpdateRecord()
	{
	}

	public override bool NeedPatch()
	{
		return false;
	}

	public override (List<string>, List<(string, string, int)>) GetMountInfos()
	{
		return (new List<string>(), new List<(string, string, int)>());
	}

	public override void CollectAllFiles()
	{
	}

	public override bool IsCompleteUpdate()
	{
		foreach (VideoResourceInfo videoInfo in videoInfos)
		{
			(List<LocalFileInfo>, List<RequireFileInfo>, long, long) tuple = VideoResUpdate.Instance.AnalyzeSingle(videoInfo);
			long item = tuple.Item3;
			long item2 = tuple.Item4;
			if (item != item2)
			{
				return false;
			}
		}
		return true;
	}

	public override (long, long) CalculateSavedSizeAndTotalSize()
	{
		long num = 0L;
		long num2 = 0L;
		foreach (VideoResourceInfo videoInfo in videoInfos)
		{
			(List<LocalFileInfo>, List<RequireFileInfo>, long, long) tuple = VideoResUpdate.Instance.AnalyzeSingle(videoInfo);
			long item = tuple.Item3;
			long item2 = tuple.Item4;
			num2 += item;
			num += item2;
		}
		return (num, num2);
	}

	public override bool IsCompleteDownload()
	{
		return IsCompleteUpdate();
	}
}
