using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class SubPackageConfig : ConfigBase
{
	private static SubPackageConfig? _Instance;

	public static SubPackageConfig Instance => _Instance;

	public Nullable GetDownLoadSubPackageById(int id)
	{
		return ConfigDownLoadSubPackageById.GetConfig(id, true);
	}

	public Nullable GetDownLoadVersionByVersion(int version)
	{
		return ConfigDownLoadVersionByVersion.GetConfig(version, true);
	}

	public IReadOnlyList<DownLoadVersion>? GetDownLoadVersionByType(int type)
	{
		return ConfigDownLoadVersionByType.GetConfigList(type, true);
	}

	public IReadOnlyList<DownLoadSubPackage>? GetDownLoadSubPackageList()
	{
		return ConfigDownLoadSubPackageAll.GetConfigList(true);
	}

	public IReadOnlyList<DownLoadSubPackage>? GetDownLoadSubPackageListByVersion(int versionId)
	{
		return ConfigDownLoadSubPackageByVersion.GetConfigList(versionId, true);
	}

	public IReadOnlyList<VideoData>? GetVideoDataByBranch(int branch)
	{
		return ConfigVideoDataByBelongBranch.GetConfigList(branch, true);
	}

	public static SubPackageConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SubPackageConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SubPackageConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
