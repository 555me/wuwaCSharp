using System.Collections.Generic;

namespace CSharpScript.Launcher.BaseConfig;

public class ICdnScoreFormula
{
	public string Name = string.Empty;

	public List<ICdnScoreStep> Steps = new List<ICdnScoreStep>();

	public string Output = string.Empty;

	public string Order = string.Empty;

	public string? Note;
}
