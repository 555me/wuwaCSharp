using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class TierLanguageVersionInfo : LanguageVersionInfo
{
	private readonly string TierLabel;

	public TierLanguageVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHash, string languageCode, string tierLabel)
		: base(packageVersion, remoteVersion, remoteManifestHash, languageCode)
	{
		TierLabel = tierLabel;
	}

	public override string GetResType()
	{
		return $"{EResType.Lang.ToEnumString()}_{LanguageCode}_{TierLabel}";
	}

	protected override bool ClearUseRecord()
	{
		return true;
	}
}
