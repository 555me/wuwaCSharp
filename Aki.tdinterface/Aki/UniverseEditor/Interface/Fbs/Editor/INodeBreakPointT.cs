namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class INodeBreakPointT
{
	public bool Before { get; set; }

	public bool After { get; set; }

	public byte NullMask { get; set; }

	public INodeBreakPointT()
	{
		Before = false;
		After = false;
		NullMask = 0;
	}
}
