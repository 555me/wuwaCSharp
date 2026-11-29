namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRangeByTagT
{
	public int Tag { get; set; }

	public float Range { get; set; }

	public float ExitRange { get; set; }

	public byte NullMask { get; set; }

	public IRangeByTagT()
	{
		Tag = 0;
		Range = 0f;
		ExitRange = 0f;
		NullMask = 0;
	}
}
