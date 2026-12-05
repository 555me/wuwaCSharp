namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISportConfigT
{
	public ESportStateType Type { get; set; }

	public ISportConfigT()
	{
		Type = ESportStateType.Slide;
	}
}
