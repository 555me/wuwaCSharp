namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IRangeT
{
	public ERangeType Type { get; set; }

	public IRangeT()
	{
		Type = ERangeType.CircleRange;
	}
}
