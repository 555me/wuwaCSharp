namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckPlayerInputBaseT
{
	public ECheckPlayerInputType Type { get; set; }

	public ICheckPlayerInputBaseT()
	{
		Type = ECheckPlayerInputType.PressButton;
	}
}
