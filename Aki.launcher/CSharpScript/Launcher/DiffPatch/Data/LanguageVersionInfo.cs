using System.Collections.Generic;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class LanguageVersionInfo : ResVersionInfo
{
	protected readonly string LanguageCode = "";

	public LanguageVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHash, string languageCode)
		: base(packageVersion, remoteVersion, remoteManifestHash)
	{
		LanguageCode = languageCode;
	}

	public override string GetResType()
	{
		return EResType.Lang.ToEnumString() + "_" + LanguageCode;
	}

	public override bool IsLangRes()
	{
		return true;
	}

	public override bool SkipUpdate()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			return false;
		}
		if (LanguageCode == LauncherLanguageLib.Instance.GetPackageAudioLanguage())
		{
			return false;
		}
		string text = LauncherStorageLib.Instance.GetDeviceSavedString(GetUseLanguageSaveKey(), "").Trim();
		if (text != null)
		{
			return text.Length <= 0;
		}
		return true;
	}

	public override bool RecordUse(bool bUse)
	{
		string value = (bUse ? "1" : "");
		return LauncherStorageLib.Instance.SetDeviceSavedString(GetUseLanguageSaveKey(), value);
	}

	protected override bool ClearUseRecord()
	{
		return LauncherStorageLib.Instance.DeleteDeviceSavedString(GetUseLanguageSaveKey());
	}

	private string GetUseLanguageSaveKey()
	{
		return "UseLanguage_" + LanguageCode;
	}
}
