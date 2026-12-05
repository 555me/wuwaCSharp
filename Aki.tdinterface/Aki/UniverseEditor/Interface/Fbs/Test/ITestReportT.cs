using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Test;

public class ITestReportT
{
	public string Name { get; set; }

	public int RunTime { get; set; }

	public string File { get; set; }

	public string Follower { get; set; }

	public bool PackageNeedPass { get; set; }

	public bool Resolving { get; set; }

	public string ErrorMsg { get; set; }

	public List<ITestReportT> SubReports { get; set; }

	public byte NullMask { get; set; }

	public ITestReportT()
	{
		Name = null;
		RunTime = 0;
		File = null;
		Follower = null;
		PackageNeedPass = false;
		Resolving = false;
		ErrorMsg = null;
		SubReports = null;
		NullMask = 0;
	}
}
