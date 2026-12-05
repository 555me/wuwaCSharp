using System;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffReportPopParam : ISheriffReportPopParam
{
	public int CriminalId { get; set; }

	public Action CloseCallback { get; set; } = () =>
	{
	};
}
