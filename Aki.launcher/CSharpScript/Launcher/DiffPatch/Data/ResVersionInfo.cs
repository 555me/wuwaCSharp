using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher.DiffPatch.Data;

public abstract class ResVersionInfo
{
	protected string VersionRecord = "";

	protected string PackageVersionRecord = "";

	protected string LocalCurrentVersion = "";

	protected bool NeedRevert;

	private int MountOrder = 4;

	protected readonly string PackageVersion;

	protected readonly string RemoteVersion;

	protected readonly Dictionary<string, string> RemoteManifestHashMap;

	public bool NeedRevertVersion => NeedRevert;

	public string LatestVersion => RemoteVersion;

	public string CurrentVersion => LocalCurrentVersion;

	public string RecordVersion => VersionRecord;

	public string RecordPackageVersion => PackageVersionRecord;

	public virtual string ManifestHash
	{
		get
		{
			RemoteManifestHashMap.TryGetValue(RemoteVersion, out string value);
			if (value == null)
			{
				return "";
			}
			return value;
		}
	}

	public string RevertManifestHash
	{
		get
		{
			RemoteManifestHashMap.TryGetValue(RecordVersion, out string value);
			if (value == null)
			{
				return "";
			}
			return value;
		}
	}

	public ResVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHashMap)
	{
		PackageVersion = packageVersion;
		RemoteVersion = remoteVersion;
		RemoteManifestHashMap = remoteManifestHashMap;
	}

	public virtual void Init()
	{
		VersionRecord = LauncherStorageLib.Instance.GetDeviceSavedString(GetVersionRecordKey(), "");
		VersionInfo item = VersionInfo.TryParse(PackageVersion).Item2;
		VersionInfo item2 = VersionInfo.TryParse((VersionRecord != null && VersionRecord != "") ? VersionRecord : PackageVersion).Item2;
		VersionInfo item3 = VersionInfo.TryParse(RemoteVersion).Item2;
		MountOrder = item3.Patch + 4;
		NeedRevert = !VersionInfo.LessThanOrEqual(item2, item3);
		PackageVersionRecord = item2.ToString(2) + ".0";
		ref string localCurrentVersion = ref LocalCurrentVersion;
		string text;
		if (VersionInfo.PackageEquals(item, item2))
		{
			text = ((VersionRecord != null && VersionRecord != "") ? VersionRecord : PackageVersion);
		}
		else
		{
			text = PackageVersion;
		}
		localCurrentVersion = text;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("record", VersionRecord);
		buffer[1] = ("remote", RemoteVersion);
		buffer[2] = ("recordPackage", PackageVersionRecord);
		buffer[3] = ("package", PackageVersion);
		buffer[4] = ("localCurPackage", LocalCurrentVersion);
		buffer[5] = ("needRevert", NeedRevert);
		buffer[6] = ("res", GetResType());
		instance.Info("inited res version.", buffer);
	}

	public string GetPackageVersion()
	{
		return PackageVersion;
	}

	public void SetPackageVersionRecord(string version)
	{
		PackageVersionRecord = version;
	}

	public string GetMountFileName()
	{
		return "Mount" + GetResType() + ".txt";
	}

	public virtual string GetManifestFileName()
	{
		return "Manifest" + GetResType();
	}

	protected virtual string GetVersionRecordKey()
	{
		return "Version_" + GetResType();
	}

	public virtual bool HasContentOnRemote()
	{
		if (!(PackageVersion != RemoteVersion))
		{
			return ManifestHash.Length > 0;
		}
		return true;
	}

	public virtual bool UpdateVersionRecord()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("res", GetResType());
		buffer[1] = ("ver", RemoteVersion);
		instance.Info("update res version.", buffer);
		if (!LauncherStorageLib.Instance.SetDeviceSavedString(GetVersionRecordKey(), RemoteVersion))
		{
			return false;
		}
		VersionRecord = RemoteVersion;
		if (!RecordUse(bUse: true))
		{
			return false;
		}
		Init();
		return true;
	}

	public virtual bool RecordUse(bool bUse)
	{
		return true;
	}

	public int GetMountOrder()
	{
		return MountOrder;
	}

	public virtual bool ClearVersionRecord()
	{
		LauncherLog.Instance.Info("clear res version.", ("res", (object)GetResType()));
		if (!LauncherStorageLib.Instance.DeleteDeviceSavedString(GetVersionRecordKey()))
		{
			return false;
		}
		if (GetResType() == EResType.Launcher.ToEnumString() && !LauncherStorageLib.Instance.DeleteDeviceSavedString("__kr_blvr__"))
		{
			return false;
		}
		if (!ClearUseRecord())
		{
			return false;
		}
		Init();
		return true;
	}

	protected virtual bool ClearUseRecord()
	{
		return true;
	}

	public virtual bool IsLangRes()
	{
		return false;
	}

	public virtual void ForceUpdate()
	{
	}

	public virtual bool SkipUpdate()
	{
		return false;
	}

	public virtual bool NeedRecordMount()
	{
		return true;
	}

	public abstract string GetResType();
}
