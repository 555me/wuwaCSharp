namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICaptionParamT
{
	public float StartTime { get; set; }

	public float TotalTime { get; set; }

	public float IntervalTime { get; set; }

	public byte NullMask { get; set; }

	public ICaptionParamT()
	{
		StartTime = 0f;
		TotalTime = 0f;
		IntervalTime = 0f;
		NullMask = 0;
	}
}
