namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowCenterTextT
{
	public int TextId { get; set; }

	public string TidCenterText { get; set; }

	public string PlotLineKey { get; set; }

	public float TotalTime { get; set; }

	public ITextStyleT TextStyle { get; set; }

	public string BgImageId { get; set; }

	public bool IsMulLine { get; set; }

	public bool IsManualNext { get; set; }

	public bool IsCancelAutoLine { get; set; }

	public byte NullMask { get; set; }

	public IShowCenterTextT()
	{
		TextId = 0;
		TidCenterText = null;
		PlotLineKey = null;
		TotalTime = 0f;
		TextStyle = null;
		BgImageId = null;
		IsMulLine = false;
		IsManualNext = false;
		IsCancelAutoLine = false;
		NullMask = 0;
	}
}
