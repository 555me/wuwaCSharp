using System;

namespace CSharpScript.Game.Module.Sheriff;

public interface ISheriffReportPopParam
{
	int CriminalId { get; set; }

	Action CloseCallback { get; set; }
}
