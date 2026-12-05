namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISkiConfigT
{
	public ESportStateType Type { get; set; }

	public TSkiConfigUnion Config { get; set; }

	public ISkiConfigT()
	{
		Type = ESportStateType.Slide;
		Config = null;
	}
}
