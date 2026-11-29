namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IDistanceRangeT
{
	public float Min { get; set; }

	public float Max { get; set; }

	public byte NullMask { get; set; }

	public IDistanceRangeT()
	{
		Min = 0f;
		Max = 0f;
		NullMask = 0;
	}
}
