namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechStuntDiveT
{
	public EMechStuntType Type { get; set; }

	public IMechStuntDiveT()
	{
		Type = EMechStuntType.Dive;
	}
}
