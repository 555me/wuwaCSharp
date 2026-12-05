namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowCenterTextParamsT
{
	public float TotalTime { get; set; }

	public ITextStyleT TextStyle { get; set; }

	public string BgImageId { get; set; }

	public bool IsMulLine { get; set; }

	public bool IsManualNext { get; set; }

	public bool IsCancelAutoLine { get; set; }

	public byte NullMask { get; set; }

	public IShowCenterTextParamsT()
	{
		TotalTime = 0f;
		TextStyle = null;
		BgImageId = null;
		IsMulLine = false;
		IsManualNext = false;
		IsCancelAutoLine = false;
		NullMask = 0;
	}
}
