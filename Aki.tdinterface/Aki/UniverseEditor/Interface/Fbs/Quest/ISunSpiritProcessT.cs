namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISunSpiritProcessT
{
	public int LauncherId { get; set; }

	public bool IsRecycle { get; set; }

	public byte NullMask { get; set; }

	public ISunSpiritProcessT()
	{
		LauncherId = 0;
		IsRecycle = false;
		NullMask = 0;
	}
}
