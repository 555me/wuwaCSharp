namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisPlayModeBaseT
{
	public ETetrisPlayMode Type { get; set; }

	public ITetrisPlayModeBaseT()
	{
		Type = ETetrisPlayMode.Normal;
	}
}
