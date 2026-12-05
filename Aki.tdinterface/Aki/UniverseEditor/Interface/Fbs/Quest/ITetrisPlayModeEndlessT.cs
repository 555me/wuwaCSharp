namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisPlayModeEndlessT
{
	public ETetrisPlayMode Type { get; set; }

	public int SpeedLevel { get; set; }

	public byte NullMask { get; set; }

	public ITetrisPlayModeEndlessT()
	{
		Type = ETetrisPlayMode.Normal;
		SpeedLevel = 0;
		NullMask = 0;
	}
}
