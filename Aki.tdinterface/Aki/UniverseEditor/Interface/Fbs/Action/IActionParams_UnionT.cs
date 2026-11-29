namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionParams_UnionT
{
	public byte UnionIndex { get; set; }

	public IActionParams_Union_0Union Data0 { get; set; }

	public IActionParams_Union_1Union Data1 { get; set; }

	public IActionParams_UnionT()
	{
		UnionIndex = 0;
		Data0 = null;
		Data1 = null;
	}
}
