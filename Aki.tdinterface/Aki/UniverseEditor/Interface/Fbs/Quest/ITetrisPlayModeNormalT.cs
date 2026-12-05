namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisPlayModeNormalT
{
	public ETetrisPlayMode Type { get; set; }

	public int Time { get; set; }

	public ITetrisPlayModeNormalT()
	{
		Type = ETetrisPlayMode.Normal;
		Time = 0;
	}
}
