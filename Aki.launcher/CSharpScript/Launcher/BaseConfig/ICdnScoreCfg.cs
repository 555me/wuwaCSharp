using System.Collections.Generic;

namespace CSharpScript.Launcher.BaseConfig;

public class ICdnScoreCfg
{
	public string UsedCandidate = string.Empty;

	public List<ICdnScoreFormula> Candidates = new List<ICdnScoreFormula>();
}
