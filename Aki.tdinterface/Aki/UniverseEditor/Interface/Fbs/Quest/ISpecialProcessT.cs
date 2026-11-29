namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISpecialProcessT
{
	public ESpecialProcess Type { get; set; }

	public ISpecialProcessT()
	{
		Type = ESpecialProcess.LowMemorySceneSwitch;
	}
}
