namespace Aki.UniverseEditor.Interface.Fbs.Test;

public class ITestSummaryT
{
	public int Total { get; set; }

	public int Passed { get; set; }

	public int Failed { get; set; }

	public bool IsRequiredCaseAllPassed { get; set; }

	public int Time { get; set; }

	public string ErrorMsg { get; set; }

	public byte NullMask { get; set; }

	public ITestSummaryT()
	{
		Total = 0;
		Passed = 0;
		Failed = 0;
		IsRequiredCaseAllPassed = false;
		Time = 0;
		ErrorMsg = null;
		NullMask = 0;
	}
}
