namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2ModeBaseT
{
	public ETakePhoto2Mode Type { get; set; }

	public ITakePhoto2ModeBaseT()
	{
		Type = ETakePhoto2Mode.BeforeYourEyes;
	}
}
