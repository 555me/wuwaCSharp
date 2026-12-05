using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher.Download;

public sealed class CdnScoreSelectionResult
{
	public ICdnScoreFormula? Formula;

	public string Reason = string.Empty;
}
