namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IProgressBarT
{
	public EProgressBarStyle ProgressStyle { get; set; }

	public IProgressCalculateT ProgressCalculate { get; set; }

	public IProgressBarT()
	{
		ProgressStyle = EProgressBarStyle.Default;
		ProgressCalculate = null;
	}
}
